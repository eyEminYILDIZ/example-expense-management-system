namespace EEMS.Notification.Application.NotificationRoots.List;

public class Handler : IRequestHandler<Query, Result<List<QueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<QueryResponse>>> Handle(Query request, CancellationToken cancellationToken)
    {
        var notifications = await _unitOfWork.NotificationRootRepository.GetAll(cancellationToken);

        return notifications.Select(notification => new QueryResponse
        {
            Id = notification.Id,
            Title = notification.Title,
            Description = notification.Description,
            CreatedAt = notification.CreatedAt,
            SentAt = notification.SentAt,
            SentChannel = notification.SentChannel,
        }).ToList();
    }
}
