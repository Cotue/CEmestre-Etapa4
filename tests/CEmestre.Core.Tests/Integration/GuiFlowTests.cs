using CEmestre.Core.Application;
using CEmestre.Core.Domain;
using CEmestre.Core.IO;
using CEmestre.Core.Ordering;
using CEmestre.Core.Presentation;

namespace CEmestre.Core.Tests.Integration;

// Integración de los componentes que consume MainForm; no ejecuta WinForms.
[TestClass]
public sealed class GuiFlowTests
{
    private static string Fixture(string category, string name) =>
        Path.Combine(AppContext.BaseDirectory, "fixtures", category, name);

    private static IOrderingCriterion[] Criteria() =>
    [
        new FewerDaysCriterion(), new FewerGapsCriterion(),
        new EarlierAverageStartCriterion(), new ShorterLongestDayCriterion()
    ];

    [TestMethod]
    [DataRow("salida.json", "synthetic", "evaluacion_prolog_fixture_provisional.json", 5, 2)]
    [DataRow("salida.json", "real", "evaluacion_ic.json", 48, 28)]
    [DataRow("salida_ie.json", "real", "evaluacion_ie.json", 248, 162)]
    public void LoadExploreReorderAndProjectEveryCombination(string catalogName, string category,
        string evaluationName, int count, int accepted)
    {
        ICombinationSource source = new JsonFilesCombinationAdapter();
        var criteria = Criteria();
        var session = new ExplorerSession(criteria[0]);
        CombinationDataset dataset = source.Load(Fixture("real", catalogName), Fixture(category, evaluationName));
        session.Replace(dataset);
        Assert.HasCount(count, dataset.Combinations);
        Assert.AreEqual(accepted, dataset.Combinations.Count(c => c.IsAccepted));
        var original = dataset.Combinations.ToArray();
        var rejected = original.First(c => !c.IsAccepted);
        session.Select(rejected.Ordinal);
        foreach (IOrderingCriterion criterion in criteria)
        {
            session.ChangeCriterion(criterion);
            Assert.AreSame(rejected, session.SelectedCombination);
            Assert.AreSame(dataset, session.Dataset);
            Assert.HasCount(count, session.OrderedCombinations);
            CollectionAssert.AreEquivalent(original.Select(c => c.Ordinal).ToArray(),
                session.OrderedCombinations.Select(c => c.Ordinal).ToArray());
            foreach (Combination actual in session.OrderedCombinations)
                Assert.AreSame(original[actual.Ordinal - 1], actual);
        }
        // La selección de filas, incluso rechazadas, no cambia el orden ni el resultado.
        var order = session.OrderedCombinations.ToArray();
        foreach (Combination combination in order)
        {
            session.Select(combination.Ordinal);
            Assert.AreSame(combination, session.SelectedCombination);
            AssertProjection(combination);
            if (combination.Reason is not null)
                Assert.AreEqual(ExpectedReason(combination.Reason), ReasonFormatter.Format(combination.Reason));
        }
        CollectionAssert.AreEqual(order, session.OrderedCombinations.ToArray());
        CollectionAssert.AreEqual(original, dataset.Combinations.ToArray());
    }

    [TestMethod]
    public void SyntheticFixtureHasExactKnownScheduleAndRejectionTexts()
    {
        ICombinationSource source = new JsonFilesCombinationAdapter();
        var session = new ExplorerSession(Criteria()[0]);
        session.Replace(source.Load(Fixture("real", "salida.json"),
            Fixture("synthetic", "evaluacion_prolog_fixture_provisional.json")));
        session.Select(2);
        Combination selected = session.SelectedCombination!;
        Assert.IsFalse(selected.IsAccepted);
        Assert.AreEqual(3, selected.TotalCredits);
        Assert.AreEqual("No cumple el balance de la carrera computadores.", ReasonFormatter.Format(selected.Reason!));
        var blocks = WeeklyScheduleProjector.Project(selected);
        Assert.HasCount(2, blocks);
        CollectionAssert.AreEqual(new[]
        {
            (WeekDay.Tuesday, 450, 560, "CE1101", "introducción a la programación", 1),
            (WeekDay.Thursday, 450, 560, "CE1101", "introducción a la programación", 1)
        }, blocks.Select(b => (b.Day, b.StartMinute, b.EndMinute, b.CourseCode, b.CourseName, b.GroupNumber)).ToArray());
        session.Select(3);
        Assert.AreEqual("No cumple el límite del área computadores.", ReasonFormatter.Format(session.SelectedCombination!.Reason!));
        session.Select(4);
        Assert.AreEqual("Cursos incompatibles: CE1101 y MA1403.", ReasonFormatter.Format(session.SelectedCombination!.Reason!));
        session.Select(5);
        Assert.HasCount(0, WeeklyScheduleProjector.Project(session.SelectedCombination!));
    }

    [TestMethod]
    [DataRow("gui_vacio.json", 0, 0)]
    [DataRow("gui_combinacion_vacia.json", 1, 1)]
    [DataRow("gui_todas_rechazadas.json", 3, 0)]
    public void EmptyAndRejectedDatasetsRemainDistinct(string evaluation, int count, int accepted)
    {
        ICombinationSource source = new JsonFilesCombinationAdapter();
        var session = new ExplorerSession(Criteria()[0]);
        Assert.IsNull(session.Dataset);
        session.Replace(source.Load(Fixture("real", "salida.json"), Fixture("synthetic", evaluation)));
        Assert.IsNotNull(session.Dataset);
        Assert.HasCount(count, session.OrderedCombinations);
        Assert.AreEqual(accepted, session.OrderedCombinations.Count(c => c.IsAccepted));
        if (count == 0)
            Assert.IsNull(session.SelectedCombination);
        else
        {
            foreach (Combination c in session.OrderedCombinations)
            {
                session.Select(c.Ordinal);
                Assert.AreSame(c, session.SelectedCombination);
                AssertProjection(c);
                if (accepted == 0)
                {
                    Assert.IsFalse(c.IsAccepted);
                    Assert.IsNotNull(c.Reason);
                }
                else
                    Assert.HasCount(0, WeeklyScheduleProjector.Project(c));
            }
        }
    }

    [TestMethod]
    [DataRow("gui_json_invalido.txt", DataLoadException.JsonSyntax)]
    [DataRow("gui_referencia_incompatible.json", DataLoadException.Reference)]
    [DataRow("gui_archivo_inexistente.json", DataLoadException.InputIo)]
    public void FailureThenClearAndRetryUsesFreshDataset(string badFile, string expectedCode)
    {
        ICombinationSource source = new JsonFilesCombinationAdapter();
        var criteria = Criteria();
        var session = new ExplorerSession(criteria[0]);
        string catalog = Fixture("real", "salida.json");
        string good = Fixture("synthetic", "evaluacion_prolog_fixture_provisional.json");
        session.Replace(source.Load(catalog, good));
        session.ChangeCriterion(criteria[1]);
        session.Select(2);
        var previous = session.Dataset;
        string bad = Fixture("synthetic", badFile);
        // Simula explícitamente la política de error del cliente; no prueba sus eventos.
        var ex = Assert.ThrowsExactly<DataLoadException>(() => session.Replace(source.Load(catalog, bad)));
        Assert.AreEqual(expectedCode, ex.Code);
        Assert.AreEqual(bad, ex.FilePath);
        Assert.AreSame(previous, session.Dataset);
        session.Clear();
        Assert.IsNull(session.Dataset);
        Assert.IsNull(session.SelectedCombination);
        Assert.HasCount(0, session.OrderedCombinations);
        Assert.AreSame(criteria[1], session.CurrentCriterion);
        session.Replace(source.Load(catalog, good));
        Assert.AreNotSame(previous, session.Dataset);
        Assert.HasCount(5, session.OrderedCombinations);
        Assert.AreSame(session.OrderedCombinations[0], session.SelectedCombination);
        Assert.AreSame(criteria[1], session.CurrentCriterion);
        AssertProjection(session.SelectedCombination!);
    }

    private static void AssertProjection(Combination c)
    {
        var expected = c.Selections.SelectMany(s => s.Group.Blocks.Select(b =>
            (b.Day, b.StartMinute, b.EndMinute, s.Course.Code, s.Course.Name, s.Group.Number)))
            .OrderBy(b => b.Day).ThenBy(b => b.StartMinute).ThenBy(b => b.EndMinute).ToArray();
        var actual = WeeklyScheduleProjector.Project(c).Select(b =>
            (b.Day, b.StartMinute, b.EndMinute, b.CourseCode, b.CourseName, b.GroupNumber)).ToArray();
        CollectionAssert.AreEqual(expected, actual, $"Proyección de combinación {c.Ordinal}");
    }

    private static string ExpectedReason(RejectionReason reason) => reason.Kind switch
    {
        RejectionKind.CareerBalance => $"No cumple el balance de la carrera {reason.Career}.",
        RejectionKind.AreaLimit => $"No cumple el límite del área {reason.Area}.",
        RejectionKind.Incompatibility => $"Cursos incompatibles: {reason.CourseA} y {reason.CourseB}.",
        _ => throw new InvalidOperationException("Razón no reconocida.")
    };
}
