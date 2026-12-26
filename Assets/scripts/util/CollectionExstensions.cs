
using System.Collections.Generic;
using System.Linq;
using static System.Linq.Enumerable;

public static class CollectionExtensions {
    public static IEnumerable<(T, int)> WithIndices<T>(this IEnumerable<T> collection) {
        return collection.Select((it, idx) => (it, idx));
    }

    public static IEnumerable<(T, int x, int y)> MDWithIndices<T>(this T[,] values) {
        foreach (var x in Range(0, values.GetLength(0))) {
            foreach (var y in Range(0, values.GetLength(1))) {
                yield return (values[x, y], x, y);
            }
        }
    }
}