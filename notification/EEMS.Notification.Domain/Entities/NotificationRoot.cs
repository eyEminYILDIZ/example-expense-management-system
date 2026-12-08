using EEMS.Notification.Domain.Base;

namespace EEMS.Notification.Domain.Entities;

public class NotificationRoot : ITrackableEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? SentAt { get; set; }
    public string? SentChannel { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
}
