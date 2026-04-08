using MassTransit;
using Modules.Core.Application.Integration;
using Practice4.Shared.Contracts;

namespace Modules.Core.Infrastructure.Messaging;

public sealed class MassTransitCoreItemCreatedEventPublisher(IPublishEndpoint publishEndpoint)
    : ICoreItemCreatedEventPublisher
{
    public Task PublishAsync(CoreItemCreatedEvent evt, CancellationToken cancellationToken = default) =>
        publishEndpoint.Publish(evt, cancellationToken);
}
