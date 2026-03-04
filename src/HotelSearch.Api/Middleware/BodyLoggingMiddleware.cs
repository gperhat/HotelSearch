using HotelSearch.Api.Utils;
using Serilog;
using System.Text;
using System.Text.Json;

namespace HotelSearch.Api.Middleware;

public class BodyLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private const int MaxBodySize = 10_000; // 10 KB safety limit

    public BodyLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        // Log request body
        if (context.Request.ContentType?.Contains("application/json") == true)
        {
            context.Request.EnableBuffering();

            using var reader = new StreamReader(
                context.Request.Body,
                encoding: Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (body.Length <= MaxBodySize)
            {
                var masked = SensitiveDataMasker.MaskJson(body);
                Log.Information("Request Body: {Body}", masked);
            }
            else
            {
                Log.Warning("Request body too large to log ({Length} bytes)", body.Length);
            }
        }

        // Capture response body
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        // Log response body
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
        context.Response.Body.Seek(0, SeekOrigin.Begin);

        if (context.Response.ContentType?.Contains("application/json") == true &&
            responseText.Length <= MaxBodySize)
        {
            var masked = SensitiveDataMasker.MaskJson(responseText);
            Log.Information("Response Body: {Body}", masked);
        }

        // Copy back to original stream
        await responseBody.CopyToAsync(originalBodyStream);
    }
}