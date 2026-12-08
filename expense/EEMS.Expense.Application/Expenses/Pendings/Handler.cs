namespace EEMS.Expense.Application.Expenses.Pendings;

public class Handler : IRequestHandler<Query, Result<List<QueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthService authService;

    public Handler(IUnitOfWork dbContext, IAuthService authService)
    {
        _unitOfWork = dbContext;
        this.authService = authService;
    }

    public async Task<Result<List<QueryResponse>>> Handle(Query request, CancellationToken cancellationToken)
    {
        var expenses = await _unitOfWork.ExpenseRepository.GetPendings();

        return expenses.Select(expense => new QueryResponse
        {
            Id = expense.Id,
            Description = expense.Description,
            ExpenseStatus = expense.ExpenseStatus,
            Amount = expense.Amount,
            Currency = expense.Currency,
        }).ToList();
    }
}
