namespace EEMS.Expense.Domain.Entities;

public class ExpenseRoot : ITenantEntity, ITrackableEntity
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? UpdatedById { get; set; }
    public Guid? DeletedById { get; set; }

    public string Description { get; set; } = string.Empty;
    public double Amount { get; set; }
    public Currency Currency { get; set; } = Currency.TRY;
    public DateTime RequestDate { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public ExpenseStatus ExpenseStatus { get; set; } = ExpenseStatus.Pending;

    public Guid? ApprovedById { get; set; }
    public User? ApprovedBy { get; set; }

    public Guid RequestedById { get; set; }
    public User RequestedBy { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; }

    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; }

    public List<ExpenseApproval> Approvals { get; set; } = new List<ExpenseApproval>();
}
