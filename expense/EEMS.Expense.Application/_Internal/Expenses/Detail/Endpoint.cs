namespace EEMS.Expense.Application._Internal.Expenses.Detail;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapGet($"{ApiKeyDefaults.RoutePrefix}/expenses/detail", async (IMediator mediator, Guid tenantId, Guid id) =>
        {
            var result = await mediator.Send(new Query { TenantId = tenantId, Id = id });
            return result.ToHttpResult();
        }).RequireAuthorization(ApiKeyDefaults.Policy)
        .WithName("GetExpenseInternal")
        .WithTags("Internal")
        .WithSummary("Get expense details (service-to-service)");
    }
}
