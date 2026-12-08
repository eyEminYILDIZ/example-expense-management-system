namespace EEMS.Expense.Application.Expenses.List;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPost("/expenses/list", async (Query? query, IMediator mediator) =>
        {
            var result = await mediator.Send(query ?? new Query());
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(Constants.AdminRole, Constants.HrRole, Constants.PersonnelRole))
        .WithName("ListExpenses")
        .WithTags("Expenses")
        .WithSummary("List expenses");
    }
}
