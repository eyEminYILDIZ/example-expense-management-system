namespace EEMS.Expense.Application.Expenses.Pendings;

public class Validator : PagedRequestValidator<Query>
{
    public Validator()
    {
        RuleFor(x => x.Filters!).SetValidator(new ExpenseFiltersValidator()).When(x => x.Filters is not null);
    }
}
