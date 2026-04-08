using Modules.Core.Application.CoreItems.Commands;
using Modules.Core.Application.Integration;
using Modules.Core.Application.Users;
using Modules.Core.Domain;
using Modules.Core.Domain.CoreItems;
using Practice4.Shared.Contracts;

namespace Modules.Core.Application.CoreItems;

public sealed class CoreItemService
{
    private readonly ICoreItemRepository _repository;
    private readonly IUsersServiceClient _usersServiceClient;
    private readonly ICoreItemCreatedEventPublisher _eventPublisher;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public CoreItemService(
        ICoreItemRepository repository,
        IUsersServiceClient usersServiceClient,
        ICoreItemCreatedEventPublisher eventPublisher,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _repository = repository;
        _usersServiceClient = usersServiceClient;
        _eventPublisher = eventPublisher;
        _correlationIdAccessor = correlationIdAccessor;
    }

    public async Task<CoreItemDto> CreateAsync(CreateCoreItemCommand command, CancellationToken cancellationToken = default)
    {
        await _usersServiceClient.EnsureUserExistsAsync(command.OwnerUserId, cancellationToken);

        var normalized = CoreItemTitleNormalizer.Normalize(command.Title);
        if (await _repository.ExistsActiveDuplicateAsync(command.OwnerUserId, normalized, excludeId: null, cancellationToken))
            throw new DuplicateActiveCoreItemException(
                "A menu item with this title already exists for this owner.");

        var item = new CoreItem(CoreItemId.New(), command.Title, command.Price, command.OwnerUserId);
        await _repository.AddAsync(item, cancellationToken);

        await _eventPublisher.PublishAsync(
            new CoreItemCreatedEvent
            {
                EventId = Guid.NewGuid(),
                OccurredAt = DateTime.UtcNow,
                CorrelationId = _correlationIdAccessor.GetOrCreateCorrelationId(),
                CoreItemId = item.Id.Value,
                OwnerUserId = item.OwnerUserId,
                Summary = $"Core item '{item.Title}' created."
            },
            cancellationToken);

        return Map(item);
    }

    public async Task<CoreItemDto?> GetByIdAsync(CoreItemId id, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        return item is null ? null : Map(item);
    }

    public async Task<CoreItemDto> UpdateInStockAsync(
        UpdateCoreItemInStockCommand command,
        CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new CoreItemNotFoundException();

        try
        {
            item.ChangeStatus(command.InStock);
        }
        catch (DomainException ex)
        {
            throw new InvalidOperationException(ex.Message, ex);
        }

        await _repository.UpdateAsync(item, cancellationToken);
        return Map(item);
    }

    private static CoreItemDto Map(CoreItem item) =>
        new(item.Id.Value, item.Title, item.Price, item.OwnerUserId, item.InStock);
}
