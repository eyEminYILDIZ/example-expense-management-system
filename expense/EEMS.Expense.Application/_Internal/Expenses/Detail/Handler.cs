using EEMS.Common.Contracts.Internal;

namespace EEMS.Expense.Application._Internal.Expenses.Detail;

public class Handler : IRequestHandler<Query, Result<ExpenseDetailResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ExpenseDetailResponse>> Handle(Query request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.ExpenseRepository.GetByIdForTenant(request.TenantId, request.Id, cancellationToken);

        if (expense == null)
            return Error.NotFound;

        return new ExpenseDetailResponse
        {
            Id = expense.Id,
            Description = expense.Description,
            Amount = expense.Amount,
            Currency = expense.Currency.ToString(),
            ExpenseStatus = expense.ExpenseStatus,
            RequestedBy = new ExpenseDetailResponse.UserResponse()
            {
                Id = expense.RequestedBy.Id,
                Email = expense.RequestedBy.Email,
                DisplayName = expense.RequestedBy.DisplayName,
            },
            Approvals = expense.Approvals
                .OrderBy(a => a.Index)
                .Select(a => new ExpenseDetailResponse.ApprovalResponse
                {
                    ApprovalStatus = a.ApprovalStatus.ToString(),
                    UserMessage = a.UserMessage,
                    ApprovalDate = a.ApprovalDate
                })
                .ToList()
        };
    }
}
