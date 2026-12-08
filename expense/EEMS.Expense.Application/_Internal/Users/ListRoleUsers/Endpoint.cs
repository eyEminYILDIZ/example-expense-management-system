namespace EEMS.Expense.Application._Internal.Users.ListRoleUsers;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapGet($"{ApiKeyDefaults.RoutePrefix}/users/list-role-users", async (IMediator mediator, Guid tenantId, string role) =>
        {
            var result = await mediator.Send(new Query { TenantId = tenantId, Role = role });
            return result.ToHttpResult();
        }).RequireAuthorization(ApiKeyDefaults.Policy)
        .WithName("ListRoleUsersInternal")
        .WithTags("Internal")
        .WithSummary("List users in a role (service-to-service)");
    }
}
