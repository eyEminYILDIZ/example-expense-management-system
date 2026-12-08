using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EEMS.Common.Contracts.Auth;

public class ApiKeyOptions : AuthenticationSchemeOptions
{
    public string ApiKey { get; set; } = string.Empty;
}

public class ApiKeyAuthenticationHandler(IOptionsMonitor<ApiKeyOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<ApiKeyOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ApiKeyDefaults.HeaderName, out var provided))
            return Task.FromResult(AuthenticateResult.NoResult());

        // an empty configured key must never match, and the comparison must not leak timing
        if (string.IsNullOrWhiteSpace(Options.ApiKey) || !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(provided.ToString()), Encoding.UTF8.GetBytes(Options.ApiKey)))
            return Task.FromResult(AuthenticateResult.Fail("Invalid API key."));

        var principal = new ClaimsPrincipal(new ClaimsIdentity(Scheme.Name));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
    }
}

public static class ApiKeyExtensions
{
    public static IServiceCollection AddInternalApiKey(this IServiceCollection services, string? apiKey)
    {
        services.AddAuthentication()
            .AddScheme<ApiKeyOptions, ApiKeyAuthenticationHandler>(ApiKeyDefaults.Scheme,
                options => options.ApiKey = apiKey ?? string.Empty);

        services.AddAuthorizationBuilder()
            .AddPolicy(ApiKeyDefaults.Policy, policy => policy
                .AddAuthenticationSchemes(ApiKeyDefaults.Scheme)
                .RequireAuthenticatedUser());

        return services;
    }

    // safety net: nothing under /_internal is reachable without the API key, even if an endpoint forgets the policy.
    // Must run after UseAuthorization.
    public static IApplicationBuilder UseInternalApiKeyGuard(this IApplicationBuilder app) =>
        app.UseWhen(context => context.Request.Path.StartsWithSegments(ApiKeyDefaults.RoutePrefix),
            branch => branch.Use(async (context, next) =>
            {
                var result = await context.AuthenticateAsync(ApiKeyDefaults.Scheme);
                if (!result.Succeeded)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                await next(context);
            }));
}
