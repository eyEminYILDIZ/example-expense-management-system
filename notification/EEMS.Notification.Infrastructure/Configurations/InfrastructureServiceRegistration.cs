using EEMS.Notification.Infrastructure.Auth;
using EEMS.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EEMS.Notification.Infrastructure.Configurations;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<NotificationDbContext>(opt =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            opt.UseNpgsql(connectionString);
        });
        services.AddScoped<INotificationDbContext>(sp => sp.GetRequiredService<NotificationDbContext>());

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddHttpContextAccessor();
        services.AddScoped<IAuthService, AuthService>();

        services.AddSingleton(
            configuration.GetSection("MessageBusParameters").Get<MessageBusParameters>() ?? new MessageBusParameters());

        return services;
    }
}
