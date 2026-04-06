using Microsoft.Extensions.Primitives;

namespace Gateway;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string HeaderName = "X-Correlation-Id";

    public Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(HeaderName, out StringValues existing) ||
            StringValues.IsNullOrEmpty(existing) ||
            string.IsNullOrWhiteSpace(existing.ToString()))
        {
            context.Request.Headers[HeaderName] = Guid.NewGuid().ToString("D");
        }

        var correlationId = context.Request.Headers[HeaderName].ToString();
        context.Response.Headers[HeaderName] = correlationId;

        return next(context);
    }
}
