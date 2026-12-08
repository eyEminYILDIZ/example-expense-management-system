using System.Reflection;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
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
        // binding errors are thrown in every environment, so that the exception handler can shape them
        services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);

        return services;
    }

    public static IApplicationBuilder UseApplicationExceptionHandling(this IApplicationBuilder app)
    {
        app.UseExceptionHandler();
        return app;
    }
}
