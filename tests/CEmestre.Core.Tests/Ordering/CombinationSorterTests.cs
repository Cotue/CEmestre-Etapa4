using CEmestre.Core.Domain;
using CEmestre.Core.Ordering;

namespace CEmestre.Core.Tests.Ordering;

/// <summary>Estrategia de prueba: score por función y conteo de llamadas.</summary>
internal sealed class DelegateCriterion(string id, Func<Combination, decimal?> score) : IOrderingCriterion
{
    public int Calls { get; private set; }
    public string Id => id;
    public string Label => id;
    public decimal? Score(Combination combination)
    {
        Calls++;
        return score(combination);
    }
}

[TestClass]
public sealed class CombinationSorterTests
{
    private static readonly CourseGroup G1 = new(1, [new ScheduleBlock(WeekDay.Monday, 450, 560)]);
    private static readonly Course Ce1101 = new("CE1101", "introducción a la programación", 3, "computadores", "computadores", [G1]);

    /// <summary>Combinación no vacía; el total sirve como dato para las estrategias de prueba.</summary>
    private static Combination C(int ordinal, int total) =>
        new(ordinal, [new CourseSelection(Ce1101, G1)], total, true, null);

    private static Combination Empty(int ordinal) => new(ordinal, [], 0, true, null);

    private static int[] Ordinals(IReadOnlyList<Combination> list) => list.Select(c => c.Ordinal).ToArray();

    private static readonly DelegateCriterion ByTotal = new("total", c => c.TotalCredits);

    [TestMethod]
    public void OrdenaPorScoreAscendente()
    {
        var sorted = CombinationSorter.Sort([C(1, 9), C(2, 3), C(3, 6)], ByTotal);
        CollectionAssert.AreEqual(new[] { 2, 3, 1 }, Ordinals(sorted));
    }

    [TestMethod]
    public void EmpateSeResuelvePorOrdinal()
    {
        var sorted = CombinationSorter.Sort([C(3, 5), C(1, 5), C(2, 5)], ByTotal);
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, Ordinals(sorted));
    }

    [TestMethod]
    public void VaciasSiempreAlFinalAunqueTenganMejorScore()
    {
        // La vacía tiene total 0 (el menor), pero debe quedar última.
        var sorted = CombinationSorter.Sort([Empty(1), C(2, 7), C(3, 4)], ByTotal);
        CollectionAssert.AreEqual(new[] { 3, 2, 1 }, Ordinals(sorted));
    }

    [TestMethod]
    public void NullDespuesDeNumerosYVaciasDespuesDeNull()
    {
        var criterion = new DelegateCriterion("null-si-par", c => c.Ordinal % 2 == 0 ? null : c.TotalCredits);

        var sorted = CombinationSorter.Sort([Empty(5), C(4, 1), C(3, 8), C(2, 1), C(1, 2)], criterion);

        // Números: 1 (2) y 3 (8); null: 2 y 4 por ordinal; vacía: 5.
        CollectionAssert.AreEqual(new[] { 1, 3, 2, 4, 5 }, Ordinals(sorted));
    }

    [TestMethod]
    public void CalculaScoreUnaVezPorElemento()
    {
        var criterion = new DelegateCriterion("contador", c => c.TotalCredits);
        Combination[] items = [C(1, 5), C(2, 1), C(3, 4), C(4, 2), C(5, 3), Empty(6)];

        CombinationSorter.Sort(items, criterion);

        Assert.AreEqual(items.Length, criterion.Calls);
    }

    [TestMethod]
    public void NoModificaLaEntradaYDevuelveListaDeSoloLectura()
    {
        var original = new List<Combination> { C(1, 9), C(2, 3), C(3, 6) };

        var sorted = CombinationSorter.Sort(original, ByTotal);

        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, Ordinals(original));
        Assert.AreNotSame(original, sorted);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<Combination>)sorted).Add(C(9, 1)));
    }

    [TestMethod]
    public void CriteriosDistintosSustituyenSinCambiarElSorter()
    {
        Combination[] items = [C(1, 9), C(2, 3), C(3, 6)];
        var ascending = new DelegateCriterion("asc", c => c.TotalCredits);
        var descending = new DelegateCriterion("desc", c => -c.TotalCredits);

        IOrderingCriterion[] criteria = [ascending, descending];
        var results = criteria.Select(cr => Ordinals(CombinationSorter.Sort(items, cr))).ToArray();

        CollectionAssert.AreEqual(new[] { 2, 3, 1 }, results[0]);
        CollectionAssert.AreEqual(new[] { 1, 3, 2 }, results[1]);
    }

    [TestMethod]
    public void ListaVaciaDevuelveListaVacia()
    {
        Assert.IsEmpty(CombinationSorter.Sort([], ByTotal));
    }

    [TestMethod]
    public void RechazaArgumentosNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => CombinationSorter.Sort(null!, ByTotal));
        Assert.ThrowsExactly<ArgumentNullException>(() => CombinationSorter.Sort([C(1, 1)], null!));
        Assert.ThrowsExactly<ArgumentException>(() => CombinationSorter.Sort([null!], ByTotal));
    }
}
