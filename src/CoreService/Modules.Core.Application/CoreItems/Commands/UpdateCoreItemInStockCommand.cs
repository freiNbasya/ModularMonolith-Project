using Modules.Core.Domain.CoreItems;

namespace Modules.Core.Application.CoreItems.Commands;

public sealed record UpdateCoreItemInStockCommand(CoreItemId Id, bool InStock);
