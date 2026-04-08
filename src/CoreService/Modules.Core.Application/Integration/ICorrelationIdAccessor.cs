namespace Modules.Core.Application.Integration;

public interface ICorrelationIdAccessor
{
    string GetOrCreateCorrelationId();
}
