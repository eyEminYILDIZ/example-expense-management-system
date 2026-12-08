namespace EEMS.Expense.API.BackgroundJobs;

public class DomainEventPullingPublisher : BackgroundService
{
    private const int ChunkSize = 5;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DomainEventPullingPublisher> _logger;

    public DomainEventPullingPublisher(IServiceScopeFactory scopeFactory, ILogger<DomainEventPullingPublisher> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DomainEventPullingPublisher started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            var processedCount = 0;

            try
            {
                processedCount = await PublishPendingEvents(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                // an unhandled exception here would stop the whole application
                _logger.LogError(ex, "Publishing domain events failed.");
            }

            // Introduce a delay to avoid tight loop
            var delay = processedCount >= ChunkSize ? 100 : 5000;
            await Task.Delay(delay, stoppingToken);
        }
    }

    private async Task<int> PublishPendingEvents(CancellationToken stoppingToken)
    {
        // IUnitOfWork is scoped, so each chunk gets its own scope and DbContext
        using var scope = _scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        var pendingEvents = await unitOfWork.DomainEventRepository.GetPendingEventsChunk(ChunkSize);

        // a failed publish throws, so the event stays pending and later ones are not sent ahead of it
        foreach (var domainEvent in pendingEvents)
        {
            await messageBus.PublishAsync(new IntegrationEvent(
                domainEvent.Id,
                domainEvent.Name,
                domainEvent.TenantId,
                domainEvent.PrimaryEntityId,
                domainEvent.SecondaryEntityId,
                domainEvent.UserMessage,
                domainEvent.CreatedById,
                domainEvent.CreatedAt), stoppingToken);

            domainEvent.IsPublished = true;
            domainEvent.PublishedAt = DateTime.UtcNow;
            unitOfWork.DomainEventRepository.Update(domainEvent);
            await unitOfWork.SaveChangesAsync(stoppingToken);
        }

        return pendingEvents.Count;
    }
}
