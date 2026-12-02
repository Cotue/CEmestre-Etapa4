using CEmestre.Core.Domain;

namespace CEmestre.Core.Ordering;

//criterio de ordenamiento por menor suma de minutos libres entre sesiones del mismo dia
public sealed class FewerGapsCriterion : IOrderingCriterion
{
    public string Id => "gaps";
    public string Label => "Menos huecos";

    public decimal? Score(Combination combination)
    {
        ArgumentNullException.ThrowIfNull(combination);

        if (combination.Selections.Count == 0)
            return 0m;

        var blocksByDay = new Dictionary<WeekDay, List<ScheduleBlock>>();
        foreach (CourseSelection selection in combination.Selections)
        {
            foreach (ScheduleBlock block in selection.Group.Blocks)
            {
                if (!blocksByDay.TryGetValue(block.Day, out List<ScheduleBlock>? list))
                {
                    list = [];
                    blocksByDay[block.Day] = list;
                }
                list.Add(block);
            }
        }

        long totalGaps = 0;
        foreach (List<ScheduleBlock> dayBlocks in blocksByDay.Values)
        {
            dayBlocks.Sort(CompareBlocks);

            int occupiedEnd = dayBlocks[0].EndMinute;
            for (int i = 1; i < dayBlocks.Count; i++)
            {
                ScheduleBlock current = dayBlocks[i];
                if (current.StartMinute > occupiedEnd)
                    totalGaps += current.StartMinute - occupiedEnd;
                if (current.EndMinute > occupiedEnd)
                    occupiedEnd = current.EndMinute;
            }
        }

        return totalGaps;
    }

    private static int CompareBlocks(ScheduleBlock a, ScheduleBlock b)
    {
        int startComparison = a.StartMinute.CompareTo(b.StartMinute);
        return startComparison != 0 ? startComparison : a.EndMinute.CompareTo(b.EndMinute);
    }
}