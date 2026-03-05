
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
Configure(app, app.Environment);
app.Run();

void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
    app.UseLogUrl();
}

class LogURLMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LogURLMiddleware> _logger; 
    public LogURLMiddleware(RequestDelegate next, ILoggerFactory loggerFactory)
    {
        _next = next;
        _logger = loggerFactory?.CreateLogger<LogURLMiddleware>() ??  
                  throw new ArgumentNullException(nameof(loggerFactory));  
    }

    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation($"Request URL: {Microsoft.AspNetCore.Http.Extensions.UriHelper
                                   .GetDisplayUrl(context.Request)}");
        await _next(context);
    }
}

public static class LogMiddlewareExtensions
{
    public static IApplicationBuilder UseLogUrl(this IApplicationBuilder app)
    {
       return app.UseMiddleware<LogURLMiddleware>();
    }
}