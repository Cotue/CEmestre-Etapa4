using CEmestre.Core.Domain;
using CEmestre.Core.Ordering;

namespace CEmestre.Core.Application;

//estado de exploracion: combinaciones ordenadas, criterio activo y seleccion
public sealed class ExplorerSession
{
    public ExplorerSession(IOrderingCriterion initialCriterion)
    {
        ArgumentNullException.ThrowIfNull(initialCriterion);
        CurrentCriterion = initialCriterion;
        OrderedCombinations = Array.Empty<Combination>();
    }

    public CombinationDataset? Dataset { get; private set; }
    public IOrderingCriterion CurrentCriterion { get; private set; }
    public IReadOnlyList<Combination> OrderedCombinations { get; private set; }
    public Combination? SelectedCombination { get; private set; }

    public void Replace(CombinationDataset dataset)
    {
        ArgumentNullException.ThrowIfNull(dataset);

        IReadOnlyList<Combination> ordered = CombinationSorter.Sort(dataset.Combinations, CurrentCriterion);
        Combination? selected = ordered.Count > 0 ? ordered[0] : null;

        Dataset = dataset;
        OrderedCombinations = ordered;
        SelectedCombination = selected;
    }

    public void Clear()
    {
        Dataset = null;
        OrderedCombinations = Array.Empty<Combination>();
        SelectedCombination = null;
    }

    public void ChangeCriterion(IOrderingCriterion criterion)
    {
        ArgumentNullException.ThrowIfNull(criterion);

        if (Dataset is null)
        {
            CurrentCriterion = criterion;
            return;
        }

        IReadOnlyList<Combination> ordered = CombinationSorter.Sort(Dataset.Combinations, criterion);
        Combination? preserved = null;

        if (SelectedCombination is not null)
        {
            int targetOrdinal = SelectedCombination.Ordinal;
            foreach (Combination candidate in ordered)
            {
                if (candidate.Ordinal == targetOrdinal)
                {
                    preserved = candidate;
                    break;
                }
            }
        }

        CurrentCriterion = criterion;
        OrderedCombinations = ordered;
        SelectedCombination = preserved;
    }

    public void Select(int ordinal)
    {
        foreach (Combination candidate in OrderedCombinations)
        {
            if (candidate.Ordinal == ordinal)
            {
                SelectedCombination = candidate;
                return;
            }
        }

        throw new ArgumentException($"No existe ninguna combinación con el ordinal {ordinal} en la sesión.", nameof(ordinal));
    }
}