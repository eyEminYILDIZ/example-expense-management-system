using EEMS.Common.Contracts.Internal;

namespace EEMS.Expense.Application._Internal.Users.ListRoleUsers;

public class Handler : IRequestHandler<Query, Result<List<RoleUserResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<RoleUserResponse>>> Handle(Query request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.UserRepository.GetByRoleForTenant(request.TenantId, request.Role, cancellationToken);

        return users.Select(user => new RoleUserResponse
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName
        }).ToList();
    }
}
