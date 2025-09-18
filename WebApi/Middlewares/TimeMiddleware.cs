namespace WebApi.Middlewares;

public class TimeMiddleware
{
    private readonly RequestDelegate _next;

    public TimeMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var now = DateTime.Now;

        if (now.Hour >= 0 && now.Hour < 6)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAsync("Сервис недоступен ночью");
            return;
        }

        await _next(context);
    }
}
