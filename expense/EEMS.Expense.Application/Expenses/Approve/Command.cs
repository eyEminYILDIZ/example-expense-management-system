namespace EEMS.Expense.Application.Expenses.Approve;

public class Command : IRequest<Result<CommandResponse>>
{
    public Guid ExpenseRootId { get; set; }
    public string UserMessage { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; }
}

public class CommandResponse
{
    public Guid Id { get; set; }
    public double Amount { get; set; }
    public Currency Currency { get; set; }
    public string Description { get; set; }
    public ExpenseStatus ExpenseStatus { get; set; }

}
