using Core;
using Core.Domain;
using Core.Reports;
using Core.Services;
using Core.Storage;
using Core.Abstractions;

ICatalogStore store = StoreFactory.Create(args, SampleData.Products());
var service = new CatalogService(store);

var items = service.All();
var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "report-top";

switch (command)
{
    case "report-top":
        Console.WriteLine("=== Топ-5 позицій за залишком ===");
        Print(ReportService.TopByQuantity(items, 5));
        break;

    case "report-low":
        Console.WriteLine("=== Дефіцитні позиції (< 10) ===");
        Print(ReportService.LowStock(items, 10));
        break;

    case "report-groups":
        Console.WriteLine("=== Зведення за одиницями виміру ===");
        foreach (var g in ReportService.ByUnit(items))
            Console.WriteLine($" {g.Key,-6} позицій: {g.Count,3}  сумарно: {g.TotalQuantity,6}");
        break;

    case "report-sum":
        Console.WriteLine("=== Загальні агрегати каталогу ===");
        var t = ReportService.Totals(items);
        Console.WriteLine($" позицій {t.Items}, всього {t.Total}, середнє {t.Average:F2}, макс {t.Max}");
        break;

    case "report-join":
        Console.WriteLine("=== Зведений звіт товарів та переміщень (GroupJoin) ===");
        var movements = new[]
        {
            new StockMovement("P-001", +50, DateTimeOffset.Now.AddHours(-3)),
            new StockMovement("P-001", -20, DateTimeOffset.Now.AddHours(-1)),
            new StockMovement("P-005", +10, DateTimeOffset.Now.AddMinutes(-30))
        };
        foreach (var line in ReportService.JoinWithMovements(items, movements).Take(6))
           Console.WriteLine($" {line.Sku,-10} {line.Name,-24} операцій: {line.OperationsCount,2}  рух: {line.NetDelta,4:+0;-0;0}");
        break;

    case "report-bench":
        Console.WriteLine("=== Бенчмарк на 100 000 записах ===");
        var (streamingMs, materializedMs) = ReportService.Benchmark100k();
        Console.WriteLine($" Потоковий ланцюжок (без проміжного ToList): {streamingMs} мс");
        Console.WriteLine($" Із проміжним ToList() на кожному кроці:     {materializedMs} мс");
        break;

    default:
        Console.WriteLine("Доступні команди: report-top | report-low | report-groups | report-sum | report-join | report-bench");
        break;
}

Console.WriteLine("\n=== Демонстрація відкладеного виконання LINQ ===");
var source = service.All().ToList();
var query = ReportService.LowStockDeferred(source, 10); // запит побудовано, але ще не виконано
Console.WriteLine($"Дефіцитних до змін:    {query.Count()}");

source.Add(Product.Create("tmp00001", "SKU-999", "Скоба монтажна", "шт", 3));
Console.WriteLine($"Дефіцитних після змін: {query.Count()}"); // перерахувалося на оновленому списку

var snapshot = query.ToList(); // матеріалізація результату
source.Clear();
Console.WriteLine($"У знімку лишилось:     {snapshot.Count}"); // зафіксований знімок не змінився

static void Print(IReadOnlyList<StockLine> lines)
{
    if (lines.Count == 0)
    {
        Console.WriteLine(" (немає записів)");
        return;
    }
    foreach (var l in lines)
        Console.WriteLine($" {l.Sku,-10} {l.Name,-24} {l.Quantity,6} {l.Unit}");
}