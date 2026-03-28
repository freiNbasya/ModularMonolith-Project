using Modules.Core.Application.CoreItems.Commands;
using Modules.Core.Domain;
using Modules.Core.Domain.CoreItems;

namespace Modules.Core.Application.CoreItems;

public sealed class CoreItemService
{
    private readonly ICoreItemRepository _repository;

    public CoreItemService(ICoreItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<CoreItemDto> CreateAsync(CreateCoreItemCommand command, CancellationToken cancellationToken = default)
    {
        var normalized = CoreItemTitleNormalizer.Normalize(command.Title);
        if (await _repository.ExistsActiveDuplicateAsync(normalized, excludeId: null, cancellationToken))
            throw new DuplicateActiveCoreItemException(
                "A menu item with this title already exists in the catalog.");

        var item = new CoreItem(CoreItemId.New(), command.Title, command.Price);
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
        new(item.Id.Value, item.Title, item.Price, item.InStock);
}
