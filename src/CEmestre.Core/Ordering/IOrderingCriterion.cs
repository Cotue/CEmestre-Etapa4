using CEmestre.Core.Domain;

namespace CEmestre.Core.Ordering;

/// <summary>
/// Strategy: criterio intercambiable de ordenamiento. Menor score es mejor; null = sin valor.
/// Implementaciones concretas en KANE3-51.
/// </summary>
public interface IOrderingCriterion
{
    string Id { get; }
    string Label { get; }
    decimal? Score(Combination combination);
}
