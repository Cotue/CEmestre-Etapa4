using CEmestre.Core.Application;
using CEmestre.Core.Domain;
using CEmestre.Core.Ordering;

namespace CEmestre.Core.Tests.Application;

[TestClass]
public sealed class ExplorerSessionTests
{
    private readonly FewerDaysCriterion _days = new();
    private readonly FewerGapsCriterion _gaps = new();

    private static (Combination C1, Combination C2, Combination C3) BuildSampleCombinations()
    {
        // C1: 2 días, 120 min hueco
        var g1 = new CourseGroup(1, [
            new ScheduleBlock(WeekDay.Monday, 540, 600),
            new ScheduleBlock(WeekDay.Monday, 720, 780),
            new ScheduleBlock(WeekDay.Tuesday, 540, 600)
        ]);
        // C2: 1 día, 0 min hueco
        var g2 = new CourseGroup(2, [
            new ScheduleBlock(WeekDay.Monday, 540, 660)
        ]);
        // C3 (rechazada): 3 días, 0 min hueco
        var g3 = new CourseGroup(3, [
            new ScheduleBlock(WeekDay.Monday, 420, 480),
            new ScheduleBlock(WeekDay.Tuesday, 480, 540),
            new ScheduleBlock(WeekDay.Wednesday, 480, 540)
        ]);

        var course = new Course("CE1101", "intro", 3, "computadores", "computadores", [g1, g2, g3]);

        var c1 = new Combination(1, [new CourseSelection(course, g1)], 3, true, null);
        var c2 = new Combination(2, [new CourseSelection(course, g2)], 3, true, null);
        var c3 = new Combination(3, [new CourseSelection(course, g3)], 3, false, RejectionReason.ForCareerBalance("computadores"));

        return (c1, c2, c3);
    }

    [TestMethod]
    public void ConstructorRechazaCriterioNullYDefineEstadoInicial()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new ExplorerSession(null!));

        var session = new ExplorerSession(_days);

        Assert.IsNull(session.Dataset);
        Assert.AreSame(_days, session.CurrentCriterion);
        Assert.IsEmpty(session.OrderedCombinations);
        Assert.IsNull(session.SelectedCombination);
    }

    [TestMethod]
    public void ReplaceOrdenaYSeleccionaLaPrimera()
    {
        var (c1, c2, c3) = BuildSampleCombinations();
        var dataset = new CombinationDataset([c1, c2, c3]);
        var session = new ExplorerSession(_days);

        session.Replace(dataset);

        Assert.AreSame(dataset, session.Dataset);
        CollectionAssert.AreEqual(new[] { 2, 1, 3 }, session.OrderedCombinations.Select(c => c.Ordinal).ToArray());
        Assert.AreSame(c2, session.SelectedCombination);
    }

    [TestMethod]
    public void ReplaceConDatasetVacioDejaSeleccionNull()
    {
        var (c1, _, _) = BuildSampleCombinations();
        var session = new ExplorerSession(_days);
        session.Replace(new CombinationDataset([c1]));

        var emptyDataset = new CombinationDataset([]);
        session.Replace(emptyDataset);

        Assert.AreSame(emptyDataset, session.Dataset);
        Assert.IsEmpty(session.OrderedCombinations);
        Assert.IsNull(session.SelectedCombination);
    }

    [TestMethod]
    public void ChangeCriterionReordenaSinMutarDatasetYConservaOrdinalSeleccionado()
    {
        var (c1, c2, c3) = BuildSampleCombinations();
        var dataset = new CombinationDataset([c1, c2, c3]);
        var session = new ExplorerSession(_days);

        session.Replace(dataset);
        session.Select(1);
        Assert.AreSame(c1, session.SelectedCombination);

        session.ChangeCriterion(_gaps);

        Assert.AreSame(_gaps, session.CurrentCriterion);
        CollectionAssert.AreEqual(new[] { 2, 3, 1 }, session.OrderedCombinations.Select(c => c.Ordinal).ToArray());
        Assert.AreSame(c1, session.SelectedCombination);
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, dataset.Combinations.Select(c => c.Ordinal).ToArray());
    }

    [TestMethod]
    public void ChangeCriterionSinDatasetSoloActualizaElCriterio()
    {
        var session = new ExplorerSession(_days);

        session.ChangeCriterion(_gaps);

        Assert.AreSame(_gaps, session.CurrentCriterion);
        Assert.IsNull(session.Dataset);
        Assert.IsEmpty(session.OrderedCombinations);
        Assert.IsNull(session.SelectedCombination);
    }

    [TestMethod]
    public void SelectPermiteRechazadasYLanzaSiOrdinalNoExiste()
    {
        var (c1, c2, c3) = BuildSampleCombinations();
        var session = new ExplorerSession(_days);
        session.Replace(new CombinationDataset([c1, c2, c3]));

        session.Select(3);

        Assert.AreSame(c3, session.SelectedCombination);
        Assert.IsFalse(session.SelectedCombination!.IsAccepted);
        Assert.ThrowsExactly<ArgumentException>(() => session.Select(999));
    }

    [TestMethod]
    public void RecargarConOtroDatasetReseteaSeleccionALaPrimera()
    {
        var (c1, c2, c3) = BuildSampleCombinations();
        var session = new ExplorerSession(_days);

        session.Replace(new CombinationDataset([c1, c2, c3]));
        session.Select(1);
        Assert.AreSame(c1, session.SelectedCombination);

        session.Replace(new CombinationDataset([c1, c3]));

        CollectionAssert.AreEqual(new[] { 1, 3 }, session.OrderedCombinations.Select(c => c.Ordinal).ToArray());
        Assert.AreSame(c1, session.SelectedCombination);

        session.Replace(new CombinationDataset([c3]));
        Assert.AreSame(c3, session.SelectedCombination);
    }

    [TestMethod]
    public void ClearLimpiaDatosYSeleccionConservandoCriterio()
    {
        var (c1, c2, _) = BuildSampleCombinations();
        var session = new ExplorerSession(_gaps);
        session.Replace(new CombinationDataset([c1, c2]));

        session.Clear();

        Assert.IsNull(session.Dataset);
        Assert.IsEmpty(session.OrderedCombinations);
        Assert.IsNull(session.SelectedCombination);
        Assert.AreSame(_gaps, session.CurrentCriterion);
    }
}