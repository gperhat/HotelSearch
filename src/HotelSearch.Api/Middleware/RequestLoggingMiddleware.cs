using Serilog;

namespace HotelSearch.Api.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        var request = context.Request;

        Log.Information("Incoming request: {Method} {Path} from {IP}",
            request.Method,
            request.Path,
            context.Connection.RemoteIpAddress?.ToString());

        var start = DateTime.UtcNow;

        await _next(context);

        var duration = DateTime.UtcNow - start;

        Log.Information("Completed {Method} {Path} with {StatusCode} in {Duration} ms",
            request.Method,
            request.Path,
            context.Response.StatusCode,
            duration.TotalMilliseconds);
    }
}