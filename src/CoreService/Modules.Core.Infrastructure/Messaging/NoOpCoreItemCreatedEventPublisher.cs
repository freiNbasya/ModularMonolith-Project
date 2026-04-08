using Modules.Core.Application.Integration;
using Practice4.Shared.Contracts;

namespace Modules.Core.Infrastructure.Messaging;

public sealed class NoOpCoreItemCreatedEventPublisher : ICoreItemCreatedEventPublisher
{
    public Task PublishAsync(CoreItemCreatedEvent evt, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
