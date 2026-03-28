using Modules.Core.Application.CoreItems;
using Modules.Core.Application.CoreItems.Commands;
using Moq;

namespace Modules.Core.Tests.Application;

public sealed class CoreItemServiceTests
{
    [Fact]
    public async Task CreateAsync_throws_when_duplicate_active_item_exists()
    {
        var repo = new Mock<ICoreItemRepository>();
        repo.Setup(r => r.ExistsActiveDuplicateAsync("SOUP", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new CoreItemService(repo.Object);
        var cmd = new CreateCoreItemCommand("Soup", 4.5m);

        await Assert.ThrowsAsync<DuplicateActiveCoreItemException>(() => service.CreateAsync(cmd));
    }
}
