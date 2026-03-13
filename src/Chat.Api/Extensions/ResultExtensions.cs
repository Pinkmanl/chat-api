using Chat.Api.Application.Services.Localization;
using Chat.Api.Domain.Abstractions;

namespace Chat.Api.Extensions;

public static class ResultExtensions
{
    public static IResult ToProblemDetails(
        this Result result,
        ILocalizationService localizations)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException();
        }
        
        var localizedError = localizations[result.Error.Code];

        return Results.Problem(
            statusCode: GetStatusCode(result.Error.Type),
            title: GetTitle(result.Error.Type),
            extensions: new Dictionary<string, object?>
            {
                { "errors", new
                    {
                        result.Error.Code,
                        Description = localizedError,
                        result.Error.Type
                    }
                }
            },
            type: GetType(result.Error.Type));

        static int GetStatusCode(ErrorType type) =>
            type switch
            {
                ErrorType.Failure => StatusCodes.Status500InternalServerError,
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };
        
        static string GetTitle(ErrorType type) =>
            type switch
            {
                ErrorType.Failure => "Internal Server Error",
                ErrorType.Validation => "Bad Request",
                ErrorType.NotFound => "Not Found",
                ErrorType.Conflict => "Conflict",
                _ => "Internal Server Error"
            };
        
        static string GetType(ErrorType type) =>
            type switch
            {
                ErrorType.Failure => "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                ErrorType.Validation => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                ErrorType.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                ErrorType.Conflict => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                _ => "Internal Server Error"
            };
    }

    public static IResult ToSuccessResultDetails<T>(
        this Result<T> result)
    {
        return Results.Ok(new
        {
            is_success = true,
            result_code = 1,
            message = "",
            data = result.Data
        });
    }

    public static IResult ToFullProblemDetails(
        this Result result,
        ILocalizationService localizations)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException();
        }

        var localizedError = localizations[result.Error.Code];

        return Results.Problem(
            statusCode: GetStatusCode(result.Error.Type),
            title: GetTitle(result.Error.Type),
            extensions: new Dictionary<string, object?>
            {
                { "is_success", false },
                { "result_code", GetStatusCode(result.Error.Type) },
                { "message", localizedError },
                { "data", null }
            },
            type: GetType(result.Error.Type));
    }

    private static int GetStatusCode(ErrorType type) =>
        type switch
        {
            ErrorType.Failure => StatusCodes.Status500InternalServerError,
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

    static string GetTitle(ErrorType type) =>
            type switch
            {
                ErrorType.Failure => "Internal Server Error",
                ErrorType.Validation => "Bad Request",
                ErrorType.NotFound => "Not Found",
                ErrorType.Conflict => "Conflict",
                _ => "Internal Server Error"
            };

    static string GetType(ErrorType type) =>
        type switch
        {
            ErrorType.Failure => "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            ErrorType.Validation => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            ErrorType.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
            ErrorType.Conflict => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
            _ => "Internal Server Error"
        };
}