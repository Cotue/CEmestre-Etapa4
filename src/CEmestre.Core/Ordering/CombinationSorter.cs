using CEmestre.Core.Domain;

namespace CEmestre.Core.Ordering;

/// <summary>
/// Ordena combinaciones con cualquier IOrderingCriterion, sin conocer el criterio concreto.
/// Orden: no vacías antes que vacías; score numérico antes que null; score ascendente; ordinal ascendente.
/// Calcula el score una vez por elemento y no modifica la entrada.
/// </summary>
public static class CombinationSorter
{
    public static IReadOnlyList<Combination> Sort(IReadOnlyList<Combination> source, IOrderingCriterion criterion)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(criterion);

        var keyed = new SortKey[source.Count];
        for (int i = 0; i < source.Count; i++)
        {
            Combination combination = source[i]
                ?? throw new ArgumentException($"El elemento en la posición {i} es null.", nameof(source));
            keyed[i] = new SortKey(combination, combination.Selections.Count == 0, criterion.Score(combination));
        }

        Array.Sort(keyed, Compare);

        var result = new Combination[keyed.Length];
        for (int i = 0; i < keyed.Length; i++)
            result[i] = keyed[i].Item;
        return Array.AsReadOnly(result);
    }

    private static int Compare(SortKey a, SortKey b)
    {
        int r = a.IsEmpty.CompareTo(b.IsEmpty);          // false (no vacía) va primero
        if (r != 0) return r;

        r = (a.Score is null).CompareTo(b.Score is null); // número antes que null
        if (r != 0) return r;

        if (a.Score is decimal sa && b.Score is decimal sb)
        {
            r = sa.CompareTo(sb);                         // menor score primero
            if (r != 0) return r;
        }

        return a.Item.Ordinal.CompareTo(b.Item.Ordinal);  // desempate estable por ordinal
    }

    private readonly record struct SortKey(Combination Item, bool IsEmpty, decimal? Score);
}
