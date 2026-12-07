namespace EEMS.Expense.Application.Expenses.Create;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPost("/expenses", async (Command command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(SharedData.AdminRole, SharedData.HrRole, SharedData.PersonnelRole));
    }
}
