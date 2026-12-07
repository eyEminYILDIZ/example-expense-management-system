using FluentValidation;

namespace EEMS.Expense.Application.Expenses.Reject;

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.ExpenseRootId)
            .NotEmpty().WithMessage("Expense Root ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Expense Root ID must not be empty.");

        RuleFor(x => x.UserMessage)
            .MinimumLength(20).WithMessage("User message must be at least 20 characters.")
            .MaximumLength(500).WithMessage("User message must not exceed 500 characters.");
    }
}
