namespace EEMS.Expense.Application.Expenses.Detail;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapGet("/expenses/{id}", async (IMediator mediator, Guid id) =>
        {
            var result = await mediator.Send(new Query { Id = id });
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(SharedData.AdminRole, SharedData.HrRole, SharedData.PersonnelRole));
    }
}
