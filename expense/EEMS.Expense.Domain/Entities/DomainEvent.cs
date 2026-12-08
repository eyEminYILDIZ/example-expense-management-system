namespace EEMS.Expense.Domain.Entities;

public class DomainEvent : ITrackableEntity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid PrimaryEntityId { get; set; }
    public Guid SecondaryEntityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string UserMessage { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;

    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? UpdatedById { get; set; }
    public Guid? DeletedById { get; set; }

    public Guid? CreatedById { get; set; }
    public User CreatedBy { get; set; }

}
