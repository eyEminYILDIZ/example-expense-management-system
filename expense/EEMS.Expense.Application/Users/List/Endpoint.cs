namespace EEMS.Expense.Application.Users.List;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPost("/users/list", async (Query? query, IMediator mediator) =>
        {
            var result = await mediator.Send(query ?? new Query());
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(Constants.AdminRole))
        .WithName("ListUsers")
        .WithTags("Users")
        .WithSummary("List users");
    }
}
