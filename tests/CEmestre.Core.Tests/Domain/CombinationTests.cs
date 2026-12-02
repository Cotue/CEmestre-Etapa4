using CEmestre.Core.Domain;

namespace CEmestre.Core.Tests.Domain;

[TestClass]
public sealed class CombinationTests
{
    private static CourseSelection Sel()
    {
        var g1 = new CourseGroup(1, [new ScheduleBlock(WeekDay.Tuesday, 450, 560)]);
        var course = new Course("CE1101", "introducción a la programación", 3, "computadores", "computadores", [g1]);
        return new CourseSelection(course, g1);
    }

    [TestMethod]
    public void AceptadaSinRazon()
    {
        var c = new Combination(1, [Sel()], 3, true, null);

        Assert.AreEqual(1, c.Ordinal);
        Assert.HasCount(1, c.Selections);
        Assert.AreEqual(3, c.TotalCredits);
        Assert.IsTrue(c.IsAccepted);
        Assert.IsNull(c.Reason);
    }

    [TestMethod]
    public void RechazadaConRazon()
    {
        var reason = RejectionReason.ForCareerBalance("computadores");
        var c = new Combination(2, [Sel()], 3, false, reason);

        Assert.IsFalse(c.IsAccepted);
        Assert.AreSame(reason, c.Reason);
    }

    [TestMethod]
    public void CombinacionVaciaEsValida()
    {
        var c = new Combination(5, [], 0, true, null);
        Assert.IsEmpty(c.Selections);
    }

    [TestMethod]
    public void NoRecalculaElTotal()
    {
        // El total viene de Prolog; validar la suma es tarea del lector, no del dominio.
        var c = new Combination(1, [Sel()], 99, true, null);
        Assert.AreEqual(99, c.TotalCredits);
    }

    [TestMethod]
    public void RechazaRazonIncoherente()
    {
        Assert.ThrowsExactly<ArgumentException>(
            () => new Combination(1, [], 0, true, RejectionReason.ForAreaLimit("optativas")));
        Assert.ThrowsExactly<ArgumentException>(
            () => new Combination(1, [], 0, false, null));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void RechazaOrdinalNoPositivo(int ordinal)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Combination(ordinal, [], 0, true, null));
    }

    [TestMethod]
    public void RechazaTotalNegativo()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Combination(1, [], -1, true, null));
    }

    [TestMethod]
    public void RechazaSeleccionesNullOElementoNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new Combination(1, null!, 0, true, null));
        Assert.ThrowsExactly<ArgumentException>(() => new Combination(1, [null!], 0, true, null));
    }

    [TestMethod]
    public void HaceCopiaDefensivaDeLasSelecciones()
    {
        var original = new List<CourseSelection> { Sel() };
        var c = new Combination(1, original, 3, true, null);

        original.Add(Sel());

        Assert.HasCount(1, c.Selections);
    }
}

[TestClass]
public sealed class CombinationDatasetTests
{
    private static Combination C(int ordinal) => new(ordinal, [], 0, true, null);

    [TestMethod]
    public void ConservaOrdenYCantidad()
    {
        var ds = new CombinationDataset([C(1), C(2), C(3)]);

        Assert.HasCount(3, ds.Combinations);
        Assert.AreEqual(1, ds.Combinations[0].Ordinal);
        Assert.AreEqual(3, ds.Combinations[2].Ordinal);
    }

    [TestMethod]
    public void DatasetVacioEsValido()
    {
        Assert.IsEmpty(new CombinationDataset([]).Combinations);
    }

    [TestMethod]
    public void ConservaRegistrosIdenticosConOrdinalDistinto()
    {
        var ds = new CombinationDataset([C(1), C(2)]);
        Assert.HasCount(2, ds.Combinations);
    }

    [TestMethod]
    public void RechazaOrdinalDuplicado()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new CombinationDataset([C(1), C(1)]));
    }

    [TestMethod]
    public void RechazaListaNullOElementoNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new CombinationDataset(null!));
        Assert.ThrowsExactly<ArgumentException>(() => new CombinationDataset([null!]));
    }
}
