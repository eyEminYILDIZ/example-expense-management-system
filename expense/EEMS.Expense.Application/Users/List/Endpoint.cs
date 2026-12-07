namespace EEMS.Expense.Application.Users.List;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapGet("/users", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new Query());
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(SharedData.AdminRole));
    }
}
