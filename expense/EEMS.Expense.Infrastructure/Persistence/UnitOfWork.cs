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
        TenantRepository = new TenantRepository(_context);
        UserRepository = new UserRepository(_context);
        DomainEventRepository = new DomainEventRepository(_context);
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