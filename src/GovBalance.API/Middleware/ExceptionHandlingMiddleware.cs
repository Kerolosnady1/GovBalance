using System.Net;
using System.Text.Json;
using GovBalance.Domain.Exceptions;

namespace GovBalance.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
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
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var error = "An internal server error occurred.";

        switch (exception)
        {
            case DomainValidationException dvEx:
                code = HttpStatusCode.BadRequest;
                error = dvEx.Message;
                break;
            case NotFoundException nfEx:
                code = HttpStatusCode.NotFound;
                error = nfEx.Message;
                break;
            case ConflictException cEx:
                code = HttpStatusCode.Conflict;
                error = cEx.Message;
                break;
            case ForbiddenScopeException fsEx:
                code = HttpStatusCode.Forbidden;
                error = fsEx.Message;
                break;
            case UnauthorizedAccessException:
                code = HttpStatusCode.Unauthorized;
                error = "Unauthorized access.";
                break;
        }

        var result = JsonSerializer.Serialize(new
        {
            status = (int)code,
            error,
            timestamp = DateTime.UtcNow
        });

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        return context.Response.WriteAsync(result);
    }
}
