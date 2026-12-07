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
            var delay = processedCount >= ChunkSize ? 50 : 1000;
            await Task.Delay(delay, stoppingToken);
        }
    }

    private async Task<int> PublishPendingEvents(CancellationToken stoppingToken)
    {
        // IUnitOfWork is scoped, so each chunk gets its own scope and DbContext
        using var scope = _scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var pendingEvents = await unitOfWork.DomainEventRepository.GetPendingEventsChunk(ChunkSize);

        // Process the pending events here
        foreach (var domainEvent in pendingEvents)
        {
            // Implement the logic to handle each domain event

            // Simulate processing delay for each domain event
            await Task.Delay(500, stoppingToken);

            domainEvent.IsPublished = true;
            domainEvent.PublishedAt = DateTime.UtcNow;
            unitOfWork.DomainEventRepository.Update(domainEvent);
            await unitOfWork.SaveChangesAsync(stoppingToken);
        }

        return pendingEvents.Count;
    }
}
