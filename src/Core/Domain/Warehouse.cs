namespace Core.Domain;

public sealed class Warehouse
{
    private const int MaxProductsCapacity = 100;
    private readonly List<Product> _products = [];

    public string Id { get; }
    public string Name { get; }
    public IReadOnlyList<Product> Products => _products.AsReadOnly();

    private Warehouse(string id, string name)
    {
        Id = id;
        Name = name;
    }

    public static Warehouse Create(string id, string name)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("ID обов'язковий", nameof(id));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Назва обов'язкова", nameof(name));
        return new Warehouse(id.Trim(), name.Trim());
    }

    // Інваріант між двома сутностями (Warehouse + Product)
    public void AddProduct(Product product)
    {
        if (product.Status != ProductStatus.Active)
            throw new InvalidOperationException($"Товар {product.Sku} має бути активним для розміщення на складі");

        if (_products.Count >= MaxProductsCapacity)
            throw new InvalidOperationException($"Склад {Name} переповнений (ліміт: {MaxProductsCapacity} позицій)");

        if (_products.Any(p => p.Sku == product.Sku))
            throw new InvalidOperationException($"Товар з артикулом {product.Sku} вже є на складі {Name}");

        _products.Add(product);
    }
}