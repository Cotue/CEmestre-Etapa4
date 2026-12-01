namespace CEmestre.Core.Domain;

/// <summary>Conjunto de combinaciones cargadas. Puede estar vacío; los ordinales son únicos.</summary>
public sealed class CombinationDataset
{
    public CombinationDataset(IReadOnlyList<Combination> combinations)
    {
        IReadOnlyList<Combination> copy = DomainGuard.CopyWithoutNulls(combinations, nameof(combinations));
        var seen = new HashSet<int>();
        foreach (Combination combination in copy)
        {
            if (!seen.Add(combination.Ordinal))
                throw new ArgumentException($"El ordinal {combination.Ordinal} está repetido.", nameof(combinations));
        }
        Combinations = copy;
    }

    public IReadOnlyList<Combination> Combinations { get; }
}
