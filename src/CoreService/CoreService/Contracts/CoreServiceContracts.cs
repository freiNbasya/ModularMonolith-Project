namespace CoreService.Contracts;

public sealed record CreateCoreItemRequest(string Title, decimal Price, Guid OwnerUserId);

public sealed record UpdateCoreItemDetailsRequest(bool InStock);
