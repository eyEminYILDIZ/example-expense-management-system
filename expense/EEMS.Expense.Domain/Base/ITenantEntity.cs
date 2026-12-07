namespace EEMS.Expense.Domain.Base;

public interface ITenantEntity : ICoreEntity
{
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; }
}