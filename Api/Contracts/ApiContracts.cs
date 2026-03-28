namespace Api.Contracts;

public sealed record CreateCoreItemRequest(string Title, decimal Price);

public sealed record UpdateCoreItemDetailsRequest(bool InStock);
