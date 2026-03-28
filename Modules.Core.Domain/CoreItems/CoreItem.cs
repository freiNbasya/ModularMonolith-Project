namespace Modules.Core.Domain.CoreItems;

public sealed class CoreItem
{
    public CoreItemId Id { get; }
    public string Title { get; }
    public decimal Price { get; }
    public bool InStock { get; private set; }

    public CoreItem(
        CoreItemId id,
        string title,
        decimal price,
        bool inStock = false)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title cannot be empty.");

        if (price < 0)
            throw new DomainException("Price cannot be negative.");

        if (inStock && price <= 0)
            throw new DomainException("An item must have a positive price to be marked in stock.");

        Id = id;
        Title = title.Trim();
        Price = price;
        InStock = inStock;
    }

    public void ChangeStatus(bool newStatus)
    {
        if (newStatus && Price <= 0)
            throw new DomainException("An item must have a positive price to be marked in stock.");

        InStock = newStatus;
    }
}
