namespace Modules.Core.Application.CoreItems;

public sealed record CoreItemDto(
    Guid Id,
    string Title,
    decimal Price,
    Guid OwnerUserId,
    bool InStock);
