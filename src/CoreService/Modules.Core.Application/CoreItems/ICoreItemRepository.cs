using Modules.Core.Domain.CoreItems;

namespace Modules.Core.Application.CoreItems;

public interface ICoreItemRepository
{
    Task AddAsync(CoreItem item, CancellationToken cancellationToken = default);

    Task<CoreItem?> GetByIdAsync(CoreItemId id, CancellationToken cancellationToken = default);

    Task UpdateAsync(CoreItem item, CancellationToken cancellationToken = default);

    Task<bool> ExistsActiveDuplicateAsync(
        Guid ownerUserId,
        string normalizedTitle,
        CoreItemId? excludeId,
        CancellationToken cancellationToken = default);
}
