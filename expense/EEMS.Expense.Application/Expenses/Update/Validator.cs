using FluentValidation;

namespace EEMS.Expense.Application.Expenses.Update;

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Expense Root ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Expense Root ID must not be empty.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than zero.");

        RuleFor(x => x.Currency)
            .IsInEnum().WithMessage("Currency is not a valid value.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category ID is required.")
            .NotEqual(Guid.Empty).WithMessage("Category ID must not be empty.");
    }
}
