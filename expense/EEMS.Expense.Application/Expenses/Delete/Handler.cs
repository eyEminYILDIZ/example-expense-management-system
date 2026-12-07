using EEMS.Expense.Application.Temporary;

namespace EEMS.Expense.Application.Expenses.Delete;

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

        if (expense.IsDeleted)
            throw new ValidationException("Expense has already been deleted.");

        // TODO: make sure user deletes it's own expense

        // soft delete
        _unitOfWork.ExpenseRepository.Delete(expense);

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
