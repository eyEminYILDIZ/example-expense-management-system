namespace EEMS.Notification.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly NotificationDbContext _context;
    public INotificationRootRepository NotificationRootRepository { get; }
    public IProcessedDomainEventRepository ProcessedDomainEventRepository { get; }

    public UnitOfWork(NotificationDbContext context)
    {
        _context = context;
        NotificationRootRepository = new NotificationRootRepository(_context);
        ProcessedDomainEventRepository = new ProcessedDomainEventRepository(_context);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
