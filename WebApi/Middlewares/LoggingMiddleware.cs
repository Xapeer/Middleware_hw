namespace WebApi.Middlewares;

public class LoggingMiddleware
{
    private RequestDelegate _next;
    private ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path;
        var start = DateTime.UtcNow;

        await _next(context);

        var time = DateTime.UtcNow - start;

        _logger.LogInformation("Handled {Method} {Path} in {Elapsed} ms",
            method, path, time.TotalMilliseconds);
    }
}