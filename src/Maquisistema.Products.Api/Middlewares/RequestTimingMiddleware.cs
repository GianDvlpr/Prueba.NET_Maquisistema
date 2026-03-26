using System.Diagnostics;

namespace Maquisistema.Products.Api.Middlewares;

public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestTimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

        var logLine = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} | {context.Request.Method} {context.Request.Path} | {context.Response.StatusCode} | {stopwatch.ElapsedMilliseconds} ms{Environment.NewLine}";
        var logPath = Path.Combine(AppContext.BaseDirectory, "request-log.txt");

        await File.AppendAllTextAsync(logPath, logLine);
    }
}