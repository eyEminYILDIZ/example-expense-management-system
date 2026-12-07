using Microsoft.EntityFrameworkCore;

namespace EEMS.Expense.Application.Interfaces;

public interface IExpenseDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<User> Users { get; }

    // Expense related entities
    DbSet<ExpenseRoot> ExpenseRoots { get; }
    DbSet<Category> Categories { get; }
    DbSet<ExpenseApproval> ExpenseApprovals { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}