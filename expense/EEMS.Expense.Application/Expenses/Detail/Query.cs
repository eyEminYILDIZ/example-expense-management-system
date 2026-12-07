namespace EEMS.Expense.Application.Expenses.Detail;

public class Query : IRequest<Result<QueryResponse>>
{
    public Guid Id { get; set; }
}

public class QueryResponse
{
    public Guid Id { get; set; }
    public string Description { get; set; }
    public ExpenseStatus ExpenseStatus { get; set; }
    public double Amount { get; set; }
    public Currency Currency { get; set; }
    public bool IsApprovableByCurrentUser { get; set; }
    public List<ApprovalResponse> Approvals { get; set; } = new List<ApprovalResponse>();

    public class ApprovalResponse
    {
        public ApprovalStatus ApprovalStatus { get; set; }
        public string UserMessage { get; set; }
        public DateTime? ApprovalDate { get; set; }
    }
}

