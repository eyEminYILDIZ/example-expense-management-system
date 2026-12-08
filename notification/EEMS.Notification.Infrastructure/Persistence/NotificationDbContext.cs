using EEMS.Notification.Domain.Base;
using Microsoft.EntityFrameworkCore;

namespace EEMS.Notification.Infrastructure.Persistence;

public class NotificationDbContext : DbContext, INotificationDbContext
{
    public const string SoftDeleteFilter = "SoftDelete";
    public const string UserFilter = "User";

    private readonly IAuthService _authService;

    // Read by the user filter on every query. Null (no authenticated user) matches no rows.
    private Guid? CurrentUserId => _authService.ParseUserFromJwt()?.Id;

    public DbSet<NotificationRoot> NotificationRoots { get; set; }
    public DbSet<ProcessedDomainEvent> ProcessedDomainEvents { get; set; }

    public NotificationDbContext(DbContextOptions<NotificationDbContext> options, IAuthService authService) : base(options)
    {
        _authService = authService;

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        ChangeTracker.AutoDetectChangesEnabled = false;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NotificationRoot>().HasQueryFilter(SoftDeleteFilter, e => !e.IsDeleted);
        modelBuilder.Entity<NotificationRoot>().HasQueryFilter(UserFilter, e => e.UserId == CurrentUserId);
        modelBuilder.Entity<NotificationRoot>().HasIndex(e => e.UserId);

        modelBuilder.Entity<ProcessedDomainEvent>().Property(e => e.Id).ValueGeneratedNever();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AddTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        AddTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void AddTimestamps()
    {
        foreach (var entry in ChangeTracker.Entries<ITrackableEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.UtcNow;
            else if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            else if (entry.State == EntityState.Deleted)
                entry.Entity.DeletedAt = DateTime.UtcNow;
        }
    }
}
