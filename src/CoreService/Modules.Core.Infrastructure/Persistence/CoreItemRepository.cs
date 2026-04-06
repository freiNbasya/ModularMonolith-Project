using Microsoft.EntityFrameworkCore;
using Modules.Core.Application.CoreItems;
using Modules.Core.Domain.CoreItems;

namespace Modules.Core.Infrastructure.Persistence;

public sealed class CoreItemRepository : ICoreItemRepository
{
    private readonly CoreDbContext _dbContext;

    public CoreItemRepository(CoreDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(CoreItem item, CancellationToken cancellationToken = default)
    {
        var entity = new CoreItemEntity();
        CoreItemMapper.ApplyToEntity(item, entity);
        _dbContext.CoreItems.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<CoreItem?> GetByIdAsync(CoreItemId id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.CoreItems.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id.Value, cancellationToken);
        return entity is null ? null : CoreItemMapper.ToDomain(entity);
    }

    public async Task UpdateAsync(CoreItem item, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.CoreItems.FirstOrDefaultAsync(e => e.Id == item.Id.Value, cancellationToken)
            ?? throw new InvalidOperationException("Core item was not found for update.");

        CoreItemMapper.ApplyToEntity(item, entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsActiveDuplicateAsync(
        Guid ownerUserId,
        string normalizedTitle,
        CoreItemId? excludeId,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.CoreItems.AsNoTracking()
            .Where(e => e.OwnerUserId == ownerUserId && e.NormalizedTitle == normalizedTitle);

        if (excludeId is not null)
            query = query.Where(e => e.Id != excludeId.Value.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
