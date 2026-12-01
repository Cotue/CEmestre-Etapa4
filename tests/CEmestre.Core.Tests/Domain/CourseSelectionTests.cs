using CEmestre.Core.Domain;

namespace CEmestre.Core.Tests.Domain;

[TestClass]
public sealed class CourseSelectionTests
{
    private static CourseGroup G(int n) => new(n, [new ScheduleBlock(WeekDay.Monday, 450, 560)]);

    [TestMethod]
    public void GuardaReferenciasYDerivaMetadatosDelCurso()
    {
        CourseGroup g1 = G(1);
        var course = new Course("CE1101", "introducción a la programación", 3, "computadores", "computadores", [g1]);

        var selection = new CourseSelection(course, g1);

        Assert.AreSame(course, selection.Course);
        Assert.AreSame(g1, selection.Group);
        Assert.AreEqual(3, selection.Credits);
        Assert.AreEqual("computadores", selection.Career);
        Assert.AreEqual("computadores", selection.Area);
    }

    [TestMethod]
    public void RechazaGrupoAjenoConElMismoNumero()
    {
        var ce1101 = new Course("CE1101", "a", 3, "computadores", "computadores", [G(1)]);
        var ma1403 = new Course("MA1403", "b", 4, "matematica", "matematicas", [G(1)]);

        Assert.ThrowsExactly<ArgumentException>(() => new CourseSelection(ce1101, ma1403.Groups[0]));
    }

    [TestMethod]
    public void RechazaGrupoNuevoAunqueTengaElMismoNumero()
    {
        var course = new Course("CE1101", "a", 3, "c", "a", [G(1)]);
        Assert.ThrowsExactly<ArgumentException>(() => new CourseSelection(course, G(1)));
    }

    [TestMethod]
    public void RechazaGrupoSinSesiones()
    {
        var empty = new CourseGroup(2, []);
        var course = new Course("CE1101", "a", 3, "c", "a", [G(1), empty]);

        Assert.ThrowsExactly<ArgumentException>(() => new CourseSelection(course, empty));
    }

    [TestMethod]
    public void RechazaNulls()
    {
        CourseGroup g1 = G(1);
        var course = new Course("CE1101", "a", 3, "c", "a", [g1]);

        Assert.ThrowsExactly<ArgumentNullException>(() => new CourseSelection(null!, g1));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CourseSelection(course, null!));
    }
}
