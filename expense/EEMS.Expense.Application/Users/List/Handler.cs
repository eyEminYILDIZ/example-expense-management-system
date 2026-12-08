namespace EEMS.Expense.Application.Users.List;

public class Handler : IRequestHandler<Query, Result<PagedResponse<QueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork dbContext)
    {
        _unitOfWork = dbContext;
    }

    public async Task<Result<PagedResponse<QueryResponse>>> Handle(Query request, CancellationToken cancellationToken)
    {
        var (users, totalCount) = await _unitOfWork.UserRepository.GetAll(request.Skip, request.PerPageCount, cancellationToken);

        var items = users.Select(user => new QueryResponse
        {
            Id = user.Id,
            TenantId = user.TenantId,
            DisplayName = user.DisplayName,
            Email = user.Email,
            Roles = user.RoleBindings.Select(rb => rb.Role.Name).ToList()
        }).ToList();

        return new PagedResponse<QueryResponse>(items, request.CurrentPage, request.PerPageCount, totalCount);
    }
}
