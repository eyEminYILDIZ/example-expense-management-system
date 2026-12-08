namespace EEMS.Expense.Application.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<List<User>> GetByUserId(Guid userId);
    Task<User> GetByEmail(string email);
    // for callers without a user (internal endpoints): the tenant is given explicitly
    Task<List<User>> GetByRoleForTenant(Guid tenantId, string roleName, CancellationToken cancellationToken);
}