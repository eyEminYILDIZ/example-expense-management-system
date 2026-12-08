namespace EEMS.Expense.Application.Interfaces;

public interface ITenantRepository : IRepository<Tenant>
{
    Task<List<Tenant>> GetByUserId(Guid userId);
}