using CardGame.Domain.Exceptions;
using System.Text.Json;

namespace CardGame.Api.Middleware;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            // Map known exception types to stable error envelopes.
            var (status, code, message) = ex switch
            {
                DomainException de => (StatusCodes.Status400BadRequest, "DOMAIN_ERROR", de.Message),
                ArgumentException ae => (StatusCodes.Status400BadRequest, "VALIDATION_ERROR", ae.Message),
                KeyNotFoundException knf => (StatusCodes.Status404NotFound, "NOT_FOUND", knf.Message),
                _ => (StatusCodes.Status500InternalServerError, "UNHANDLED_ERROR", "An unexpected error occurred.")
            };

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";

            var payload = new
            {
                error = new
                {
                    code,
                    message,
                    traceId = context.TraceIdentifier
                }
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}
