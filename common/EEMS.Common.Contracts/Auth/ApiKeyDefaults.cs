namespace EEMS.Common.Contracts.Auth;

// service-to-service authentication for the /_internal/* endpoints
public static class ApiKeyDefaults
{
    public const string Scheme = "ApiKey";
    public const string Policy = "Internal";
    public const string HeaderName = "X-Api-Key";
    public const string ConfigurationKey = "InternalApi:ApiKey";
    public const string RoutePrefix = "/_internal";
}
