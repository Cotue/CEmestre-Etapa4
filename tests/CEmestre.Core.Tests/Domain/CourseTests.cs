using CEmestre.Core.Domain;

namespace CEmestre.Core.Tests.Domain;

[TestClass]
public sealed class CourseTests
{
    private static CourseGroup G(int n) => new(n, [new ScheduleBlock(WeekDay.Monday, 450, 560)]);

    [TestMethod]
    public void GuardaDatosExactosSinModificarTexto()
    {
        var course = new Course("CE1101", "introducción a la programación", 3, "computadores", "computadores", [G(1), G(2)]);

        Assert.AreEqual("CE1101", course.Code);
        Assert.AreEqual("introducción a la programación", course.Name);
        Assert.AreEqual(3, course.Credits);
        Assert.AreEqual("computadores", course.Career);
        Assert.AreEqual("computadores", course.Area);
        Assert.AreEqual(2, course.Groups.Count);
    }

    [TestMethod]
    public void PermiteCeroCreditos()
    {
        var course = new Course("SE1106", "actividad", 0, "cultura_deporte", "optativas", [G(1)]);
        Assert.AreEqual(0, course.Credits);
    }

    [TestMethod]
    public void RechazaCreditosNegativos()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new Course("CE1101", "x", -1, "c", "a", [G(1)]));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void RechazaTextosEnBlanco(string? value)
    {
        Assert.Throws<ArgumentException>(() => new Course(value!, "n", 3, "c", "a", [G(1)]));
        Assert.Throws<ArgumentException>(() => new Course("C", value!, 3, "c", "a", [G(1)]));
        Assert.Throws<ArgumentException>(() => new Course("C", "n", 3, value!, "a", [G(1)]));
        Assert.Throws<ArgumentException>(() => new Course("C", "n", 3, "c", value!, [G(1)]));
    }

    [TestMethod]
    public void RechazaGruposRepetidos()
    {
        Assert.ThrowsExactly<ArgumentException>(
            () => new Course("CE1101", "x", 3, "c", "a", [G(1), G(1)]));
    }

    [TestMethod]
    public void RechazaGruposNullOElementoNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new Course("C", "n", 3, "c", "a", null!));
        Assert.ThrowsExactly<ArgumentException>(() => new Course("C", "n", 3, "c", "a", [null!]));
    }

    [TestMethod]
    public void HaceCopiaDefensivaDeLosGrupos()
    {
        var original = new List<CourseGroup> { G(1) };
        var course = new Course("C", "n", 3, "c", "a", original);

        original.Add(G(2));

        Assert.AreEqual(1, course.Groups.Count);
    }
}
