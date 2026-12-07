namespace EEMS.Expense.Application.Expenses.Detail;

public class Handler : IRequestHandler<Query, Result<QueryResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork dbContext)
    {
        _unitOfWork = dbContext;
    }

    public async Task<Result<QueryResponse>> Handle(Query request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.ExpenseRepository.GetById(request.Id);

        if (expense == null)
            throw new CustomValidationException("Expense not found");

        return new QueryResponse
        {
            Id = expense.Id,
            Description = expense.Description,
            ExpenseStatus = expense.ExpenseStatus,
            Amount = expense.Amount,
            Currency = expense.Currency,
            // TODO: add current user role checks
            IsApprovableByCurrentUser = expense.ExpenseStatus == ExpenseStatus.Pending,
            Approvals = expense.Approvals.Select(approval => new QueryResponse.ApprovalResponse
            {
                ApprovalStatus = approval.ApprovalStatus,
                UserMessage = approval.UserMessage,
                ApprovalDate = approval.ApprovalDate
            }).ToList()
        };
    }
}
