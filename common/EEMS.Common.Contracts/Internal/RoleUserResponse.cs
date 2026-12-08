namespace EEMS.Common.Contracts.Internal;

// item of GET /_internal/users/list-role-users, shared with the calling services
public class RoleUserResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}
