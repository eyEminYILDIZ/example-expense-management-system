using Microsoft.EntityFrameworkCore;

namespace EEMS.Notification.Infrastructure.Persistence;

public class NotificationRootRepository : INotificationRootRepository
{
    private readonly NotificationDbContext _context;

    public NotificationRootRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task<(List<NotificationRoot> Items, int TotalCount)> GetAll(int skip, int take, CancellationToken cancellationToken)
    {
        var totalCount = await _context.NotificationRoots.CountAsync(cancellationToken);
        var items = await _context.NotificationRoots
                                  .OrderByDescending(n => n.CreatedAt)
                                  .ThenByDescending(n => n.Id)
                                  .Skip(skip)
                                  .Take(take)
                                  .ToListAsync(cancellationToken);

        return (items, totalCount);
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
