namespace EEMS.Expense.Infrastructure.Auth;

public class CurrentUser : ICurrentUser
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Email { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new List<string>();

    public bool HasRole(string role) => Roles.Contains(role);

    public CurrentUser(Guid id, Guid tenantId, string email, List<string> roles)
    {
        Id = id;
        TenantId = tenantId;
        Email = email;
        Roles = roles;
    }

    public CurrentUser() { }
}