namespace CEmestre.Core.IO.Models;

/// <summary>Selección de Prolog todavía sin resolver contra el catálogo.</summary>
internal sealed class SelectionRow
{
    internal SelectionRow(string courseCode, int groupNumber, int credits, string career, string area)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(courseCode);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(groupNumber);
        ArgumentOutOfRangeException.ThrowIfNegative(credits);
        ArgumentException.ThrowIfNullOrWhiteSpace(career);
        ArgumentException.ThrowIfNullOrWhiteSpace(area);

        CourseCode = courseCode;
        GroupNumber = groupNumber;
        Credits = credits;
        Career = career;
        Area = area;
    }

    internal string CourseCode { get; }
    internal int GroupNumber { get; }
    internal int Credits { get; }
    internal string Career { get; }
    internal string Area { get; }
}
