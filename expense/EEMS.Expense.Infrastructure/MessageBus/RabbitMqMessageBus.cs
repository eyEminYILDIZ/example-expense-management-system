using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace EEMS.Expense.Infrastructure.MessageBus;

public class RabbitMqMessageBus : IMessageBus, IAsyncDisposable
{
    private static readonly TimeSpan PublishTimeout = TimeSpan.FromSeconds(10);

    private readonly MessageBusParameters _parameters;
    private readonly ILogger<RabbitMqMessageBus> _logger;

    // a channel must not be used by several publishers at the same time
    private readonly SemaphoreSlim _lock = new(1, 1);

    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqMessageBus(MessageBusParameters parameters, ILogger<RabbitMqMessageBus> logger)
    {
        _parameters = parameters;
        _logger = logger;
    }

    public async Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var routingKey = ToRoutingKey(integrationEvent.EventName);
        var body = JsonSerializer.SerializeToUtf8Bytes(integrationEvent, JsonSerializerOptions.Web);
        var properties = new BasicProperties
        {
            MessageId = integrationEvent.EventId.ToString(),
            Type = integrationEvent.EventName,
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent
        };

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(PublishTimeout);

        await _lock.WaitAsync(timeout.Token);
        try
        {
            var channel = await GetChannelAsync(timeout.Token);

            // with confirmation tracking this throws if the broker nacks or cannot route the message
            await channel.BasicPublishAsync(
                exchange: _parameters.ExchangeName,
                routingKey: routingKey,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: timeout.Token);
        }
        finally
        {
            _lock.Release();
        }

        _logger.LogInformation("Published {EventName} ({EventId}) with routing key {RoutingKey}.",
            integrationEvent.EventName, integrationEvent.EventId, routingKey);
    }

    // "ExpenseSubmitted" => "expense.submitted"
    private static string ToRoutingKey(string eventName) =>
        Regex.Replace(eventName, "(?<!^)(?=[A-Z])", ".").ToLowerInvariant();

    // connects on first use and after a failure, so the API can start while RabbitMQ is down
    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel != null && _channel.IsOpen)
            return _channel;

        await CloseAsync();

        var factory = RabbitMqSetup.CreateConnectionFactory(_parameters, "eems-expense-publisher");
        _connection = await factory.CreateConnectionAsync(cancellationToken);

        var channel = await _connection.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
            cancellationToken);

        await RabbitMqSetup.DeclareTopologyAsync(channel, _parameters, cancellationToken);

        _channel = channel;
        return channel;
    }

    private async Task CloseAsync()
    {
        if (_channel != null)
            await _channel.DisposeAsync();
        if (_connection != null)
            await _connection.DisposeAsync();

        _channel = null;
        _connection = null;
    }

    public async ValueTask DisposeAsync()
    {
        await CloseAsync();
        _lock.Dispose();
    }
}
