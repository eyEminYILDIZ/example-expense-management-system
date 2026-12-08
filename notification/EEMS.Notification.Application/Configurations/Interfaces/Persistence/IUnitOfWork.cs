namespace EEMS.Notification.Application.Interfaces;

public interface IUnitOfWork
{
    INotificationRootRepository NotificationRootRepository { get; }
    IProcessedDomainEventRepository ProcessedDomainEventRepository { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
