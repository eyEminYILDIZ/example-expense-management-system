namespace EEMS.Expense.Application.Users.Login;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPost("/users/login", async (Command command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToHttpResult();
        }).AllowAnonymous()
        .WithName("Login")
        .WithTags("Users")
        .WithSummary("Log in and get a JWT");
    }
}
