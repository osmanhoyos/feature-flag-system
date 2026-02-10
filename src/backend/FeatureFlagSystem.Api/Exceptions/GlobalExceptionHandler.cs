using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using System.Text.Json;
using UnoSquare.FeatureFlagSystem.Api.Endpoints;

namespace UnoSquare.FeatureFlagSystem.Api.Exceptions;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private readonly JsonSerializerOptions _jsonSerializerOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        httpContext.Response.ContentType = "application/json";

        var (statusCode, error, shouldBeLogged) = exception switch
        {
            TaskCanceledException or OperationCanceledException => (
                statusCode: StatusCodes.Status499ClientClosedRequest,
                error: new ErrorResponse("Operation was cancelled"),
                shouldBeLogged: false
            ),
            SqlException sqlEx when IsCancellationException(sqlEx) => (
                statusCode: StatusCodes.Status499ClientClosedRequest,
                error: new ErrorResponse("Operation was cancelled"),
                shouldBeLogged: false
            ),
            ArgumentNullException argNullEx => (
                statusCode: StatusCodes.Status400BadRequest,
                error: new ErrorResponse($"Invalid argument: {argNullEx.ParamName}"),
                shouldBeLogged: true
            ),
            ArgumentException argEx => (
                statusCode: StatusCodes.Status400BadRequest,
                error: new ErrorResponse(argEx.Message),
                shouldBeLogged: true
            ),
            InvalidOperationException invalidOpEx => (
                statusCode: StatusCodes.Status400BadRequest,
                error: new ErrorResponse(invalidOpEx.Message),
                shouldBeLogged: true
            ),
            _ => (
                statusCode: StatusCodes.Status500InternalServerError,
                error: new ErrorResponse("An unexpected error occurred"),
                shouldBeLogged: true
            )
        };

        httpContext.Response.StatusCode = statusCode;

        var json = JsonSerializer.Serialize(error, _jsonSerializerOptions);

        if (shouldBeLogged)
        {
            logger.LogError(exception, "Error at {Method} {Path}: {Message}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                exception.Message);
        }

        await httpContext.Response.WriteAsync(json, cancellationToken);

        return true;
    }

    private static bool IsCancellationException(SqlException sqlEx)
    {
        return sqlEx.Number == -2 ||
               sqlEx.Message.Contains("Operation cancelled by user", StringComparison.OrdinalIgnoreCase) ||
               sqlEx.Message.Contains("A severe error occurred", StringComparison.OrdinalIgnoreCase);
    }
}
