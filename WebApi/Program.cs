using WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<TryCatchMiddleware>();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
}



app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<RolesMiddleware>();
app.UseMiddleware<HeaderCheckingMiddleware>();
app.UseMiddleware<TimeMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
