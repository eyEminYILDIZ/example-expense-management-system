namespace EEMS.Expense.Domain.Entities;

public class ExpenseApproval : ITenantEntity
{
    public Guid Id { get; set; }
    public string UserMessage { get; set; } = string.Empty;
    public DateTime? ApprovalDate { get; set; }
    public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
    public int Index { get; set; }

    public Guid? ApprovedById { get; set; }
    public User? ApprovedBy { get; set; }

    public Guid ExpenseRootId { get; set; }
    public ExpenseRoot ExpenseRoot { get; set; }

    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; }
}
