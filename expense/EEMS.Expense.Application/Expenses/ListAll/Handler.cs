namespace EEMS.Expense.Application.Expenses.ListAll;

public class Handler : IRequestHandler<Query, Result<List<QueryResponse>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork dbContext)
    {
        _unitOfWork = dbContext;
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
