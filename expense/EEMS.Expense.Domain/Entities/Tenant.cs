namespace EEMS.Expense.Domain.Entities;

public class Tenant : ITrackableEntity
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? CreatedById { get; set; }
    public Guid? UpdatedById { get; set; }
    public Guid? DeletedById { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<User> Users { get; set; } = new List<User>();
    public List<Category> Categories { get; set; } = new List<Category>();
    public List<ExpenseRoot> Expenses { get; set; } = new List<ExpenseRoot>();
}
