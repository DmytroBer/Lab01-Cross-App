using Core.Dto;

namespace Core.Domain;

public sealed class Product
{
    private int _quantity;

    public string Id { get; }
    public string Sku { get; }
    public string Name { get; }
    public string Unit { get; }
    public int Quantity => _quantity;
    public ProductStatus Status { get; private set; }

    private Product(string id, string sku, string name, string unit, int quantity, ProductStatus status)
    {
        Id = id;
        Sku = sku;
        Name = name;
        Unit = unit;
        _quantity = quantity;
        Status = status;
    }

    public static Product Create(string id, string sku, string name, string unit, int quantity)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Ідентифікатор обов'язковий", nameof(id));
        if (string.IsNullOrWhiteSpace(sku)) throw new ArgumentException("SKU не може бути порожнім", nameof(sku));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Назва не може бути порожньою", nameof(name));
        if (string.IsNullOrWhiteSpace(unit)) throw new ArgumentException("Одиниця виміру обов'язкова", nameof(unit));
        if (quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "Залишок не може бути від'ємним");

        return new Product(id.Trim(), sku.Trim().ToUpperInvariant(), name.Trim(), unit.Trim(), quantity, ProductStatus.Draft);
    }

    // Додаткове 3: Перехід станів через switch expression
    public void ChangeStatus(ProductStatus newStatus)
    {
        Status = (Status, newStatus) switch
        {
            (ProductStatus.Draft, ProductStatus.Active) => ProductStatus.Active,
            (ProductStatus.Active, ProductStatus.Discontinued) => ProductStatus.Discontinued,
            _ => throw new InvalidOperationException($"Недопустимий перехід статусу з {Status} у {newStatus}")
        };
    }

    public void RegisterArrival(int amount)
    {
        if (Status != ProductStatus.Active)
            throw new InvalidOperationException($"Прихід неможливий: товар у статусі {Status}");
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "Кількість має бути більшою за нуль");

        _quantity += amount;
    }

    public void Issue(int amount)
    {
        if (Status != ProductStatus.Active)
            throw new InvalidOperationException($"Видача неможлива: товар у статусі {Status}");
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "Кількість має бути більшою за нуль");
        if (amount > _quantity)
            throw new InvalidOperationException($"Не можна видати {amount}: залишок {Sku} = {_quantity}");

        _quantity -= amount;
    }

    public ProductDto ToDto() => new(Id, Sku, Name, Unit, Quantity);

    public static Product FromDto(ProductDto dto)
    {
        var product = Create(dto.Id, dto.Sku, dto.Name, dto.Unit, dto.Quantity);
        product.ChangeStatus(ProductStatus.Active); // Імпортовані товари одразу активуємо
        return product;
    }

    // Додаткове 1: Зв'язок із тижнем 3 (перетворення DTO на доменні об'єкти зі збором порушень)
    public static (IReadOnlyList<Product> ValidProducts, IReadOnlyList<string> DomainErrors) FromImportResult(ImportResult<ProductDto> importResult)
    {
        var valid = new List<Product>();
        var errors = new List<string>(importResult.Errors);

        foreach (var dto in importResult.Items)
        {
            try
            {
                valid.Add(FromDto(dto));
            }
            catch (Exception ex)
            {
                errors.Add($"Доменна помилка для '{dto.Id}': {ex.Message}");
            }
        }

        return (valid.AsReadOnly(), errors.AsReadOnly());
    }

    public override string ToString() => $"{Id} [{Sku}] {Name} - {Quantity} {Unit} ({Status})";
}