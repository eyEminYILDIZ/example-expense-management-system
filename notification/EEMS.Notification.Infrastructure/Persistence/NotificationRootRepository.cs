namespace EEMS.Notification.Infrastructure.Persistence;

public class NotificationRootRepository : Repository<NotificationRoot>, INotificationRootRepository
{
    public NotificationRootRepository(NotificationDbContext context) : base(context)
    {
    }

    // newest first, the user query filter limits the rows to the current user
    protected override IOrderedQueryable<NotificationRoot> Order(IQueryable<NotificationRoot> query) =>
        query.OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id);
}
