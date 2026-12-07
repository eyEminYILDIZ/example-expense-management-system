namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class UnitOfWork : IUnitOfWork
{
    private readonly ExpenseDbContext _context;
    public IExpenseRepository ExpenseRepository { get; }
    public ITenantRepository TenantRepository { get; }

    public UnitOfWork(ExpenseDbContext context)
    {
        _context = context;
        ExpenseRepository = new ExpenseRepository(_context);
        TenantRepository = new TenantRepository(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}