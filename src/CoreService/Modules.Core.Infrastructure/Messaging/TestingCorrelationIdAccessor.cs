using Modules.Core.Application.Integration;

namespace Modules.Core.Infrastructure.Messaging;

public sealed class TestingCorrelationIdAccessor : ICorrelationIdAccessor
{
    public string GetOrCreateCorrelationId() => "test-correlation-id";
}
