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

        if (integrationEvent == null || integrationEvent.EventId == Guid.Empty
            || integrationEvent.TenantId == Guid.Empty)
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
        var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

        // 'inbox pattern' check
        if (await unitOfWork.ProcessedDomainEventRepository.Exists(integrationEvent.EventId, stoppingToken))
        {
            _logger.LogInformation("Skipping already processed event {EventId}.", integrationEvent.EventId);
            return;
        }


        // 1- Get the expense details (user's email required, for expense creator and approval's email) - HTTP Request must be placed here
        // fetched before the event is marked as processed: if the call fails, the message is requeued
        var expenseApi = scope.ServiceProvider.GetRequiredService<IExpenseApiClient>();
        var expense = await expenseApi.GetExpenseDetail(integrationEvent.TenantId, integrationEvent.ExpenseId, stoppingToken);

        if (expense == null)
        {
            // retrying cannot bring it back, so the event is marked as processed and nobody is notified
            _logger.LogWarning("Expense {ExpenseId} of event {EventId} was not found.",
                integrationEvent.ExpenseId, integrationEvent.EventId);
            unitOfWork.ProcessedDomainEventRepository.Create(new ProcessedDomainEvent
            {
                Id = integrationEvent.EventId,
                EventName = integrationEvent.EventName,
                ProcessedAt = DateTime.UtcNow
            });
            await unitOfWork.SaveChangesAsync(stoppingToken);
            return;
        }

        _logger.LogInformation("Fetched expense {ExpenseId}: {Amount} {Currency}, {Status}, requested by {Email}.",
            expense.Id, expense.Amount, expense.Currency, expense.ExpenseStatus, expense.RequestedBy.Email);

        var role = string.Empty;
        var notificationTitle = string.Empty;
        var notificationDescription = string.Empty;
        switch (integrationEvent.EventName)
        {
            case ExpenseEvents.ExpenseSubmitted:
                role = Common.Contracts.Auth.Constants.HrRole;
                notificationTitle = $"An expense is waiting your HR approval";
                notificationDescription = $"'{expense.Description}' is waiting for your HR approval.";
                break;
            case ExpenseEvents.ExpenseApproved:
                if (expense.ExpenseStatus == ExpenseStatus.Approved)
                {
                    role = Common.Contracts.Auth.Constants.PersonnelRole;
                    notificationTitle = $"Your expense was approved";
                    notificationDescription = $"'{expense.Description}' was approved.";
                }
                else
                {
                    role = Common.Contracts.Auth.Constants.AdminRole;
                    notificationTitle = $"An expense is waiting your Admin approval";
                    notificationDescription = $"'{expense.Description}' is waiting for your Admin approval.";
                }
                break;
            case ExpenseEvents.ExpenseRejected:
                role = Common.Contracts.Auth.Constants.PersonnelRole;
                notificationTitle = $"Your expense was rejected";
                notificationDescription = $"'{expense.Description}' was rejected.";
                break;
            default:
                _logger.LogWarning("Unhandled event name {EventName}.", integrationEvent.EventName);
                break;
        }


        var targetUsers = new List<Common.Contracts.Internal.RoleUserResponse>();

        if (role == Common.Contracts.Auth.Constants.PersonnelRole)
        {
            targetUsers.Add(new Common.Contracts.Internal.RoleUserResponse()
            {
                Id = expense.RequestedBy.Id, // TODO: change this as requested by email
                Email = expense.RequestedBy.Email,
                DisplayName = expense.RequestedBy.DisplayName,
            });
        }
        else
        {
            targetUsers = await expenseApi.ListRoleUsers(integrationEvent.TenantId, role, stoppingToken);
        }


        // 2- Create notificationroot entity and persist it 
        var notifications = new List<NotificationRoot>();
        foreach (var user in targetUsers)
        {
            var notificationRoot = new NotificationRoot
            {
                CreatedAt = DateTime.UtcNow,
                Title = notificationTitle,
                Description = notificationDescription,
                UserId = user.Id,
            };
            unitOfWork.NotificationRootRepository.Create(notificationRoot);
            notifications.Add(notificationRoot);
        }

        // 3- Create event entry in the processed domain events repository to mark it as processed (inbox-pattern)
        unitOfWork.ProcessedDomainEventRepository.Create(new ProcessedDomainEvent
        {
            Id = integrationEvent.EventId,
            EventName = integrationEvent.EventName,
            ProcessedAt = DateTime.UtcNow
        });
        await unitOfWork.SaveChangesAsync(stoppingToken);

        // 4- Send email
        var targets = targetUsers.Select(u => u.Email).ToArray();
        await emailService.Send(targets, notificationTitle, notificationDescription);

        // 5 - update notification status or any other relevant fields if needed
        foreach (var notificationRoot in notifications)
        {
            notificationRoot.SentAt = DateTime.UtcNow;
            notificationRoot.SentChannel = "email";
            unitOfWork.NotificationRootRepository.Update(notificationRoot);
        }
        await unitOfWork.SaveChangesAsync(stoppingToken);

        _logger.LogInformation("Processed {EventName} ({EventId}).", integrationEvent.EventName, integrationEvent.EventId);
    }
}
