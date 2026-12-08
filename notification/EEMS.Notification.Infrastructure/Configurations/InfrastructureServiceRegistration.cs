using EEMS.Notification.Infrastructure.Auth;
using EEMS.Notification.Infrastructure.Email;
using EEMS.Notification.Infrastructure.Expense;
using EEMS.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;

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
        services.AddScoped<IEmailService, FakeMailService>();

        services.AddSingleton(
            configuration.GetSection("MessageBusParameters").Get<MessageBusParameters>() ?? new MessageBusParameters());


        services.AddHttpClient<IExpenseApiClient, ExpenseApiClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["ExpenseApi:BaseUrl"]!);
            client.DefaultRequestHeaders.Add(ApiKeyDefaults.HeaderName, configuration["ExpenseApi:ApiKey"]);
            // timeouts are owned by the resilience pipeline, this one would cut the retries short
            client.Timeout = Timeout.InfiniteTimeSpan;
        })
        // retries transient failures only (network errors, timeouts, 408, 429, 5xx), not 401 or 404
        .AddStandardResilienceHandler(options =>
        {
            options.Retry.MaxRetryAttempts = 3;
            options.Retry.Delay = TimeSpan.FromSeconds(1);
            options.Retry.BackoffType = DelayBackoffType.Exponential;
            options.Retry.UseJitter = true;

            options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(5);
            options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(30);

            // the consumer handles one message at a time, so the default threshold (100 calls) would never be reached
            options.CircuitBreaker.MinimumThroughput = 5;
            options.CircuitBreaker.FailureRatio = 0.5;
            options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
            options.CircuitBreaker.BreakDuration = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
