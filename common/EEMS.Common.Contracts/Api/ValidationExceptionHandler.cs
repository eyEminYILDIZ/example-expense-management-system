using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace EEMS.Common.Contracts.Api;

public class ValidationExceptionHandler(ILogger<ValidationExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var response = exception switch
        {
            CustomValidationException e => ApiResponse.BadRequest(e.Errors),
            // the request could not be bound: malformed JSON, wrong value type, missing parameter etc.
            BadHttpRequestException e => new ApiResponse(e.StatusCode, null, [DescribeBadRequest(e)]),
            _ => null
        };

        // unhandled exceptions are logged by the exception handler middleware itself
        if (response == null)
            return false;

        // the exception carries the details that are not returned to the client
        logger.LogWarning(exception, "{Method} {Path} failed with {StatusCode}: {Errors}",
            context.Request.Method, context.Request.Path, response.StatusCode, string.Join(" | ", response.Error!));

        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }

    // names the failing field only, so that internal type names are not exposed
    private static string DescribeBadRequest(BadHttpRequestException exception) =>
        exception.InnerException is JsonException { Path: { } path } && path != "$"
            ? $"Invalid value in request body at '{path}'."
            : "Invalid request.";
}
