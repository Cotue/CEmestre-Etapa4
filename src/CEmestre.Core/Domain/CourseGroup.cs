namespace CEmestre.Core.Domain;

/// <summary>Un grupo de un curso con sus sesiones. Puede no tener sesiones si nunca se selecciona.</summary>
public sealed class CourseGroup
{
    public CourseGroup(int number, IReadOnlyList<ScheduleBlock> blocks)
    {
        if (number <= 0)
            throw new ArgumentOutOfRangeException(nameof(number), number, "El número de grupo debe ser positivo.");

        Number = number;
        Blocks = DomainGuard.CopyWithoutNulls(blocks, nameof(blocks));
    }

    public int Number { get; }
    public IReadOnlyList<ScheduleBlock> Blocks { get; }
}
