namespace CEmestre.Core.Domain;

/// <summary>
/// Combinación evaluada por Prolog. C# conserva el resultado tal cual: no recalcula
/// política, choques ni total. La razón es null si y solo si la combinación es aceptada.
/// </summary>
public sealed class Combination
{
    public Combination(int ordinal, IReadOnlyList<CourseSelection> selections, int totalCredits, bool isAccepted, RejectionReason? reason)
    {
        if (ordinal <= 0)
            throw new ArgumentOutOfRangeException(nameof(ordinal), ordinal, "El ordinal debe ser positivo.");
        if (totalCredits < 0)
            throw new ArgumentOutOfRangeException(nameof(totalCredits), totalCredits, "El total de créditos no puede ser negativo.");
        if (isAccepted && reason is not null)
            throw new ArgumentException($"La combinación {ordinal} es aceptada y no puede tener razón de rechazo.", nameof(reason));
        if (!isAccepted && reason is null)
            throw new ArgumentException($"La combinación {ordinal} es rechazada y requiere una razón.", nameof(reason));

        Ordinal = ordinal;
        Selections = DomainGuard.CopyWithoutNulls(selections, nameof(selections));
        TotalCredits = totalCredits;
        IsAccepted = isAccepted;
        Reason = reason;
    }

    public int Ordinal { get; }
    public IReadOnlyList<CourseSelection> Selections { get; }
    public int TotalCredits { get; }
    public bool IsAccepted { get; }
    public RejectionReason? Reason { get; }
}
