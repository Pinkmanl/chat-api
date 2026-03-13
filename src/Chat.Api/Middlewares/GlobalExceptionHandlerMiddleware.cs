using Chat.Api.Application.Helpers;
using Chat.Api.Application.Services.Localization;
using Chat.Api.Domain.Abstractions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Chat.Api.Middlewares;

public class GlobalExceptionHandlerMiddleware : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var localizations = httpContext.RequestServices.GetRequiredService<ILocalizationService>();
        var internalServerError = Error.InternalServerError;
        var localizedError = localizations[internalServerError.Code];

        var problemDetails = new ProblemDetails
        { 
            Title = EnvironmentHelper.IsStaging || EnvironmentHelper.IsDevelopment ? exception.Message : "Internal Server Error",
            Status = (int)HttpStatusCode.InternalServerError,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            Extensions =
            {
                ["errors"] = new
                {
                    internalServerError.Code,
                    Description = localizedError,
                    internalServerError.Type
                }
            }
        };

        httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
