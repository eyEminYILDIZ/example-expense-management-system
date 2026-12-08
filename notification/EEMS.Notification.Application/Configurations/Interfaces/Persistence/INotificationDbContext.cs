using Microsoft.EntityFrameworkCore;

namespace EEMS.Notification.Application.Interfaces;

public interface INotificationDbContext
{
    DbSet<NotificationRoot> NotificationRoots { get; }
    DbSet<ProcessedDomainEvent> ProcessedDomainEvents { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
