using Microsoft.EntityFrameworkCore;

namespace EEMS.Notification.Infrastructure.Persistence;

public class ProcessedDomainEventRepository : Repository<ProcessedDomainEvent>, IProcessedDomainEventRepository
{
    public ProcessedDomainEventRepository(NotificationDbContext context) : base(context)
    {
    }

    public Task<bool> Exists(Guid eventId, CancellationToken cancellationToken)
    {
        return Set.AnyAsync(e => e.Id == eventId, cancellationToken);
    }
}
