namespace Modules.Core.Application.CoreItems.Commands;

public sealed record CreateCoreItemCommand(string Title, decimal Price, Guid OwnerUserId);
