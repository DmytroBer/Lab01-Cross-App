using Cli.Sinks;
using Core;
using Core.Abstractions;
using Core.Dto;
using Core.Events;
using Core.Services;
using Core.Storage;

var logPath = Path.Combine(AppContext.BaseDirectory, "logs", "app.log");
Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

ICatalogStore store = StoreFactory.Create(args, SampleData.Products());
// Додаткове 1: передаємо FileSink (або ConsoleSink) через конструктор (ручний DI)
INotificationSink sink = new FileSink(Path.Combine(AppContext.BaseDirectory, "logs", "sink.log"));
var service = new CatalogService(store, sink);

// Підписник 1: локальний метод (пише в консоль та у logs/app.log)
void OnCatalogChanged(object? sender, CatalogChangedEventArgs e)
{
    var line = $"{e.At:HH:mm:ss} {e.Kind,-8} {e.Id} {e.Delta,4:+0;-0} -> залишок {e.QuantityAfter}";
    Console.WriteLine(line);
    File.AppendAllText(logPath, line + Environment.NewLine);
}

// Підписник 2: лямбда із замиканням над змінною changes
int changes = 0;
service.Changed += (_, _) => changes++;
service.Changed += OnCatalogChanged;

Console.WriteLine("=== 1. Успішні операції та робота двох підписників ===");
var created = service.Add("SKU-101", "Кабель UTP cat6", "м", 50);
service.Receive(created.Id, 25);
service.Issue(created.Id, 10);
Console.WriteLine($"Подій зафіксовано лічильником: {changes}");

Console.WriteLine("\n=== 2. Відписка (-=) від OnCatalogChanged ===");
service.Changed -= OnCatalogChanged;
service.Receive(created.Id, 5); // Консоль та app.log мовчать, але changes зросте
Console.WriteLine($"Після тихої операції подій у лічильнику: {changes}");

Console.WriteLine("\n=== 3. Сценарій відмови (подія НЕ виникає) ===");
try
{
    service.Receive(created.Id, -15);
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка ({ex.GetType().Name}): {ex.Message}");
}
Console.WriteLine($"Лічильник подій після помилки не змінився: {changes}");

Console.WriteLine("\n=== 4. Пошук через делегат Func<Product, bool> ===");
var lowStock = service.FindAll(p => p.Quantity < 50);
Console.WriteLine($"Товарів із залишком < 50 ({lowStock.Count} шт.):");
foreach (var p in lowStock)
    Console.WriteLine($" - {p.Sku}: {p.Name} ({p.Quantity} {p.Unit})");

Console.WriteLine("\n=== 5. Пакетний імпорт із делегатом Action<string> (Додаткове 2) ===");
var incomingDtos = new[]
{
    new ProductDto(Guid.NewGuid().ToString("N")[..8], "SKU-202", "Ізолента ПВХ", "шт", 80),
    new ProductDto("BAD-01", "", "Товар без артикулу", "шт", 10) // Порушує інваріант
};
int count = service.ImportBatch(incomingDtos, error => Console.WriteLine($" [Звіт імпорту] {error}"));
Console.WriteLine($"Успішно імпортовано: {count}");