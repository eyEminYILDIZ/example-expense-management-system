namespace EEMS.Expense.Application.Expenses.Pendings;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapGet("/expenses/pendings", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new Query());
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(Constants.AdminRole, Constants.HrRole));
    }
}
