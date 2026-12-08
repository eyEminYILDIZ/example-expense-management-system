namespace EEMS.Expense.Application.Expenses.Pendings;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPost("/expenses/pendings/list", async (Query? query, IMediator mediator) =>
        {
            var result = await mediator.Send(query ?? new Query());
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(Constants.AdminRole, Constants.HrRole))
        .WithName("ListPendingExpenses")
        .WithTags("Expenses")
        .WithSummary("List pending expenses");
    }
}
