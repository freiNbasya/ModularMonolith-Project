using Modules.Core.Application.CoreItems.Commands;
using Modules.Core.Application.Users;
using Modules.Core.Domain;
using Modules.Core.Domain.CoreItems;

namespace Modules.Core.Application.CoreItems;

public sealed class CoreItemService
{
    private readonly ICoreItemRepository _repository;
    private readonly IUsersServiceClient _usersServiceClient;

    public CoreItemService(ICoreItemRepository repository, IUsersServiceClient usersServiceClient)
    {
        _repository = repository;
        _usersServiceClient = usersServiceClient;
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
