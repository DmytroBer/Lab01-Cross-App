namespace Core.Reports;

public sealed record StockMovement(string ProductId, int Delta, DateTimeOffset At);

public sealed record MovementSummaryLine(string Sku, string Name, int OperationsCount, int NetDelta);