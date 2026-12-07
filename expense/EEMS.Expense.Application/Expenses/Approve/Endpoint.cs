namespace EEMS.Expense.Application.Expenses.Approve;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPut("/expenses/{expenseId}/approve", async (Guid expenseId, Command command, IMediator mediator) =>
        {
            command.ExpenseRootId = expenseId;
            var result = await mediator.Send(command);
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(SharedData.AdminRole, SharedData.HrRole));
    }
}
