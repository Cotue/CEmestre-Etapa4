using CEmestre.Core.Domain;
using CEmestre.Core.Presentation;

namespace CEmestre.Core.Tests.Presentation;

[TestClass]
public sealed class WeeklyBlockTests
{
    [TestMethod]
    public void GuardaDatosExactos()
    {
        var b = new WeeklyBlock(WeekDay.Saturday, 30, 140, "CS1502", "introducción a la técnica ciencia y tecnología", 2);

        Assert.AreEqual(WeekDay.Saturday, b.Day);
        Assert.AreEqual(30, b.StartMinute);
        Assert.AreEqual(140, b.EndMinute);
        Assert.AreEqual("CS1502", b.CourseCode);
        Assert.AreEqual("introducción a la técnica ciencia y tecnología", b.CourseName);
        Assert.AreEqual(2, b.GroupNumber);
    }

    [TestMethod]
    [DataRow(-1, 60)]
    [DataRow(600, 600)]
    [DataRow(600, 540)]
    [DataRow(600, 1440)]
    public void RechazaIntervalosInvalidos(int start, int end)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new WeeklyBlock(WeekDay.Monday, start, end, "CE1101", "n", 1));
    }

    [TestMethod]
    public void RechazaDiaTextoOGrupoInvalidos()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new WeeklyBlock((WeekDay)6, 450, 560, "CE1101", "n", 1));
        Assert.Throws<ArgumentException>(() => new WeeklyBlock(WeekDay.Monday, 450, 560, " ", "n", 1));
        Assert.Throws<ArgumentException>(() => new WeeklyBlock(WeekDay.Monday, 450, 560, "CE1101", "", 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new WeeklyBlock(WeekDay.Monday, 450, 560, "CE1101", "n", 0));
    }
}
