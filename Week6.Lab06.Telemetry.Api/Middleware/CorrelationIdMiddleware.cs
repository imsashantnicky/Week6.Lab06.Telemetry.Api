using Serilog.Context;
namespace Week6.Lab06.Telemetry.Api.Middleware;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string HeaderName = "X-Correlation-ID";
    public async Task InvokeAsync(HttpContext context)
    {
        var supplied = context.Request.Headers[HeaderName].FirstOrDefault();
        var id = !string.IsNullOrWhiteSpace(supplied)
        && supplied.Length <= 64
        && supplied.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_')
        ? supplied
        : Guid.NewGuid().ToString("N");
        context.Response.Headers[HeaderName] = id;
        using (LogContext.PushProperty("CorrelationId", id))
        using (LogContext.PushProperty("RequestPath", context.Request.Path.Value ?? "/"))
        using (LogContext.PushProperty("RequestMethod", context.Request.Method))
        {
            await next(context);
        }
    }
}