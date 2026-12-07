using FluentValidation;

namespace EEMS.Expense.Application.Expenses.Delete;

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Expense Root ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Expense Root ID must not be empty.");
    }
}
