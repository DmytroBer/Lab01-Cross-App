using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;

// Composition Root: вибір реалізації через фабрику (або тернарний оператор)
ICatalogStore store = StoreFactory.Create(args, SampleData.Products());
var service = new CatalogService(store);

Console.WriteLine($"=== Режим сховища: {store.GetType().Name} ===");

// 1. Додавання та зміна стану
var created = service.Add("SKU-101", "Кабель UTP cat6", "м", 50);
service.Receive(created.Id, 25);
service.Issue(created.Id, 10);

Console.WriteLine($"\nУсього записів у каталозі: {service.All().Count}");
foreach (var p in service.All().TakeLast(5))
    Console.WriteLine($" {p.Id,-10} {p.Sku,-10} {p.Name,-24} {p.Quantity,5} {p.Unit}");

// 2. Пошук за id та за предикатом (Додаткове 2)
var found = service.Find(created.Id);
Console.WriteLine($"\nЗнайдено за ID ({created.Id}): {found?.Name} — {found?.Quantity} {found?.Unit}");

var lowStock = service.SearchLowStock(40);
Console.WriteLine($"Товарів із залишком <= 40: {lowStock.Count} шт.");

// 3. Сценарій відмови
Console.WriteLine("\n=== Сценарій відмови ===");
try
{
    service.Receive("fake-id-999", 10);
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка перехоплена ({ex.GetType().Name}): {ex.Message}");
}