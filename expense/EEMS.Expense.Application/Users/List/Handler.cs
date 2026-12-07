namespace EEMS.Expense.Application.Users.List;

public class Handler : IRequestHandler<Query, Result<List<QueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork dbContext)
    {
        _unitOfWork = dbContext;
    }

    public async Task<Result<List<QueryResponse>>> Handle(Query request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.UserRepository.GetAll();

        return users.Select(user => new QueryResponse
        {
            Id = user.Id,
            TenantId = user.TenantId,
            DisplayName = user.DisplayName,
            Email = user.Email,
            Roles = user.RoleBindings.Select(rb => rb.Role.Name).ToList()
        }).ToList();
    }
}
