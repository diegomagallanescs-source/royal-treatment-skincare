using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Errors;

namespace RoyalTreatment.Api.Middleware;

/// <summary>
/// Turns every failure into the same { code, message, fields } shape.
/// Expected failures (BookingException) keep their status and message;
/// anything else becomes a 500 with no internal details leaked.
/// </summary>
public sealed class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (BookingException ex)
        {
            await WriteAsync(context, ex.StatusCode, new ErrorResponse(ex.Code, ex.Message, ex.Fields));
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Client went away; nothing to send
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled error on {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteAsync(context, StatusCodes.Status500InternalServerError, new ErrorResponse(
                ErrorCodes.ServerError,
                "Something went wrong on our end. Please try again, or call us to book."));
        }
    }

    private static async Task WriteAsync(HttpContext context, int status, ErrorResponse body)
    {
        if (context.Response.HasStarted) return;
        context.Response.Clear();
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(body);
    }
}
