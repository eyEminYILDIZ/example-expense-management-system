namespace EEMS.Expense.Application.Expenses.Submit;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPost("/expenses/{expenseId}/submit", async (Guid expenseId, Command command, IMediator mediator) =>
        {
            command.Id = expenseId;
            var result = await mediator.Send(command);
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(SharedData.AdminRole, SharedData.HrRole, SharedData.PersonnelRole));
    }
}
