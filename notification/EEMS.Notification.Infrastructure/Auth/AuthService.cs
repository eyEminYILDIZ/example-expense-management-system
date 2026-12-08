using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace EEMS.Notification.Infrastructure.Auth;

public class AuthService : IAuthService
{
    private readonly IHttpContextAccessor _accessor;

    public AuthService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public ICurrentUser? ParseUserFromJwt()
    {
        var principal = _accessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
            return null;

        if (!Guid.TryParse(principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ||
            !Guid.TryParse(principal.FindFirst("tenantId")?.Value, out var tenantId))
            return null;

        var email = principal.FindFirst(JwtRegisteredClaimNames.Email)?.Value ?? string.Empty;
        var roles = principal.FindAll("roles").Select(c => c.Value).ToList();

        return new CurrentUser(id, tenantId, email, roles);
    }
}
