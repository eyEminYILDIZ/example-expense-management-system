namespace EEMS.Expense.Domain.Entities;

public class User : ITenantEntity, ITrackableEntity
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; }

    public List<RoleBinding> RoleBindings { get; set; } = new List<RoleBinding>();
}
