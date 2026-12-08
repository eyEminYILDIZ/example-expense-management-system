using EEMS.Notification.Domain.Base;

namespace EEMS.Notification.Domain.Entities;

// Inbox: Id is the incoming EventId, so the primary key rejects duplicates.
public class ProcessedDomainEvent : ICoreEntity
{
    public Guid Id { get; set; }
    public string EventName { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
}
