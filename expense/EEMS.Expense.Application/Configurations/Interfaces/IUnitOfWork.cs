namespace EEMS.Expense.Application.Interfaces;

public interface IUnitOfWork
{
    IExpenseRepository ExpenseRepository { get; }
    ITenantRepository TenantRepository { get; }

    Task<int> SaveChangesAsync();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    void Dispose();
}