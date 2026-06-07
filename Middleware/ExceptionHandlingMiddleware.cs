using financeTracker.Api.Exceptions;

namespace financeTracker.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);  // pass to next middleware
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = ex is AppException appEx?appEx.StatusCode:500;
        var response = new
        {
            status = context.Response.StatusCode,
            message = ex.Message
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}