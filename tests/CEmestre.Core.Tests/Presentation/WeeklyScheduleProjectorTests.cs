using CEmestre.Core.Domain;
using CEmestre.Core.Presentation;

namespace CEmestre.Core.Tests.Presentation;

[TestClass]
public sealed class WeeklyScheduleProjectorTests
{
    [TestMethod]
    public void ProjectsEverySessionAndOrdersByDayStartAndEnd()
    {
        CourseSelection a = Selection(" Ce01 ", " Nombre completo de ÁREA Ñ ", 7,
            new ScheduleBlock(WeekDay.Saturday, 1438, 1439),
            new ScheduleBlock(WeekDay.Monday, 451, 561),
            new ScheduleBlock(WeekDay.Thursday, 0, 30),
            new ScheduleBlock(WeekDay.Monday, 450, 560));
        CourseSelection b = Selection("B", "Segundo curso", 7,
            new ScheduleBlock(WeekDay.Friday, 10, 11),
            new ScheduleBlock(WeekDay.Tuesday, 100, 130),
            new ScheduleBlock(WeekDay.Wednesday, 200, 300),
            new ScheduleBlock(WeekDay.Monday, 450, 500));

        IReadOnlyList<WeeklyBlock> blocks = WeeklyScheduleProjector.Project(Accepted(a, b));

        Assert.HasCount(8, blocks);
        AssertBlock(blocks[0], WeekDay.Monday, 450, 500, "B", "Segundo curso", 7);
        AssertBlock(blocks[1], WeekDay.Monday, 450, 560, " Ce01 ", " Nombre completo de ÁREA Ñ ", 7);
        AssertBlock(blocks[2], WeekDay.Monday, 451, 561, " Ce01 ", " Nombre completo de ÁREA Ñ ", 7);
        AssertBlock(blocks[3], WeekDay.Tuesday, 100, 130, "B", "Segundo curso", 7);
        AssertBlock(blocks[4], WeekDay.Wednesday, 200, 300, "B", "Segundo curso", 7);
        AssertBlock(blocks[5], WeekDay.Thursday, 0, 30, " Ce01 ", " Nombre completo de ÁREA Ñ ", 7);
        AssertBlock(blocks[6], WeekDay.Friday, 10, 11, "B", "Segundo curso", 7);
        AssertBlock(blocks[7], WeekDay.Saturday, 1438, 1439, " Ce01 ", " Nombre completo de ÁREA Ñ ", 7);
    }

    [TestMethod]
    public void ExactTimeTiesPreserveSelectionOrderIncludingGroupsOfSameCourse()
    {
        var g1 = new CourseGroup(1, new[] { new ScheduleBlock(WeekDay.Monday, 10, 20) });
        var g2 = new CourseGroup(2, new[] { new ScheduleBlock(WeekDay.Monday, 10, 20) });
        var course = new Course("Z", "Curso Z", 0, "carrera", "area", new[] { g1, g2 });
        CourseSelection a = Selection("A", "Curso A", 3,
            new ScheduleBlock(WeekDay.Monday, 10, 20));
        var combination = Accepted(new CourseSelection(course, g2), a, new CourseSelection(course, g1));

        IReadOnlyList<WeeklyBlock> blocks = WeeklyScheduleProjector.Project(combination);

        Assert.HasCount(3, blocks);
        AssertBlock(blocks[0], WeekDay.Monday, 10, 20, "Z", "Curso Z", 2);
        AssertBlock(blocks[1], WeekDay.Monday, 10, 20, "A", "Curso A", 3);
        AssertBlock(blocks[2], WeekDay.Monday, 10, 20, "Z", "Curso Z", 1);
    }

    [TestMethod]
    public void RepeatedSelectionsAndIdenticalSessionsAreNotRemoved()
    {
        var session = new ScheduleBlock(WeekDay.Tuesday, 600, 660);
        CourseSelection selection = Selection("X", "Curso X", 4, session, session);
        var combination = Accepted(selection, selection);

        IReadOnlyList<WeeklyBlock> blocks = WeeklyScheduleProjector.Project(combination);

        Assert.HasCount(4, blocks);
        foreach (WeeklyBlock block in blocks)
            AssertBlock(block, WeekDay.Tuesday, 600, 660, "X", "Curso X", 4);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void PreservesOverlappingSessionsRegardlessOfEvaluation(bool isAccepted)
    {
        CourseSelection a = Selection("A", "Curso A", 1,
            new ScheduleBlock(WeekDay.Monday, 400, 500));
        CourseSelection b = Selection("B", "Curso B", 2,
            new ScheduleBlock(WeekDay.Monday, 450, 520));
        RejectionReason? reason = isAccepted ? null : RejectionReason.ForIncompatibility("A", "B");
        var combination = new Combination(8, new[] { a, b }, 0, isAccepted, reason);

        IReadOnlyList<WeeklyBlock> blocks = WeeklyScheduleProjector.Project(combination);

        Assert.HasCount(2, blocks);
        AssertBlock(blocks[0], WeekDay.Monday, 400, 500, "A", "Curso A", 1);
        AssertBlock(blocks[1], WeekDay.Monday, 450, 520, "B", "Curso B", 2);
        Assert.AreEqual(isAccepted, combination.IsAccepted);
        Assert.AreSame(reason, combination.Reason);
        Assert.AreEqual(8, combination.Ordinal);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void EmptyCombinationReturnsEmptyCollection(bool isAccepted)
    {
        RejectionReason? reason = isAccepted ? null : RejectionReason.ForAreaLimit("area");
        var combination = new Combination(1, Array.Empty<CourseSelection>(), 0, isAccepted, reason);

        Assert.HasCount(0, WeeklyScheduleProjector.Project(combination));
    }

    [TestMethod]
    public void ProjectRejectsNullCombination()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => WeeklyScheduleProjector.Project(null!));
    }

    [TestMethod]
    public void DoesNotMutateSourceAndReturnsReadOnlyIndependentResults()
    {
        var late = new ScheduleBlock(WeekDay.Saturday, 600, 700);
        var early = new ScheduleBlock(WeekDay.Monday, 100, 200);
        CourseSelection a = Selection("A", "Curso A", 1, late, early);
        CourseSelection b = Selection("B", "Curso B", 2,
            new ScheduleBlock(WeekDay.Tuesday, 200, 250));
        var combination = Accepted(a, b);

        IReadOnlyList<WeeklyBlock> first = WeeklyScheduleProjector.Project(combination);
        IReadOnlyList<WeeklyBlock> second = WeeklyScheduleProjector.Project(Accepted(b));

        Assert.HasCount(3, first);
        Assert.HasCount(1, second);
        AssertBlock(second[0], WeekDay.Tuesday, 200, 250, "B", "Curso B", 2);
        Assert.AreSame(a, combination.Selections[0]);
        Assert.AreSame(b, combination.Selections[1]);
        Assert.AreSame(late, a.Group.Blocks[0]);
        Assert.AreSame(early, a.Group.Blocks[1]);
        AssertBlock(first[0], WeekDay.Monday, 100, 200, "A", "Curso A", 1);
        AssertBlock(first[2], WeekDay.Saturday, 600, 700, "A", "Curso A", 1);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<WeeklyBlock>)first).Clear());
    }

    private static CourseSelection Selection(string code, string name, int groupNumber,
        params ScheduleBlock[] sessions)
    {
        var group = new CourseGroup(groupNumber, sessions);
        var course = new Course(code, name, 0, "carrera", "area", new[] { group });
        return new CourseSelection(course, group);
    }

    private static Combination Accepted(params CourseSelection[] selections) =>
        new(1, selections, 0, true, null);

    private static void AssertBlock(WeeklyBlock block, WeekDay day, int start, int end,
        string code, string name, int group)
    {
        Assert.AreEqual(day, block.Day);
        Assert.AreEqual(start, block.StartMinute);
        Assert.AreEqual(end, block.EndMinute);
        Assert.AreEqual(code, block.CourseCode);
        Assert.AreEqual(name, block.CourseName);
        Assert.AreEqual(group, block.GroupNumber);
    }
}
