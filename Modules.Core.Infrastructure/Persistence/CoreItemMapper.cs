using Modules.Core.Application.CoreItems;
using Modules.Core.Domain.CoreItems;

namespace Modules.Core.Infrastructure.Persistence;

internal static class CoreItemMapper
{
    public static CoreItem ToDomain(CoreItemEntity entity) =>
        new(CoreItemId.From(entity.Id), entity.Title, entity.Price, entity.InStock);

    public static void ApplyToEntity(CoreItem domain, CoreItemEntity entity)
    {
        entity.Id = domain.Id.Value;
        entity.Title = domain.Title;
        entity.NormalizedTitle = CoreItemTitleNormalizer.Normalize(domain.Title);
        entity.Price = domain.Price;
        entity.InStock = domain.InStock;
    }
}
