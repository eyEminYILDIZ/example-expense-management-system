using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using EEMS.Notification.Domain.Entities;

namespace EEMS.Notification.API.BackgroundJobs;

public class DomainEventConsumer : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    private readonly MessageBusParameters _parameters;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DomainEventConsumer> _logger;

    public DomainEventConsumer(MessageBusParameters parameters, IServiceScopeFactory scopeFactory,
        ILogger<DomainEventConsumer> logger)
    {
        _parameters = parameters;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = RabbitMqSetup.CreateConnectionFactory(_parameters, "eems-notification-consumer");

        // retries only until the first successful start, after that the client recovers the connection itself
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync(stoppingToken);
                await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
                await RabbitMqSetup.DeclareTopologyAsync(channel, _parameters, stoppingToken);

                // one unacknowledged message at a time
                await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += (_, message) => HandleMessage(channel, message, stoppingToken);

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

    private async Task HandleMessage(IChannel channel, BasicDeliverEventArgs message, CancellationToken stoppingToken)
    {
        IntegrationEvent? integrationEvent = null;
        try
        {
            integrationEvent = JsonSerializer.Deserialize<IntegrationEvent>(message.Body.Span, JsonSerializerOptions.Web);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Message is not valid JSON.");
        }

        if (integrationEvent is null || integrationEvent.EventId == Guid.Empty)
        {
            // requeueing an unreadable message would redeliver it forever
            _logger.LogError("Discarding unreadable message: {Body}", Encoding.UTF8.GetString(message.Body.Span));
            await channel.BasicNackAsync(message.DeliveryTag, multiple: false, requeue: false, stoppingToken);
            return;
        }

        try
        {
            await ProcessEvent(integrationEvent, stoppingToken);
            await channel.BasicAckAsync(message.DeliveryTag, multiple: false, stoppingToken);
        }
        catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Processing event {EventId} failed, requeueing.", integrationEvent.EventId);
            await Task.Delay(RetryDelay, stoppingToken);
            await channel.BasicNackAsync(message.DeliveryTag, multiple: false, requeue: true, stoppingToken);
        }
    }

    // inbox pattern: an event that is already stored is skipped
    private async Task ProcessEvent(IntegrationEvent integrationEvent, CancellationToken stoppingToken)
    {
        // IUnitOfWork is scoped, so each message gets its own scope and DbContext
        using var scope = _scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        if (await unitOfWork.ProcessedDomainEventRepository.Exists(integrationEvent.EventId, stoppingToken))
        {
            _logger.LogInformation("Skipping already processed event {EventId}.", integrationEvent.EventId);
            return;
        }

        unitOfWork.ProcessedDomainEventRepository.Create(new ProcessedDomainEvent
        {
            Id = integrationEvent.EventId,
            EventName = integrationEvent.EventName,
            ProcessedAt = DateTime.UtcNow
        });
        await unitOfWork.SaveChangesAsync(stoppingToken);

        _logger.LogInformation("Processed {EventName} ({EventId}).", integrationEvent.EventName, integrationEvent.EventId);
    }
}
