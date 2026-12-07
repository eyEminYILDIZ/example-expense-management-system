using EEMS.Expense.Application.Configurations.Behaviors;
using EEMS.Expense.Application.Configurations.Exceptions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EEMS.Expense.Application.Configurations;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(ApplicationServiceRegistration).Assembly;

        services.AddMediatR(o =>
        {
            o.RegisterServicesFromAssembly(assembly);
            o.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);
        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }

    public static IApplicationBuilder UseApplicationExceptionHandling(this IApplicationBuilder app)
    {
        app.UseExceptionHandler();
        return app;
    }
}
