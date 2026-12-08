using EEMS.Common.Contracts.Internal;

namespace EEMS.Expense.Application._Internal.Users.ListRoleUsers;

public class Query : IRequest<Result<List<RoleUserResponse>>>
{
    public Guid TenantId { get; set; }
    public string Role { get; set; } = string.Empty;
}
