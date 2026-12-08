namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class TenantRepository : Repository<Tenant>, ITenantRepository
{
    public TenantRepository(ExpenseDbContext context) : base(context)
    {
    }

    public Task<List<Tenant>> GetByUserId(Guid userId)
    {
        return Set.Where(e => e.Users.Any(u => u.Id == userId)).ToListAsync();
    }
}
