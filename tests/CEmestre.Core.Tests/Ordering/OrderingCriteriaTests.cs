using CEmestre.Core.Domain;
using CEmestre.Core.IO;
using CEmestre.Core.Ordering;

namespace CEmestre.Core.Tests.Ordering;

[TestClass]
public sealed class OrderingCriteriaTests
{
    private readonly FewerDaysCriterion _days = new();
    private readonly FewerGapsCriterion _gaps = new();
    private readonly EarlierAverageStartCriterion _avgStart = new();
    private readonly ShorterLongestDayCriterion _longestDay = new();

    private static Combination BuildSingleCourseCombination(int ordinal, params ScheduleBlock[] blocks)
    {
        var group = new CourseGroup(1, blocks);
        var course = new Course("CE1101", "intro", 3, "computadores", "computadores", [group]);
        return new Combination(ordinal, [new CourseSelection(course, group)], 3, true, null);
    }

    private static Combination BuildExampleA() => BuildSingleCourseCombination(
        1,
        new ScheduleBlock(WeekDay.Monday, 540, 600),
        new ScheduleBlock(WeekDay.Monday, 720, 780),
        new ScheduleBlock(WeekDay.Tuesday, 540, 600));

    private static Combination BuildExampleB() => BuildSingleCourseCombination(
        2,
        new ScheduleBlock(WeekDay.Monday, 540, 660));

    private static Combination BuildExampleC() => BuildSingleCourseCombination(
        3,
        new ScheduleBlock(WeekDay.Monday, 420, 480),
        new ScheduleBlock(WeekDay.Tuesday, 480, 540),
        new ScheduleBlock(WeekDay.Wednesday, 480, 540));

    private static Combination BuildExampleD() => new(4, [], 0, true, null);

    [TestMethod]
    public void MetadatosDeLosCuatroCriteriosCoincidenConContrato()
    {
        IOrderingCriterion[] criteria = [_days, _gaps, _avgStart, _longestDay];

        Assert.AreEqual("days", criteria[0].Id);
        Assert.AreEqual("Menos dias", criteria[0].Label);

        Assert.AreEqual("gaps", criteria[1].Id);
        Assert.AreEqual("Menos huecos", criteria[1].Label);

        Assert.AreEqual("average-start", criteria[2].Id);
        Assert.AreEqual("Inicio promedio mas temprano", criteria[2].Label);

        Assert.AreEqual("longest-day", criteria[3].Id);
        Assert.AreEqual("Menor jornada maxima", criteria[3].Label);
    }

    [TestMethod]
    public void EjemplosADCalculanScoresYOrdenesEsperados()
    {
        Combination a = BuildExampleA();
        Combination b = BuildExampleB();
        Combination c = BuildExampleC();
        Combination d = BuildExampleD();

        Assert.AreEqual(2m, _days.Score(a));
        Assert.AreEqual(120m, _gaps.Score(a));
        Assert.AreEqual(540m, _avgStart.Score(a));
        Assert.AreEqual(240m, _longestDay.Score(a));

        Assert.AreEqual(1m, _days.Score(b));
        Assert.AreEqual(0m, _gaps.Score(b));
        Assert.AreEqual(540m, _avgStart.Score(b));
        Assert.AreEqual(120m, _longestDay.Score(b));

        Assert.AreEqual(3m, _days.Score(c));
        Assert.AreEqual(0m, _gaps.Score(c));
        Assert.AreEqual(460m, _avgStart.Score(c));
        Assert.AreEqual(60m, _longestDay.Score(c));

        Assert.AreEqual(0m, _days.Score(d));
        Assert.AreEqual(0m, _gaps.Score(d));
        Assert.IsNull(_avgStart.Score(d));
        Assert.AreEqual(0m, _longestDay.Score(d));

        Combination[] input = [a, b, c, d];
        CollectionAssert.AreEqual(new[] { 2, 1, 3, 4 }, CombinationSorter.Sort(input, _days).Select(x => x.Ordinal).ToArray());
        CollectionAssert.AreEqual(new[] { 2, 3, 1, 4 }, CombinationSorter.Sort(input, _gaps).Select(x => x.Ordinal).ToArray());
        CollectionAssert.AreEqual(new[] { 3, 1, 2, 4 }, CombinationSorter.Sort(input, _avgStart).Select(x => x.Ordinal).ToArray());
        CollectionAssert.AreEqual(new[] { 3, 2, 1, 4 }, CombinationSorter.Sort(input, _longestDay).Select(x => x.Ordinal).ToArray());
    }

    [TestMethod]
    public void HuecosCalculaSeparacionAdyacenciaContenidosYDiasDistintos()
    {
        Combination gap10 = BuildSingleCourseCombination(1,
            new ScheduleBlock(WeekDay.Monday, 450, 500),
            new ScheduleBlock(WeekDay.Monday, 510, 560));

        Combination contiguous = BuildSingleCourseCombination(2,
            new ScheduleBlock(WeekDay.Monday, 450, 500),
            new ScheduleBlock(WeekDay.Monday, 500, 560));

        Combination contained = BuildSingleCourseCombination(3,
            new ScheduleBlock(WeekDay.Monday, 450, 600),
            new ScheduleBlock(WeekDay.Monday, 480, 540));

        Combination acrossDays = BuildSingleCourseCombination(4,
            new ScheduleBlock(WeekDay.Monday, 450, 500),
            new ScheduleBlock(WeekDay.Wednesday, 700, 760));

        Assert.AreEqual(10m, _gaps.Score(gap10));
        Assert.AreEqual(0m, _gaps.Score(contiguous));
        Assert.AreEqual(0m, _gaps.Score(contained));
        Assert.AreEqual(0m, _gaps.Score(acrossDays));
    }

    [TestMethod]
    public void SabadoCuentaComoDiaOcupado()
    {
        Combination saturdayComb = BuildSingleCourseCombination(1,
            new ScheduleBlock(WeekDay.Saturday, 480, 600));

        Assert.AreEqual(1m, _days.Score(saturdayComb));
        Assert.AreEqual(480m, _avgStart.Score(saturdayComb));
        Assert.AreEqual(120m, _longestDay.Score(saturdayComb));
    }

    [TestMethod]
    public void SorterConservaAceptadasRechazadasYNoMutaEntrada()
    {
        var g1 = new CourseGroup(1, [new ScheduleBlock(WeekDay.Monday, 450, 560)]);
        var g2 = new CourseGroup(2, [new ScheduleBlock(WeekDay.Monday, 450, 560), new ScheduleBlock(WeekDay.Tuesday, 450, 560)]);
        var course = new Course("CE1101", "intro", 3, "computadores", "computadores", [g1, g2]);

        var reason = RejectionReason.ForCareerBalance("computadores");
        var rejected = new Combination(1, [new CourseSelection(course, g2)], 3, false, reason);
        var accepted = new Combination(2, [new CourseSelection(course, g1)], 3, true, null);

        var original = new List<Combination> { rejected, accepted };
        IReadOnlyList<Combination> sorted = CombinationSorter.Sort(original, _days);

        Assert.AreEqual(1, original[0].Ordinal);
        Assert.AreEqual(2, original[1].Ordinal);

        Assert.AreEqual(2, sorted[0].Ordinal);
        Assert.IsTrue(sorted[0].IsAccepted);
        Assert.IsNull(sorted[0].Reason);

        Assert.AreEqual(1, sorted[1].Ordinal);
        Assert.IsFalse(sorted[1].IsAccepted);
        Assert.AreSame(reason, sorted[1].Reason);
    }

    [TestMethod]
    public void OraculoDeFixtureProvisionalCoincideConTablaDeContrato()
    {
        string catalogPath = Path.Combine(AppContext.BaseDirectory, "fixtures", "real", "salida.json");
        IReadOnlyList<Course> courses = new CatalogJsonReader().Read(catalogPath);
        Dictionary<(string Code, int Group), (Course Course, CourseGroup Group)> index = courses
            .SelectMany(c => c.Groups.Select(g => (c, g)))
            .ToDictionary(x => (x.c.Code, x.g.Number));

        CourseSelection Sel(string code, int groupNumber)
        {
            (Course c, CourseGroup g) = index[(code, groupNumber)];
            return new CourseSelection(c, g);
        }

        Combination[] combinations =
        [
            new(1, [Sel("CE1101", 1), Sel("MA1403", 4)], 7, true, null),
            new(2, [Sel("CE1101", 1)], 3, false, RejectionReason.ForCareerBalance("computadores")),
            new(3, [Sel("CE1101", 1), Sel("CE1104", 2)], 6, false, RejectionReason.ForAreaLimit("computadores")),
            new(4, [Sel("CE1101", 3), Sel("MA1403", 4)], 7, false, RejectionReason.ForIncompatibility("CE1101", "MA1403")),
            new(5, [], 0, true, null)
        ];

        CollectionAssert.AreEqual(new decimal[] { 2m, 2m, 2m, 4m, 0m }, combinations.Select(c => _days.Score(c)!.Value).ToArray());
        CollectionAssert.AreEqual(new decimal[] { 800m, 0m, 20m, 0m, 0m }, combinations.Select(c => _gaps.Score(c)!.Value).ToArray());
        CollectionAssert.AreEqual(new decimal?[] { 450m, 450m, 450m, 705m, null }, combinations.Select(c => _avgStart.Score(c)).ToArray());
        CollectionAssert.AreEqual(new decimal[] { 620m, 110m, 230m, 110m, 0m }, combinations.Select(c => _longestDay.Score(c)!.Value).ToArray());

        CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, CombinationSorter.Sort(combinations, _days).Select(x => x.Ordinal).ToArray());
        CollectionAssert.AreEqual(new[] { 2, 4, 3, 1, 5 }, CombinationSorter.Sort(combinations, _gaps).Select(x => x.Ordinal).ToArray());
        CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, CombinationSorter.Sort(combinations, _avgStart).Select(x => x.Ordinal).ToArray());
        CollectionAssert.AreEqual(new[] { 2, 4, 3, 1, 5 }, CombinationSorter.Sort(combinations, _longestDay).Select(x => x.Ordinal).ToArray());
    }
}