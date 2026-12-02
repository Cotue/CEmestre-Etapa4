using CEmestre.Core.Domain;

namespace CEmestre.Core.IO.Models;

/// <summary>Resultado de política preservado antes de la adaptación al dominio.</summary>
internal sealed class EvaluationRow
{
    internal EvaluationRow(IReadOnlyList<SelectionRow> selections, int totalCredits,
        bool isAccepted, RejectionReason? reason)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalCredits);
        if (isAccepted != (reason is null))
            throw new ArgumentException("El estado no coincide con la razón.", nameof(reason));

        Selections = DomainGuard.CopyWithoutNulls(selections, nameof(selections));
        TotalCredits = totalCredits;
        IsAccepted = isAccepted;
        Reason = reason;
    }

    internal IReadOnlyList<SelectionRow> Selections { get; }
    internal int TotalCredits { get; }
    internal bool IsAccepted { get; }
    internal RejectionReason? Reason { get; }
}
