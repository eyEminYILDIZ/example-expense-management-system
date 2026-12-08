namespace EEMS.Notification.Application.NotificationRoots.List;

public class Handler : IRequestHandler<Query, Result<PagedResponse<QueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PagedResponse<QueryResponse>>> Handle(Query request, CancellationToken cancellationToken)
    {
        var (notifications, totalCount) = await _unitOfWork.NotificationRootRepository.GetAll(request.Skip, request.PerPageCount, cancellationToken);

        var items = notifications.Select(notification => new QueryResponse
        {
            Id = notification.Id,
            Title = notification.Title,
            Description = notification.Description,
            CreatedAt = notification.CreatedAt,
            SentAt = notification.SentAt,
            SentChannel = notification.SentChannel,
        }).ToList();

        return new PagedResponse<QueryResponse>(items, request.CurrentPage, request.PerPageCount, totalCount);
    }
}
