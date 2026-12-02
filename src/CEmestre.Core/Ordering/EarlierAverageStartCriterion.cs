using CEmestre.Core.Domain;

namespace CEmestre.Core.Ordering;

//criterio de ordenamiento por promedio decimal mas temprano del primer inicio diario
public sealed class EarlierAverageStartCriterion : IOrderingCriterion
{
    public string Id => "average-start";
    public string Label => "Inicio promedio mas temprano";

    public decimal? Score(Combination combination)
    {
        ArgumentNullException.ThrowIfNull(combination);

        if (combination.Selections.Count == 0)
            return null;

        var earliestByDay = new Dictionary<WeekDay, int>();
        foreach (CourseSelection selection in combination.Selections)
        {
            foreach (ScheduleBlock block in selection.Group.Blocks)
            {
                if (!earliestByDay.TryGetValue(block.Day, out int currentMin) || block.StartMinute < currentMin)
                    earliestByDay[block.Day] = block.StartMinute;
            }
        }

        if (earliestByDay.Count == 0)
            return null;

        decimal sum = 0m;
        foreach (int startMinute in earliestByDay.Values)
            sum += startMinute;

        return sum / earliestByDay.Count;
    }
}