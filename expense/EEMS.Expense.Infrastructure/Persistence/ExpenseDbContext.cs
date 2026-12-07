using EEMS.Expense.Domain.Base;
using Microsoft.EntityFrameworkCore;

namespace EEMS.Expense.Infrastructure.Persistence;

public class ExpenseDbContext : DbContext, IExpenseDbContext
{
    public const string SoftDeleteFilter = "SoftDelete";
    public const string TenantFilter = "Tenant";

    private readonly IAuthService _authService;

    // Read by the tenant filter on every query. Null (no authenticated user) matches no rows.
    private Guid? CurrentTenantId => _authService.ParseUserFromJwt()?.TenantId;

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<RoleBinding> RoleBindings { get; set; }

    // Expense related entities
    public DbSet<ExpenseRoot> ExpenseRoots { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<DomainEvent> DomainEvents { get; set; }
    public DbSet<ExpenseApproval> ExpenseApprovals { get; set; }

    public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options, IAuthService authService) : base(options)
    {
        _authService = authService;

        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);

        this.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        this.ChangeTracker.AutoDetectChangesEnabled = false;
    }

    protected override void OnModelCreating(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ApplySoftDeleteFilters(modelBuilder);
        ApplyTenantFilters(modelBuilder);
    }

    private static void ApplySoftDeleteFilters(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>().HasQueryFilter(SoftDeleteFilter, e => !e.IsDeleted);
        modelBuilder.Entity<User>().HasQueryFilter(SoftDeleteFilter, e => !e.IsDeleted);
        modelBuilder.Entity<Role>().HasQueryFilter(SoftDeleteFilter, e => !e.IsDeleted);
        modelBuilder.Entity<RoleBinding>().HasQueryFilter(SoftDeleteFilter, e => !e.IsDeleted);
        modelBuilder.Entity<ExpenseRoot>().HasQueryFilter(SoftDeleteFilter, e => !e.IsDeleted);
        modelBuilder.Entity<Category>().HasQueryFilter(SoftDeleteFilter, e => !e.IsDeleted);
        modelBuilder.Entity<DomainEvent>().HasQueryFilter(SoftDeleteFilter, e => !e.IsDeleted);
    }

    // Must stay an instance method: EF re-reads CurrentTenantId from the context running the query.
    private void ApplyTenantFilters(Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
    {
        // Roles are shared by all tenants, so they have no tenant filter.
        modelBuilder.Entity<Tenant>().HasQueryFilter(TenantFilter, e => e.Id == CurrentTenantId);
        modelBuilder.Entity<User>().HasQueryFilter(TenantFilter, e => e.TenantId == CurrentTenantId);
        modelBuilder.Entity<RoleBinding>().HasQueryFilter(TenantFilter, e => e.TenantId == CurrentTenantId);
        modelBuilder.Entity<ExpenseRoot>().HasQueryFilter(TenantFilter, e => e.TenantId == CurrentTenantId);
        modelBuilder.Entity<Category>().HasQueryFilter(TenantFilter, e => e.TenantId == CurrentTenantId);
        modelBuilder.Entity<ExpenseApproval>().HasQueryFilter(TenantFilter, e => e.TenantId == CurrentTenantId);
    }

    public override int SaveChanges()
    {
        AddTimestamps();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AddTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default(CancellationToken))
    {
        AddTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default(CancellationToken))
    {
        AddTimestamps();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void AddTimestamps()
    {
        var normalEntities = ChangeTracker.Entries()
            .Where(x => x.Entity is ITrackableEntity && (x.State == EntityState.Added || x.State == EntityState.Modified || x.State == EntityState.Deleted));

        foreach (var entity in normalEntities)
        {
            if (entity.State == EntityState.Added)
            {
                ((ITrackableEntity)entity.Entity).CreatedAt = DateTime.UtcNow;
            }
            else if (entity.State == EntityState.Modified)
            {
                ((ITrackableEntity)entity.Entity).UpdatedAt = DateTime.UtcNow;
            }
            else if (entity.State == EntityState.Deleted)
            {
                ((ITrackableEntity)entity.Entity).DeletedAt = DateTime.UtcNow;
            }
        }
    }

    public void DetachAllEntities()
    {
        var undetachedEntriesCopy = this.ChangeTracker.Entries()
            .Where(e => e.State != EntityState.Detached)
            .ToList();

        foreach (var entry in undetachedEntriesCopy)
            entry.State = EntityState.Detached;
    }
}
