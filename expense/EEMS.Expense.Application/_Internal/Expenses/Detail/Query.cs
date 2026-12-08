using EEMS.Common.Contracts.Internal;

namespace EEMS.Expense.Application._Internal.Expenses.Detail;

public class Query : IRequest<Result<ExpenseDetailResponse>>
{
    public Guid TenantId { get; set; }
    public Guid Id { get; set; }
}
