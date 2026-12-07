using EEMS.Expense.Infrastructure.MessageBus;
using EEMS.Expense.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EEMS.Expense.Infrastructure.Configurations;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<IExpenseDbContext, ExpenseDbContext>(opt =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            opt.UseNpgsql(connectionString);
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services.AddSingleton<JwtParameters>(sp =>
            configuration.GetSection("JwtParameters").Get<JwtParameters>());
        services.AddScoped<IAuthService, AuthService>();

        services.AddSingleton(
            configuration.GetSection("MessageBusParameters").Get<MessageBusParameters>() ?? new MessageBusParameters());
        services.AddSingleton<IMessageBus, RabbitMqMessageBus>();

        return services;
    }
}
