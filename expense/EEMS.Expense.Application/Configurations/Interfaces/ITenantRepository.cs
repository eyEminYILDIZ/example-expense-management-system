namespace EEMS.Expense.Application.Interfaces;

public interface ITenantRepository
{
    void Create(Tenant tenant);
    Task<Tenant> GetById(Guid id);
    void Update(Tenant tenant);
    void Delete(Tenant tenant);
    Task<List<Tenant>> GetAll();
    Task<List<Tenant>> GetByUserId(Guid userId);
}