using Microsoft.AspNetCore.Http;
using Modules.Core.Application.Integration;

namespace CoreService;

public sealed class HttpCorrelationIdAccessor(IHttpContextAccessor httpContextAccessor) : ICorrelationIdAccessor
{
    public string GetOrCreateCorrelationId()
    {
        var value = httpContextAccessor.HttpContext?.Request.Headers["X-Correlation-Id"].FirstOrDefault();
        return string.IsNullOrWhiteSpace(value) ? Guid.NewGuid().ToString("D") : value!;
    }
}
