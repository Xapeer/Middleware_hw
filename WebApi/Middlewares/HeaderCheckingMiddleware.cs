namespace WebApi.Middlewares;

public class HeaderCheckingMiddleware
{
    private RequestDelegate _next;
    private string ApiKey = "X-API-KEY";
    
    public HeaderCheckingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(ApiKey, out var headerApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("No Api Key!");
            return;
        }
    }
}