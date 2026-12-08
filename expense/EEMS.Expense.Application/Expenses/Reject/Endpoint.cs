namespace EEMS.Expense.Application.Expenses.Reject;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPut("/expenses/{expenseId}/reject", async (Guid expenseId, Command command, IMediator mediator) =>
        {
            command.ExpenseRootId = expenseId;
            var result = await mediator.Send(command);
            return result.ToHttpResult();
        }).RequireAuthorization(p => p.RequireRole(Constants.AdminRole, Constants.HrRole))
        .WithName("RejectExpense")
        .WithTags("Expenses")
        .WithSummary("Reject an expense");
    }
}
