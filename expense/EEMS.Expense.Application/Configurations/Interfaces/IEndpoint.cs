using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace EEMS.Expense.Application.Interfaces;

public interface IEndpoint
{
    RouteHandlerBuilder MapEndpoint(WebApplication app);
}
