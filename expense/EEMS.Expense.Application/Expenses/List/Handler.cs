namespace EEMS.Expense.Application.Expenses.List;

public class Handler : IRequestHandler<Query, Result<List<QueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService jwtService;

    public Handler(IUnitOfWork dbContext, IJwtService jwtService)
    {
        _unitOfWork = dbContext;
        this.jwtService = jwtService;
    }

    public async Task<Result<List<QueryResponse>>> Handle(Query request, CancellationToken cancellationToken)
    {
        var expenses = await _unitOfWork.ExpenseRepository.GetAll();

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
