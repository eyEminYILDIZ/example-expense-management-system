namespace EEMS.Expense.Application.Expenses.Delete;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapDelete("/expenses/{id}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new Command { Id = id });
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(SharedData.AdminRole, SharedData.HrRole, SharedData.PersonnelRole));
    }
}
