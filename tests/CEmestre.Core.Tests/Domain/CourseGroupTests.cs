using CEmestre.Core.Domain;

namespace CEmestre.Core.Tests.Domain;

[TestClass]
public sealed class CourseGroupTests
{
    [TestMethod]
    public void GuardaNumeroYVariosBloques()
    {
        var group = new CourseGroup(1, [
            new ScheduleBlock(WeekDay.Tuesday, 450, 560),
            new ScheduleBlock(WeekDay.Thursday, 450, 560)
        ]);

        Assert.AreEqual(1, group.Number);
        Assert.HasCount(2, group.Blocks);
    }

    [TestMethod]
    public void PermiteGrupoSinBloques()
    {
        var group = new CourseGroup(5, []);
        Assert.IsEmpty(group.Blocks);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-3)]
    public void RechazaNumeroNoPositivo(int number)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CourseGroup(number, []));
    }

    [TestMethod]
    public void RechazaListaNullYElementoNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new CourseGroup(1, null!));
        Assert.ThrowsExactly<ArgumentException>(() => new CourseGroup(1, [null!]));
    }

    [TestMethod]
    public void HaceCopiaDefensivaDeLosBloques()
    {
        var original = new List<ScheduleBlock> { new(WeekDay.Monday, 420, 530) };
        var group = new CourseGroup(1, original);

        original.Add(new ScheduleBlock(WeekDay.Friday, 600, 700));

        Assert.HasCount(1, group.Blocks);
        Assert.ThrowsExactly<NotSupportedException>(
            () => ((IList<ScheduleBlock>)group.Blocks).Add(new ScheduleBlock(WeekDay.Friday, 600, 700)));
    }
}
