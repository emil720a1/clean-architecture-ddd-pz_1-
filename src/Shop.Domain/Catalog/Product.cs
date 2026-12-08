namespace Shop.Domain.Catalog;

public sealed class Product
{
    private Product() { }

    public Product(Guid id, string name, decimal price, bool isAvailable = true, int stockQuantity = 0)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Product id is required.", nameof(id));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));
        if (stockQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(stockQuantity));

        Id = id;
        Name = name.Trim();
        Price = price;
        IsAvailable = isAvailable;
        StockQuantity = stockQuantity;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public bool IsAvailable { get; private set; }

    public int StockQuantity { get; private set; }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        StockQuantity = checked(StockQuantity + quantity);
    }

    public void Reserve(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        if (!IsAvailable)
            throw new InvalidOperationException("Product is unavailable.");

        if (quantity > StockQuantity)
            throw new InvalidOperationException("Not enough stock.");

        StockQuantity = checked(StockQuantity - quantity);
    }
}
