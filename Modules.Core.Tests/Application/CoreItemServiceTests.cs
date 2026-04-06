using Modules.Core.Application.CoreItems;
using Modules.Core.Application.CoreItems.Commands;
using Modules.Core.Application.Users;
using Moq;

namespace Modules.Core.Tests.Application;

public sealed class CoreItemServiceTests
{
    [Fact]
    public async Task CreateAsync_throws_when_duplicate_active_item_exists()
    {
        var ownerId = Guid.NewGuid();
        var repo = new Mock<ICoreItemRepository>();
        repo.Setup(r => r.ExistsActiveDuplicateAsync(ownerId, "SOUP", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var users = new Mock<IUsersServiceClient>();
        users.Setup(u => u.EnsureUserExistsAsync(ownerId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = new CoreItemService(repo.Object, users.Object);
        var cmd = new CreateCoreItemCommand("Soup", 4.5m, ownerId);

        await Assert.ThrowsAsync<DuplicateActiveCoreItemException>(() => service.CreateAsync(cmd));
    }
}
