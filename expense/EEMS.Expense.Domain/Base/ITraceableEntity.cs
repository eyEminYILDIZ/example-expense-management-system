namespace EEMS.Expense.Domain.Base;

public interface ITrackableEntity : ICoreEntity
{
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}