using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace EEMS.Common.Contracts.Api;

public interface IEndpoint
{
    RouteHandlerBuilder MapEndpoint(WebApplication app);
}
