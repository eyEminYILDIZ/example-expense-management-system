namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ExpenseDbContext context) : base(context)
    {
    }

    protected override IQueryable<User> IncludeForDetail(IQueryable<User> query) => IncludeRoles(query);

    protected override IQueryable<User> IncludeForList(IQueryable<User> query) => IncludeRoles(query);

    protected override IOrderedQueryable<User> Order(IQueryable<User> query) =>
        query.OrderBy(u => u.DisplayName).ThenBy(u => u.Id);

    private static IQueryable<User> IncludeRoles(IQueryable<User> query) =>
        query.Include(u => u.RoleBindings).ThenInclude(rb => rb.Role);

    public Task<List<User>> GetByUserId(Guid userId)
    {
        return Set.Where(u => u.Id == userId)
                  .ToListAsync();
    }

    public Task<User> GetByEmail(string email)
    {
        // login runs before there is a JWT, so there is no tenant to filter by
        return IncludeRoles(Set.IgnoreQueryFilters([ExpenseDbContext.TenantFilter]))
                    .Where(u => u.Email == email.ToLowerInvariant())
                    .FirstOrDefaultAsync();
    }

    public Task<List<User>> GetByRoleForTenant(Guid tenantId, string roleName, CancellationToken cancellationToken)
    {
        // only the tenant filter is dropped (soft delete stays), so the tenant is checked here
        return Set.IgnoreQueryFilters([ExpenseDbContext.TenantFilter])
                  .Where(u => u.TenantId == tenantId
                              && u.RoleBindings.Any(rb => rb.TenantId == tenantId && rb.Role.Name == roleName.ToLowerInvariant()))
                  .ToListAsync(cancellationToken);
    }
}
