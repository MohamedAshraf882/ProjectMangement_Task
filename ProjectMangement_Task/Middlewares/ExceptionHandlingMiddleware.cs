using System.Net;
using ProjectManagement.Application.Common;
using ProjectManagement.Application.Exceptions;

namespace ProjectManagement.Api.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException validationException => (HttpStatusCode.BadRequest, "Validation failed.", validationException.Errors),
            NotFoundException => (HttpStatusCode.NotFound, exception.Message, Array.Empty<string>()),
            ConflictException => (HttpStatusCode.Conflict, exception.Message, Array.Empty<string>()),
            UnauthorizedAccessAppException => (HttpStatusCode.Unauthorized, exception.Message, Array.Empty<string>()),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", Array.Empty<string>())
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception occurred.");
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse<object>.Fail(message, errors);
        await context.Response.WriteAsJsonAsync(response);
    }
}
