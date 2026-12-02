using CEmestre.Core.Domain;

namespace CEmestre.Core.Ordering;

//criterio de ordenamiento por menor cantidad de dias distintos con clases
public sealed class FewerDaysCriterion : IOrderingCriterion
{
    public string Id => "days";
    public string Label => "Menos dias";

    public decimal? Score(Combination combination)
    {
        ArgumentNullException.ThrowIfNull(combination);

        if (combination.Selections.Count == 0)
            return 0m;

        var days = new HashSet<WeekDay>();
        foreach (CourseSelection selection in combination.Selections)
        {
            foreach (ScheduleBlock block in selection.Group.Blocks)
                days.Add(block.Day);
        }

        return days.Count;
    }
}