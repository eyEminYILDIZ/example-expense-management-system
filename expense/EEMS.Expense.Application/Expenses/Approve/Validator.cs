using FluentValidation;

namespace EEMS.Expense.Application.Expenses.Approve;

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.ExpenseRootId)
            .NotEmpty().WithMessage("Expense Root ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Expense Root ID must not be empty.");
    }
}
