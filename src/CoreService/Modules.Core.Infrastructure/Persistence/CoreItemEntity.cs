namespace Modules.Core.Infrastructure.Persistence;

public sealed class CoreItemEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string NormalizedTitle { get; set; } = "";
    public decimal Price { get; set; }
    public Guid OwnerUserId { get; set; }
    public bool InStock { get; set; }
}
