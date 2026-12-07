using System.Text;
using System.Text.Json;
using EEMS.Expense.Infrastructure.MessageBus;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EEMS.Expense.API.BackgroundJobs;

public class DomainEventConsumer : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    private readonly MessageBusParameters _parameters;
    private readonly ILogger<DomainEventConsumer> _logger;

    public DomainEventConsumer(MessageBusParameters parameters, ILogger<DomainEventConsumer> logger)
    {
        _parameters = parameters;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = RabbitMqSetup.CreateConnectionFactory(_parameters, "eems-expense-consumer");

        // retries only until the first successful start, after that the client recovers the connection itself
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync(stoppingToken);
                await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
                await RabbitMqSetup.DeclareTopologyAsync(channel, _parameters, stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += (_, message) => HandleMessage(channel, message);

                await channel.BasicConsumeAsync(_parameters.NotificationQueueName, autoAck: false,
                    consumer: consumer, cancellationToken: stoppingToken);
                _logger.LogInformation("DomainEventConsumer listening on {Queue}.", _parameters.NotificationQueueName);

                // keep the connection and channel alive until the application stops
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "DomainEventConsumer could not start, retrying.");
                await Task.Delay(RetryDelay, stoppingToken);
            }
        }
    }

    private async Task HandleMessage(IChannel channel, BasicDeliverEventArgs message)
    {
        try
        {
            var integrationEvent = JsonSerializer.Deserialize<IntegrationEvent>(message.Body.Span, JsonSerializerOptions.Web);
            _logger.LogInformation("Received {RoutingKey}: {Event}", message.RoutingKey, integrationEvent);

            await channel.BasicAckAsync(message.DeliveryTag, multiple: false);
        }
        catch (JsonException ex)
        {
            // requeueing an unreadable message would redeliver it forever
            _logger.LogError(ex, "Discarding unreadable message: {Body}", Encoding.UTF8.GetString(message.Body.Span));
            await channel.BasicNackAsync(message.DeliveryTag, multiple: false, requeue: false);
        }
    }
}
