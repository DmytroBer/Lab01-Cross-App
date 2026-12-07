using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Core.Events;

namespace Core.Services;

public sealed class CatalogService(ICatalogStore store, INotificationSink? sink = null)
{
    private readonly ICatalogStore _store = store ?? throw new ArgumentNullException(nameof(store));
    private readonly INotificationSink? _sink = sink;

    public event EventHandler<CatalogChangedEventArgs>? Changed;

    private void OnChanged(Product p, CatalogChangeKind kind, int delta)
    {
        Changed?.Invoke(this, new CatalogChangedEventArgs(p.Id, kind, delta, p.Quantity));
        _sink?.Notify($"[Sink] {kind}: {p.Sku} (дельта: {delta:+0;-0}, залишок: {p.Quantity})");
    }

    public Product Add(string sku, string name, string unit, int quantity)
    {
        var product = Product.Create(Guid.NewGuid().ToString("N")[..8], sku, name, unit, quantity);
        product.ChangeStatus(ProductStatus.Active);
        _store.Add(product);
        OnChanged(product, CatalogChangeKind.Added, quantity);
        return product;
    }

    public void Receive(string id, int quantity)
    {
        var product = _store.GetById(id)
            ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        product.RegisterArrival(quantity);
        _store.Update(product);
        OnChanged(product, CatalogChangeKind.Received, quantity);
    }

    public void Issue(string id, int quantity)
    {
        var product = _store.GetById(id)
            ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        product.Issue(quantity);
        _store.Update(product);
        OnChanged(product, CatalogChangeKind.Issued, -quantity);
    }

    public void Remove(string id)
    {
        var product = _store.GetById(id)
            ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        if (_store.Remove(id))
            OnChanged(product, CatalogChangeKind.Removed, -product.Quantity);
    }

    public IReadOnlyList<Product> All() => _store.List();
    public Product? Find(string id) => _store.GetById(id);

    // Делегат Func<Product, bool> для фільтрації (Крок 7)
    public IReadOnlyList<Product> FindAll(Func<Product, bool> predicate) =>
        _store.List().Where(predicate).ToList();

    // Додаткове 2: Action<string> для звітування про пропущені рядки при імпорті
    public int ImportBatch(IEnumerable<ProductDto> dtos, Action<string>? onSkipped = null)
    {
        int imported = 0;
        foreach (var dto in dtos)
        {
            try
            {
                var product = Product.FromDto(dto);
                _store.Add(product);
                OnChanged(product, CatalogChangeKind.Added, product.Quantity);
                imported++;
            }
            catch (Exception ex)
            {
                onSkipped?.Invoke($"Рядок '{dto.Id}' ({dto.Sku}) пропущено: {ex.Message}");
            }
        }
        return imported;
    }
}