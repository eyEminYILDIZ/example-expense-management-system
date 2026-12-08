using EEMS.Common.Contracts.Internal;

namespace EEMS.Notification.Application.Interfaces;

public interface IExpenseApiClient
{
    // null when the expense does not exist, throws when the call itself fails
    Task<ExpenseDetailResponse?> GetExpenseDetail(Guid tenantId, Guid expenseId, CancellationToken cancellationToken);

    // empty when no user of the tenant has the role, throws when the call itself fails
    Task<List<RoleUserResponse>> ListRoleUsers(Guid tenantId, string role, CancellationToken cancellationToken);
}
