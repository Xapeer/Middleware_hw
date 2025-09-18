namespace WebApi.Middlewares;

public class TryCatchMiddleware
{
    private RequestDelegate _next;
    private ILogger<TryCatchMiddleware> _logger;

    public TryCatchMiddleware(RequestDelegate next, ILogger<TryCatchMiddleware> logger)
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
            _logger.LogError(ex, "Exception!");

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "text/plain";

            await context.Response.WriteAsync("Internal Server Error: " + ex.Message);
        }
    }
}
