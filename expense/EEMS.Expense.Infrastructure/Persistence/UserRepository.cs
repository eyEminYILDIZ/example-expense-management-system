namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly ExpenseDbContext _context;
    private readonly IAuthService _authService;

    public UserRepository(ExpenseDbContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    public void Create(User user)
    {
        _context.Users.Add(user);
    }

    // soft delete
    public void Delete(User user)
    {
        user.IsDeleted = true;
        _context.Users.Update(user);
    }

    public async Task<(List<User> Items, int TotalCount)> GetAll(int skip, int take, CancellationToken cancellationToken)
    {
        var totalCount = await _context.Users.CountAsync(cancellationToken);
        var items = await _context.Users
                                  .Include(u => u.RoleBindings).ThenInclude(rb => rb.Role)
                                  .OrderBy(u => u.DisplayName)
                                  .ThenBy(u => u.Id)
                                  .Skip(skip)
                                  .Take(take)
                                  .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<User> GetById(Guid id)
    {
        return await _context.Users
                                .Include(u => u.RoleBindings).ThenInclude(rb => rb.Role)
                                .Where(u => u.Id == id)
                                .FirstOrDefaultAsync();
    }

    public async Task<List<User>> GetByUserId(Guid userId)
    {
        return await _context.Users
                             .Where(u => u.Id == userId)
                             .ToListAsync();
    }
    public async Task<User> GetByEmail(string email)
    {
        // login runs before there is a JWT, so there is no tenant to filter by
        return await _context.Users
                                .IgnoreQueryFilters([ExpenseDbContext.TenantFilter])
                                .Include(u => u.RoleBindings).ThenInclude(rb => rb.Role)
                                .Where(u => u.Email == email.ToLowerInvariant())
                                .FirstOrDefaultAsync();
    }

    public async Task<List<User>> GetByRoleForTenant(Guid tenantId, string roleName, CancellationToken cancellationToken)
    {
        // only the tenant filter is dropped (soft delete stays), so the tenant is checked here
        return await _context.Users
                             .IgnoreQueryFilters([ExpenseDbContext.TenantFilter])
                             .Where(u => u.TenantId == tenantId
                                         && u.RoleBindings.Any(rb => rb.TenantId == tenantId && rb.Role.Name == roleName.ToLowerInvariant()))
                             .ToListAsync(cancellationToken);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }
}