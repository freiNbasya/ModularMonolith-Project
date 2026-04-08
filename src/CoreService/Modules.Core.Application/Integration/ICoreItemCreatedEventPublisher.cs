using Practice4.Shared.Contracts;

namespace Modules.Core.Application.Integration;

public interface ICoreItemCreatedEventPublisher
{
    Task PublishAsync(CoreItemCreatedEvent evt, CancellationToken cancellationToken = default);
}
