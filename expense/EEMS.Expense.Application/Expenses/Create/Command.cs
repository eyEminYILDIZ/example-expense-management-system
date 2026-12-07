namespace EEMS.Expense.Application.Expenses.Create;

public class Command : IRequest<Result<CommandResponse>>
{
    public double Amount { get; set; }
    public Currency Currency { get; set; }
    public string Description { get; set; }
    // 
    public Guid CategoryId { get; set; }
}

public class CommandResponse
{
    public Guid Id { get; set; }
    public double Amount { get; set; }
    public Currency Currency { get; set; }
    public string Description { get; set; }
    public ExpenseStatus ExpenseStatus { get; set; }

}
