namespace EEMS.Notification.Application.Interfaces;

public interface IProcessedDomainEventRepository : IRepository<ProcessedDomainEvent>
{
    Task<bool> Exists(Guid eventId, CancellationToken cancellationToken);
}
