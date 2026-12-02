using CEmestre.Core.Domain;

namespace CEmestre.Core.Ordering;

//criterio de ordenamiento por menor jornada maxima diaria
public sealed class ShorterLongestDayCriterion : IOrderingCriterion
{
    public string Id => "longest-day";
    public string Label => "Menor jornada maxima";

    public decimal? Score(Combination combination)
    {
        ArgumentNullException.ThrowIfNull(combination);

        if (combination.Selections.Count == 0)
            return 0m;

        var spanByDay = new Dictionary<WeekDay, (int MinStart, int MaxEnd)>();
        foreach (CourseSelection selection in combination.Selections)
        {
            foreach (ScheduleBlock block in selection.Group.Blocks)
            {
                if (!spanByDay.TryGetValue(block.Day, out (int MinStart, int MaxEnd) span))
                    spanByDay[block.Day] = (block.StartMinute, block.EndMinute);
                else
                    spanByDay[block.Day] = (Math.Min(span.MinStart, block.StartMinute), Math.Max(span.MaxEnd, block.EndMinute));
            }
        }

        int maxSpan = 0;
        foreach ((int minStart, int maxEnd) in spanByDay.Values)
        {
            int duration = maxEnd - minStart;
            if (duration > maxSpan)
                maxSpan = duration;
        }

        return maxSpan;
    }
}