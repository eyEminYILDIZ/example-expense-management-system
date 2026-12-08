namespace EEMS.Notification.Application.Interfaces;

public interface IProcessedDomainEventRepository
{
    void Create(ProcessedDomainEvent processedEvent);
    Task<bool> Exists(Guid eventId, CancellationToken cancellationToken);
}
