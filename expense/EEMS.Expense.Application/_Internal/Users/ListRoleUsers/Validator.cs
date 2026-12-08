namespace EEMS.Expense.Application._Internal.Users.ListRoleUsers;

public class Validator : AbstractValidator<Query>
{
    public Validator()
    {
        RuleFor(x => x.TenantId).NotEmpty().WithMessage("Tenant ID is required.");
        RuleFor(x => x.Role).NotEmpty().WithMessage("Role is required.");
    }
}
