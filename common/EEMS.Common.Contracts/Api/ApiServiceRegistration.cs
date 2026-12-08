using System.Reflection;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace EEMS.Common.Contracts.Api;

public static class ApiServiceRegistration
{
    // registers MediatR, validators and error handling for the given application assembly
    public static IServiceCollection AddApiPlumbing(this IServiceCollection services, Assembly assembly)
    {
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
