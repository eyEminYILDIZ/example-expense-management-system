namespace EEMS.Expense.Application.Users.Login;

public class Command : IRequest<Result<CommandResponse>>
{
    public string Email { get; set; }
}

public class CommandResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Email { get; set; }
    public string DisplayName { get; set; }
    public string JwtToken { get; set; }
}
