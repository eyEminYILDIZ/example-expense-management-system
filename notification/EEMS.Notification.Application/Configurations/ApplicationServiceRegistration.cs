using Microsoft.Extensions.DependencyInjection;

namespace EEMS.Notification.Application.Configurations;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services) =>
        services.AddApiPlumbing(typeof(ApplicationServiceRegistration).Assembly);
}
