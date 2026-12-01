using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public sealed class CachingCatalogStore(ICatalogStore inner) : ICatalogStore
{
    private readonly ICatalogStore _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    private IReadOnlyList<Product>? _cachedList;

    public IReadOnlyList<Product> List() => _cachedList ??= _inner.List();

    public Product? GetById(string id) => List().FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<Product> Find(Func<Product, bool> predicate) => List().Where(predicate).ToList();

    public void Add(Product item)
    {
        _inner.Add(item);
        _cachedList = null; // Інвалідація кешу при зміні даних
    }

    public void Update(Product item)
    {
        _inner.Update(item);
        _cachedList = null;
    }

    public bool Remove(string id)
    {
        bool removed = _inner.Remove(id);
        if (removed) _cachedList = null;
        return removed;
    }
}