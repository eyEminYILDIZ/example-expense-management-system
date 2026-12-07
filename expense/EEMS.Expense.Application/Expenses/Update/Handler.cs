namespace EEMS.Expense.Application.Expenses.Update;

public class Handler : IRequestHandler<Command, Result<CommandResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public Handler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CommandResponse>> Handle(Command request, CancellationToken cancellationToken)
    {
        var expense = await _unitOfWork.ExpenseRepository.GetById(request.Id);

        if (expense.ExpenseStatus != ExpenseStatus.Draft)
            throw new ValidationException("Expense must be in Draft status to be updated.");

        // TODO: check the current user is expense creator

        // update properties
        expense.Amount = request.Amount;
        expense.Currency = request.Currency;
        expense.Description = request.Description;
        expense.CategoryId = request.CategoryId;
        _unitOfWork.ExpenseRepository.Update(expense);

        // commit changes
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CommandResponse
        {
            Id = expense.Id,
            Amount = expense.Amount,
            Currency = expense.Currency,
            Description = expense.Description,
            ExpenseStatus = expense.ExpenseStatus
        };
    }
}
