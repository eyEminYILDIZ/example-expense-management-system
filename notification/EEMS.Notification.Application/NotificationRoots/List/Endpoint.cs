namespace EEMS.Notification.Application.NotificationRoots.List;

public class Endpoint : IEndpoint
{
    public RouteHandlerBuilder MapEndpoint(WebApplication app)
    {
        return app.MapPost("/notifications/list", async (Query? query, IMediator mediator) =>
        {
            var result = await mediator.Send(query ?? new Query());
            return result.ToHttpResult();
        }).AllowAnonymous()
        .WithName("ListNotifications")
        .WithTags("Notifications")
        .WithSummary("List notifications");
    }
}
