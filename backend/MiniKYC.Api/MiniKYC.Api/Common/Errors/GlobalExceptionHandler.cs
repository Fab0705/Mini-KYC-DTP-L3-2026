using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MiniKYC.Api.Common.Errors;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title, detail) = exception switch
        {
            AppException app => (app.StatusCode, app.Title, app.Message),
            BadHttpRequestException bad => (bad.StatusCode, "Invalid request",
                "The request could not be processed. Check the file and its size."),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected error",
                "Something went wrong. Please try again.")
        };

        if (status >= StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Request failed with status {StatusCode}", status);
        else
            logger.LogWarning("Request rejected with status {StatusCode}: {Title}", status, title);

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = status, Title = title, Detail = detail }
        });
    }
}
