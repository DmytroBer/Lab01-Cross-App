using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public static class StoreFactory
{
    public static ICatalogStore Create(string[] args, IEnumerable<Product> seedData)
    {
        bool useFile = args.Contains("--file");
        bool useCache = args.Contains("--cache");
        string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "catalog.json");

        ICatalogStore store = useFile
            ? new FileCatalogStore(dataPath)
            : new InMemoryCatalogStore(seedData);

        return useCache ? new CachingCatalogStore(store) : store;
    }
}