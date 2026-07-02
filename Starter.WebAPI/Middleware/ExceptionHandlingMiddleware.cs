using System.Net;
using System.Text.Json;
using FluentValidation;

namespace Starter.WebAPI.Middleware;

// Single place to handle all unhandled exceptions — no try-catch needed in controllers.
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Default: 500 Internal Server Error
        var statusCode = HttpStatusCode.InternalServerError;
        object responseMessage = "An internal server error occurred. Please try again.";

        switch (exception)
        {
            // FluentValidation errors — return list of messages
            case ValidationException validationEx:
                statusCode      = HttpStatusCode.BadRequest;
                responseMessage = validationEx.Errors.Select(e => e.ErrorMessage);
                break;

            // Bad input / business-rule violations
            case ArgumentException:
                statusCode      = HttpStatusCode.BadRequest;
                responseMessage = exception.Message;
                break;

            // Resource not found
            case KeyNotFoundException:
                statusCode      = HttpStatusCode.NotFound;
                responseMessage = exception.Message;
                break;

            // Invalid state / business-logic violations
            case InvalidOperationException:
                statusCode      = HttpStatusCode.BadRequest;
                responseMessage = exception.Message;
                break;

            // Unauthorized access
            case UnauthorizedAccessException:
                statusCode      = HttpStatusCode.Unauthorized;
                responseMessage = "You are not authorized to access this resource, or your token has expired.";
                break;
        }

        context.Response.StatusCode  = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = new { error = responseMessage, statusCode = (int)statusCode };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
