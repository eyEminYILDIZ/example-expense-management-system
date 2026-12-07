using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EEMS.Expense.Infrastructure.Auth;

public class AuthService : IAuthService
{
    private readonly JwtParameters _jwtParameters;

    private readonly IHttpContextAccessor _accessor;

    public AuthService(JwtParameters jwtParameters, IHttpContextAccessor accessor)
    {
        _jwtParameters = jwtParameters;
        _accessor = accessor;
    }

    public string GenerateToken(User user)
    {
        var userRoles = user.RoleBindings.Select(rb => rb.Role.Name).ToList();

        // Implement JWT token generation logic here
        // use symetric key
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtParameters.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),   
            // use tenantId claim if available
            new Claim("tenantId", user.TenantId.ToString())
        };
        // one claim per role, so RequireRole can match each of them
        claims.AddRange(userRoles.Select(role => new Claim("roles", role)));
        var token = new JwtSecurityToken(
            issuer: _jwtParameters.Issuer,
            audience: _jwtParameters.Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(_jwtParameters.ExpirationMinutes),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ICurrentUser ParseUserFromJwt()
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