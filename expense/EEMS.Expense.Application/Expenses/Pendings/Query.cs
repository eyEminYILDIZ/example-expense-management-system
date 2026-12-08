namespace EEMS.Expense.Application.Expenses.Pendings;

public class Query : IRequest<Result<List<QueryResponse>>>
{
}

public class QueryResponse
{
    public Guid Id { get; set; }
    public string Description { get; set; }
    public ExpenseStatus ExpenseStatus { get; set; }
    public double Amount { get; set; }
    public Currency Currency { get; set; }
}

