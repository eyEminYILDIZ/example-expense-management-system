using EEMS.Expense.Application.Expenses;

namespace EEMS.Expense.Application.Interfaces;

public interface IExpenseRepository
{
    void Create(ExpenseRoot expense);
    Task<ExpenseRoot> GetById(Guid id);
    // for callers without a user (internal endpoints): the tenant is given explicitly, no role checks
    Task<ExpenseRoot> GetByIdForTenant(Guid tenantId, Guid id, CancellationToken cancellationToken);
    void Update(ExpenseRoot expense);
    void Delete(ExpenseRoot expense);
    Task<(List<ExpenseRoot> Items, int TotalCount)> GetAll(ExpenseFilters? filters, int skip, int take, CancellationToken cancellationToken);
    // pending expenses whose approval step for the current user's roles is still pending
    Task<(List<ExpenseRoot> Items, int TotalCount)> GetPendings(ExpenseFilters? filters, int skip, int take, CancellationToken cancellationToken);
    Task<List<ExpenseRoot>> GetByUserId(Guid userId);
    // Approvals
    void CreateApproval(ExpenseApproval approval);
    Task<List<ExpenseApproval>> GetApprovalsByExpenseId(Guid expenseId);
    void UpdateApproval(ExpenseApproval approval);
    void DeleteApproval(ExpenseApproval approval);
}