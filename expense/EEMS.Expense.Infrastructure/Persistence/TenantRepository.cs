namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class TenantRepository : ITenantRepository
{
    private readonly ExpenseDbContext _context;
    private readonly IAuthService _jwtService;

    public TenantRepository(ExpenseDbContext context, IAuthService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public void Create(Tenant tenant)
    {
        _context.Tenants.Add(tenant);
    }

    public void Delete(Tenant tenant)
    {
        tenant.IsDeleted = true;
        _context.Tenants.Update(tenant);
    }

    public Task<List<Tenant>> GetAll()
    {
        return _context.Tenants.Where(e => !e.IsDeleted).ToListAsync();
    }

    public async Task<Tenant> GetById(Guid id)
    {
        return await _context.Tenants.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
    }

    public async Task<List<Tenant>> GetByUserId(Guid userId)
    {
        return await _context.Tenants.Where(e => e.Users.Any(u => u.Id == userId) && !e.IsDeleted).ToListAsync();
    }

    public void Update(Tenant tenant)
    {
        _context.Tenants.Update(tenant);
    }
}