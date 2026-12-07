using EEMS.Expense.Application.Interfaces;

namespace EEMS.Expense.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ExpenseDbContext _context;
    public IExpenseRepository ExpenseRepository { get; }
    public ITenantRepository TenantRepository { get; }
    public IUserRepository UserRepository { get; }
    public IDomainEventRepository DomainEventRepository { get; }

    public UnitOfWork(ExpenseDbContext context, IAuthService authService)
    {
        _context = context;
        ExpenseRepository = new ExpenseRepository(_context, authService);
        TenantRepository = new TenantRepository(_context, authService);
        UserRepository = new UserRepository(_context, authService);
        DomainEventRepository = new DomainEventRepository(_context, authService);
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