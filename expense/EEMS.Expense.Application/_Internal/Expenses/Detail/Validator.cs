namespace EEMS.Expense.Application._Internal.Expenses.Detail;

public class Validator : AbstractValidator<Query>
{
    public Validator()
    {
        RuleFor(x => x.TenantId).NotEmpty().WithMessage("Tenant ID is required.");
        RuleFor(x => x.Id).NotEmpty().WithMessage("Expense Root ID is required.");
    }
}
