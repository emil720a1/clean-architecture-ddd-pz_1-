namespace Shop.Domain.Catalog;

public sealed class Product
{
    private Product() { }

    public Product(Guid id, string name, decimal price, bool isAvailable = true)
    {
        if (id == Guid.Empty) throw new ArgumentException("Product id is required.", nameof(id));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Product name is required.", nameof(name));
        if (price < 0) throw new ArgumentOutOfRangeException(nameof(price));

        Id = id;
        Name = name.Trim();
        Price = price;
        IsAvailable = isAvailable;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public bool IsAvailable { get; private set; }
}
