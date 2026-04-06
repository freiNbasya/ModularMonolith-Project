using Modules.Core.Domain;
using Modules.Core.Domain.CoreItems;

namespace Modules.Core.Tests.Domain;

public sealed class CoreItemTests
{
    [Fact]
    public void Constructor_rejects_empty_title()
    {
        var ex = Assert.Throws<DomainException>(() =>
            new CoreItem(CoreItemId.New(), "  ", 5m, Guid.NewGuid()));

        Assert.Contains("Title", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Constructor_rejects_negative_price()
    {
        var ex = Assert.Throws<DomainException>(() =>
            new CoreItem(CoreItemId.New(), "Soup", -0.01m, Guid.NewGuid()));

        Assert.Contains("Price", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Cannot_mark_in_stock_with_non_positive_price()
    {
        var item = new CoreItem(CoreItemId.New(), "Salad", 0m, Guid.NewGuid(), inStock: false);

        var ex = Assert.Throws<DomainException>(() => item.ChangeStatus(true));

        Assert.Contains("positive price", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}
