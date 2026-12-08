namespace EEMS.Notification.Application.NotificationRoots.List;

public class Query : PagedRequest, IRequest<Result<PagedResponse<QueryResponse>>>
{}

public class QueryResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }
    public string? SentChannel { get; set; }
}
