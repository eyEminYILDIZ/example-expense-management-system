namespace EEMS.Expense.Application.Interfaces;

public interface IUserRepository
{
    void Create(User user);
    Task<User> GetById(Guid id);
    void Update(User user);
    void Delete(User user);
    Task<(List<User> Items, int TotalCount)> GetAll(int skip, int take, CancellationToken cancellationToken);
    Task<List<User>> GetByUserId(Guid userId);
    Task<User> GetByEmail(string email);
    // for callers without a user (internal endpoints): the tenant is given explicitly
    Task<List<User>> GetByRoleForTenant(Guid tenantId, string roleName, CancellationToken cancellationToken);
}