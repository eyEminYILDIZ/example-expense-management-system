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
        }).RequireAuthorization(p => p.RequireRole(Constants.AdminRole, Constants.HrRole, Constants.PersonnelRole))
        .WithName("SubmitExpense")
        .WithTags("Expenses")
        .WithSummary("Submit an expense for approval");
    }
}
