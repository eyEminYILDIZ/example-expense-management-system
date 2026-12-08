namespace EEMS.Expense.Application.Expenses.Update;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPut("/expenses/{expenseId}", async (Guid expenseId, Command command, IMediator mediator) =>
        {
            command.Id = expenseId;
            var result = await mediator.Send(command);
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(Constants.AdminRole, Constants.HrRole, Constants.PersonnelRole))
        .WithName("UpdateExpense")
        .WithTags("Expenses")
        .WithSummary("Update an expense");
    }
}
