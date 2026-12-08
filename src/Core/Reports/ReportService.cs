using System.Diagnostics;
using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    // 1) Фільтр + сортування + проєкція
    public static IReadOnlyList<StockLine> LowStock(IEnumerable<Product> source, int threshold) =>
        source.Where(p => p.Quantity < threshold)
              .OrderBy(p => p.Quantity)
              .ThenBy(p => p.Sku, StringComparer.Ordinal)
              .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
              .ToList();

    // 2) Топ-N зі стабільним порядком (використовує власний TopBy — Додаткове 2)
    public static IReadOnlyList<StockLine> TopByQuantity(IEnumerable<Product> source, int n) =>
        source.TopBy(p => p.Quantity, p => p.Sku, n, StringComparer.Ordinal)
              .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
              .ToList();

    // 3) Групування з підрахунком і сумою (методний синтаксис)
    public static IReadOnlyList<GroupSummary> ByUnit(IEnumerable<Product> source) =>
        source.GroupBy(p => p.Unit, StringComparer.OrdinalIgnoreCase)
              .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(p => p.Quantity)))
              .OrderByDescending(s => s.TotalQuantity)
              .ThenBy(s => s.Key, StringComparer.OrdinalIgnoreCase)
              .ToList();

    // 3б) Додаткове 3: те саме групування у синтаксисі запитів (query syntax)
    public static IReadOnlyList<GroupSummary> ByUnitQuerySyntax(IEnumerable<Product> source) =>
        (from product in source
         group product by product.Unit.ToLowerInvariant() into g
         let total = g.Sum(p => p.Quantity)
         orderby total descending, g.Key
         select new GroupSummary(g.Key, g.Count(), total))
        .ToList();

    // 4) Агрегати з обробкою порожньої послідовності
    public static (int Items, int Total, double Average, int Max) Totals(IEnumerable<Product> source)
    {
        var list = source.ToList();
        return list.Count == 0
            ? (0, 0, 0d, 0)
            : (list.Count, list.Sum(p => p.Quantity), list.Average(p => p.Quantity), list.Max(p => p.Quantity));
    }

    // Відкладений запит (повертає IEnumerable без матеріалізації для демо Кроку 3)
    public static IEnumerable<Product> LowStockDeferred(IEnumerable<Product> source, int threshold) =>
        source.Where(p => p.Quantity < threshold);

    // Додаткове 1: GroupJoin товарів із журналом переміщень
    public static IReadOnlyList<MovementSummaryLine> JoinWithMovements(
        IEnumerable<Product> products,
        IEnumerable<StockMovement> movements) =>
        products.GroupJoin(
                    movements,
                    p => p.Id,
                    m => m.ProductId,
                    (p, moves) =>
                    {
                        var list = moves.ToList();
                        return new MovementSummaryLine(p.Sku, p.Name, list.Count, list.Sum(m => m.Delta));
                    })
                .OrderByDescending(x => x.OperationsCount)
                .ThenBy(x => x.Sku, StringComparer.Ordinal)
                .ToList();

    // Додаткове 4: Порівняння продуктивності з проміжним ToList() і без нього на 100 000 елементах
    public static (long WithoutIntermediateToListMs, long WithIntermediateToListMs) Benchmark100k()
    {
        var bigData = Enumerable.Range(1, 100_000)
            .Select(i => Product.Create($"id-{i:D6}", $"SKU-{i:D6}", $"Товар {i}", i % 2 == 0 ? "шт" : "м", i % 500))
            .ToList();

        var sw = Stopwatch.StartNew();
        var r1 = bigData
            .Where(p => p.Quantity < 50)
            .OrderByDescending(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal)
            .Take(10)
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();
        sw.Stop();
        long timeStreaming = sw.ElapsedMilliseconds;

        sw.Restart();
      var r2 = bigData
            .Where(p => p.Quantity < 50).ToList()
            .OrderByDescending(p => p.Quantity)
            .ThenBy(p => p.Sku, StringComparer.Ordinal).ToList()
            .Take(10).ToList()
            .Select(p => new StockLine(p.Sku, p.Name, p.Quantity, p.Unit))
            .ToList();
        sw.Stop();
        long timeMaterialized = sw.ElapsedMilliseconds;

        _ = r1.Count + r2.Count;
        return (timeStreaming, timeMaterialized);
    }
}