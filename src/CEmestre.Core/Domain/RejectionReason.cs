namespace CEmestre.Core.Domain;

/// <summary>
/// Motivo de rechazo evaluado por Prolog. Solo se crea con los métodos estáticos,
/// que llenan únicamente el dato correspondiente al tipo; el resto queda null.
/// </summary>
public sealed class RejectionReason
{
    private RejectionReason(RejectionKind kind, string? career, string? area, string? courseA, string? courseB)
    {
        Kind = kind;
        Career = career;
        Area = area;
        CourseA = courseA;
        CourseB = courseB;
    }

    public RejectionKind Kind { get; }
    public string? Career { get; }
    public string? Area { get; }
    public string? CourseA { get; }
    public string? CourseB { get; }

    public static RejectionReason ForCareerBalance(string career)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(career);
        return new RejectionReason(RejectionKind.CareerBalance, career, null, null, null);
    }

    public static RejectionReason ForAreaLimit(string area)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(area);
        return new RejectionReason(RejectionKind.AreaLimit, null, area, null, null);
    }

    public static RejectionReason ForIncompatibility(string courseA, string courseB)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(courseA);
        ArgumentException.ThrowIfNullOrWhiteSpace(courseB);
        return new RejectionReason(RejectionKind.Incompatibility, null, null, courseA, courseB);
    }
}
