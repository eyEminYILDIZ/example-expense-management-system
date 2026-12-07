namespace EEMS.Expense.Application.Interfaces;

public interface ICurrentUser
{
    Guid Id { get; }
    Guid TenantId { get; }
    string Email { get; }
    List<string> Roles { get; }

    bool HasRole(string role);
}