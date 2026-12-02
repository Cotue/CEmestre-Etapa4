using CEmestre.Core.Domain;

namespace CEmestre.Core.Presentation;

/// <summary>Proyecta todas las sesiones seleccionadas sin modificar el dominio ni su evaluación.</summary>
public static class WeeklyScheduleProjector
{
    public static IReadOnlyList<WeeklyBlock> Project(Combination combination)
    {
        ArgumentNullException.ThrowIfNull(combination);

        var blocks = new List<WeeklyBlock>();
        foreach (CourseSelection selection in combination.Selections)
        {
            foreach (ScheduleBlock session in selection.Group.Blocks)
            {
                blocks.Add(new WeeklyBlock(
                    session.Day,
                    session.StartMinute,
                    session.EndMinute,
                    selection.Course.Code,
                    selection.Course.Name,
                    selection.Group.Number));
            }
        }

        // OrderBy/ThenBy son estables: los empates conservan el orden de recorrido.
        return Array.AsReadOnly(blocks
            .OrderBy(block => block.Day)
            .ThenBy(block => block.StartMinute)
            .ThenBy(block => block.EndMinute)
            .ToArray());
    }
}
