namespace EEMS.Expense.Application.Expenses;

// every filter is optional
public class ExpenseFilters
{
    // MinDate and MaxDate are compared with RequestDate, both days included
    public DateOnly? MinDate { get; set; }
    public DateOnly? MaxDate { get; set; }
    public Guid? CategoryId { get; set; }
    public ExpenseStatus? Status { get; set; }
}

public class ExpenseFiltersValidator : AbstractValidator<ExpenseFilters>
{
    public ExpenseFiltersValidator()
    {
        RuleFor(x => x.MaxDate)
            .GreaterThanOrEqualTo(x => x.MinDate)
            .When(x => x.MinDate.HasValue && x.MaxDate.HasValue)
            .WithMessage("MaxDate cannot be earlier than MinDate.");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage($"Status must be one of: {string.Join(", ", Enum.GetValues<ExpenseStatus>().Select(s => $"{(int)s} ({s})"))}.");
    }
}
