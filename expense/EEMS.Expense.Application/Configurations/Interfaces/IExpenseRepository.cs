namespace EEMS.Expense.Application.Interfaces;

public interface IExpenseRepository
{
    void Create(ExpenseRoot expense);
    Task<ExpenseRoot> GetById(Guid id);
    void Update(ExpenseRoot expense);
    void Delete(ExpenseRoot expense);
    Task<List<ExpenseRoot>> GetAll();
    Task<List<ExpenseRoot>> GetByUserId(Guid userId);
    // Approvals
    void CreateApproval(ExpenseApproval approval);
    Task<List<ExpenseApproval>> GetApprovalsByExpenseId(Guid expenseId);
    void UpdateApproval(ExpenseApproval approval);
    void DeleteApproval(ExpenseApproval approval);
}