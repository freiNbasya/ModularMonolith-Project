namespace Modules.Core.Domain.CoreItems;

public readonly record struct CoreItemId(Guid Value)
{
    public static CoreItemId New() => new(Guid.NewGuid());

    public static CoreItemId From(Guid value) => new(value);
}
