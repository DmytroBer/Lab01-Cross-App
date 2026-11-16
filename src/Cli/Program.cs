using Core.Domain;
using Core.Dto;

Console.WriteLine("=== Сценарій 1: Життєвий цикл та статуси ===");
Product product = Product.Create("P-001", "sku-001", "Цемент М400", "шт", 100);
Console.WriteLine($"Створено: {product}");

TryDo("прихід у статусі Draft", () => product.RegisterArrival(50));

product.ChangeStatus(ProductStatus.Active);
product.RegisterArrival(50);
product.Issue(30);
Console.WriteLine($"Після активації та руху: {product}");

TryDo("повернення з Active у Draft", () => product.ChangeStatus(ProductStatus.Draft));

Console.WriteLine("\n=== Сценарій 2: Інваріант двох сутностей ===");
Warehouse warehouse = Warehouse.Create("W-01", "Головний склад");
warehouse.AddProduct(product);
Console.WriteLine($"Додано на склад: {warehouse.Products.Count} поз.");

TryDo("дублювання SKU на складі", () => warehouse.AddProduct(product));

Console.WriteLine("\n=== Сценарій 3: Валідація DTO з тижня 3 ===");
var fakeImport = new ImportResult<ProductDto>(
    [
        new ProductDto("P-10", "SKU-10", "Фарба", "л", 20),
        new ProductDto("P-11", "", "Товар без SKU", "шт", 5) // Пройшов CSV, але впаде в домені
    ],
    ["рядок 3: помилка парсингу CSV"]
);

var (validEntities, allErrors) = Product.FromImportResult(fakeImport);
Console.WriteLine($"Валідних сутностей: {validEntities.Count}");
foreach (var err in allErrors)
    Console.WriteLine($" ! {err}");

static void TryDo(string title, Action action)
{
    try
    {
        action();
        Console.WriteLine($" {title}: виняток НЕ спрацював!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($" {title}: {ex.GetType().Name} - {ex.Message}");
    }
}