using Microsoft.EntityFrameworkCore;

namespace EEMS.Notification.Infrastructure.Persistence;

public class ProcessedDomainEventRepository : IProcessedDomainEventRepository
{
    private readonly NotificationDbContext _context;

    public ProcessedDomainEventRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public void Create(ProcessedDomainEvent processedEvent)
    {
        _context.ProcessedDomainEvents.Add(processedEvent);
    }

    public Task<bool> Exists(Guid eventId, CancellationToken cancellationToken)
    {
        return _context.ProcessedDomainEvents.AnyAsync(e => e.Id == eventId, cancellationToken);
    }
}
