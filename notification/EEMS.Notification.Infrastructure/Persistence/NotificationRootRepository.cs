using Microsoft.EntityFrameworkCore;

namespace EEMS.Notification.Infrastructure.Persistence;

public class NotificationRootRepository : INotificationRootRepository
{
    private readonly NotificationDbContext _context;

    public NotificationRootRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public Task<List<NotificationRoot>> GetAll(CancellationToken cancellationToken)
    {
        return _context.NotificationRoots
                        .OrderByDescending(n => n.CreatedAt)
                        .ToListAsync(cancellationToken);
    }

    public void Create(NotificationRoot notificationRoot)
    {
        _context.NotificationRoots.Add(notificationRoot);
    }

    public void Update(NotificationRoot notificationRoot)
    {
        _context.NotificationRoots.Update(notificationRoot);
    }
}
