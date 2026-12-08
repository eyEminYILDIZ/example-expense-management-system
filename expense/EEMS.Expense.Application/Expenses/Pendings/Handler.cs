namespace EEMS.Expense.Application.Expenses.Pendings;

public class Handler : IRequestHandler<Query, Result<PagedResponse<QueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuthService authService;

    public Handler(IUnitOfWork dbContext, IAuthService authService)
    {
        _unitOfWork = dbContext;
        this.authService = authService;
    }

    public async Task<Result<PagedResponse<QueryResponse>>> Handle(Query request, CancellationToken cancellationToken)
    {
        var (expenses, totalCount) = await _unitOfWork.ExpenseRepository.GetPendings(request.Filters, request.Skip, request.PerPageCount, cancellationToken);

        var items = expenses.Select(expense => new QueryResponse
        {
            Id = expense.Id,
            Description = expense.Description,
            ExpenseStatus = expense.ExpenseStatus,
            Amount = expense.Amount,
            Currency = expense.Currency,
        }).ToList();

        return new PagedResponse<QueryResponse>(items, request.CurrentPage, request.PerPageCount, totalCount);
    }
}
