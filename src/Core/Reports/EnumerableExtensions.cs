namespace Core.Reports;

public static class EnumerableExtensions
{
    public static IEnumerable<T> TopBy<T, TUnique>(
        this IEnumerable<T> source,
        Func<T, int> keySelector,
        Func<T, TUnique> tieBreaker,
        int count,
        IComparer<TUnique>? comparer = null)
    {
        if (count <= 0) return [];
        return source
            .OrderByDescending(keySelector)
            .ThenBy(tieBreaker, comparer)
            .Take(count);
    }
}