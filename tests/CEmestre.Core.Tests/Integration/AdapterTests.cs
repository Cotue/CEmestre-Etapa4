using System.Globalization;
using System.Text.Json;
using CEmestre.Core.Domain;
using CEmestre.Core.IO;

namespace CEmestre.Core.Tests.Integration;

[TestClass]
public sealed class AdapterTests
{
    private static string Fixture(string category, string fileName) =>
        Path.Combine(AppContext.BaseDirectory, "fixtures", category, fileName);

    [TestMethod]
    [DataRow("salida.json", "synthetic", "evaluacion_prolog_fixture_provisional.json", 5, 7, 2)]
    [DataRow("salida.json", "real", "evaluacion_ic.json", 48, 240, 28)]
    [DataRow("salida_ie.json", "real", "evaluacion_ie.json", 248, 1324, 162)]
    public void LoadsFixturesAndPreservesEverySelection(string catalogName, string category,
        string evaluationName, int combinationCount, int selectionCount, int acceptedCount)
    {
        string catalogPath = Fixture("real", catalogName);
        string evaluationPath = Fixture(category, evaluationName);
        ICombinationSource source = new JsonFilesCombinationAdapter();
        CombinationDataset dataset = source.Load(catalogPath, evaluationPath);

        // Oráculo independiente: comparar contra los JSON originales, no contra los lectores.
        using JsonDocument catalog = JsonDocument.Parse(File.ReadAllText(catalogPath));
        using JsonDocument evaluation = JsonDocument.Parse(File.ReadAllText(evaluationPath));
        var expectedCourses = catalog.RootElement.GetProperty("cursos").EnumerateArray()
            .ToDictionary(c => c.GetProperty("codigo").GetString()!, StringComparer.Ordinal);
        JsonElement expectedRows = evaluation.RootElement.GetProperty("combinaciones");
        var seenCourses = new Dictionary<string, Course>(StringComparer.Ordinal);
        var seenGroups = new Dictionary<(string, int), CourseGroup>();

        Assert.HasCount(combinationCount, dataset.Combinations);
        Assert.HasCount(expectedRows.GetArrayLength(), dataset.Combinations);
        Assert.AreEqual(selectionCount, dataset.Combinations.Sum(c => c.Selections.Count));
        Assert.AreEqual(acceptedCount, dataset.Combinations.Count(c => c.IsAccepted));

        for (int i = 0; i < expectedRows.GetArrayLength(); i++)
        {
            JsonElement expected = expectedRows[i];
            Combination actual = dataset.Combinations[i];
            Assert.AreEqual(i + 1, actual.Ordinal);
            Assert.AreEqual(expected.GetProperty("creditosTotales").GetInt32(), actual.TotalCredits);
            Assert.AreEqual(expected.GetProperty("cumple").GetBoolean(), actual.IsAccepted);
            AssertReason(expected.GetProperty("razon"), actual.Reason);
            JsonElement selections = expected.GetProperty("selecciones");
            Assert.HasCount(selections.GetArrayLength(), actual.Selections);

            for (int j = 0; j < selections.GetArrayLength(); j++)
            {
                JsonElement selection = selections[j];
                CourseSelection resolved = actual.Selections[j];
                string code = selection.GetProperty("curso").GetString()!;
                int groupNumber = selection.GetProperty("grupo").GetInt32();
                Course course = resolved.Course;
                CourseGroup group = resolved.Group;
                Assert.AreEqual(code, course.Code);
                Assert.AreEqual(groupNumber, group.Number);
                Assert.AreEqual(selection.GetProperty("creditos").GetInt32(), resolved.Credits);
                Assert.AreEqual(selection.GetProperty("carrera").GetString(), resolved.Career);
                Assert.AreEqual(selection.GetProperty("area").GetString(), resolved.Area);

                JsonElement original = expectedCourses[code];
                Assert.AreEqual(original.GetProperty("nombre").GetString(), course.Name);
                Assert.AreEqual(original.GetProperty("creditos").GetInt32(), course.Credits);
                Assert.AreEqual(original.GetProperty("carrera").GetString(), course.Career);
                Assert.AreEqual(original.GetProperty("area").GetString(), course.Area);
                Assert.AreSame(course.Groups.Single(g => g.Number == groupNumber), group);

                JsonElement originalGroup = original.GetProperty("grupos").EnumerateArray()
                    .Single(g => g.GetProperty("numero").GetInt32() == groupNumber);
                AssertBlocks(originalGroup.GetProperty("horarios"), group);

                if (seenCourses.TryGetValue(code, out Course? previousCourse))
                    Assert.AreSame(previousCourse, course);
                else
                    seenCourses.Add(code, course);
                if (seenGroups.TryGetValue((code, groupNumber), out CourseGroup? previousGroup))
                    Assert.AreSame(previousGroup, group);
                else
                    seenGroups.Add((code, groupNumber), group);
            }
        }
    }

    [TestMethod]
    public void CompositeKeySeparatesCoursesAndSharesInstancesWithoutFilteringDuplicates()
    {
        // A y B comparten número de grupo; A tiene otro grupo y créditos cero.
        string catalog = Catalog(CourseData("A", 0, GroupData(1), GroupData(2)),
            CourseData("B", 2, GroupData(1)));
        object row = Row(2, true, null, Selection("B", 1, 2), Selection("A", 1, 0), Selection("A", 1, 0));
        WithFiles(catalog, Evaluation(row, row, Row(0, true, null, Selection("A", 2, 0))), (c, e) =>
        {
            ICombinationSource source = new JsonFilesCombinationAdapter();
            var result = source.Load(c, e).Combinations;
            Assert.HasCount(3, result);
            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, result.Select(r => r.Ordinal).ToArray());
            Assert.AreNotSame(result[0], result[1]);
            Assert.HasCount(3, result[0].Selections);
            Assert.HasCount(3, result[1].Selections);
            for (int i = 0; i < 2; i++)
            {
                CollectionAssert.AreEqual(new[] { "B", "A", "A" },
                    result[i].Selections.Select(s => s.Course.Code).ToArray());
                Assert.AreEqual(2, result[i].TotalCredits);
                Assert.IsTrue(result[i].IsAccepted);
                Assert.IsNull(result[i].Reason);
            }
            CourseSelection a = result[0].Selections[1];
            CourseSelection b = result[0].Selections[0];
            Assert.AreNotSame(a.Course, b.Course);
            Assert.AreNotSame(a.Group, b.Group);
            Assert.AreSame(a.Course, result[0].Selections[2].Course);
            Assert.AreSame(a.Group, result[0].Selections[2].Group);
            Assert.AreSame(a.Course, result[1].Selections[1].Course);
            Assert.AreSame(a.Group, result[1].Selections[1].Group);
            Assert.AreSame(b.Group, result[1].Selections[0].Group);
            Assert.AreSame(a.Course, result[2].Selections[0].Course);
            Assert.AreNotSame(a.Group, result[2].Selections[0].Group);
            Assert.AreEqual(2, result[2].Selections[0].Group.Number);
        });
    }

    [TestMethod]
    public void EmptyDatasetAndEmptyCombinationsAreValid()
    {
        WithFiles(Catalog(), Evaluation(), (c, e) =>
        {
            ICombinationSource source = new JsonFilesCombinationAdapter();
            Assert.HasCount(0, source.Load(c, e).Combinations);
            File.WriteAllText(e, Evaluation(Row(0, true, null),
                Row(0, false, new { codigo = "LIMITE_AREA", area = "sin_regla_local" })));
            var rows = source.Load(c, e).Combinations;
            Assert.HasCount(2, rows);
            Assert.HasCount(0, rows[0].Selections);
            Assert.HasCount(0, rows[1].Selections);
            Assert.AreEqual(1, rows[0].Ordinal);
            Assert.AreEqual(2, rows[1].Ordinal);
            Assert.AreEqual(0, rows[0].TotalCredits);
            Assert.AreEqual(0, rows[1].TotalCredits);
            Assert.IsTrue(rows[0].IsAccepted);
            Assert.IsNull(rows[0].Reason);
            Assert.IsFalse(rows[1].IsAccepted);
            Assert.AreEqual("sin_regla_local", rows[1].Reason?.Area);
        });
    }

    [TestMethod]
    public void EmptyUnselectedGroupIsAllowedAndExactTextAndTimesArePreserved()
    {
        object course = CourseData(" A ", 0, " Carrera ", "Área_Ñ", " Nombre á ",
            GroupData(1, false), GroupData(2, true));
        WithFiles(Catalog(course), Evaluation(Row(0, true, null,
            Selection(" A ", 2, 0, " Carrera ", "Área_Ñ"))), (c, e) =>
        {
            ICombinationSource source = new JsonFilesCombinationAdapter();
            CourseSelection s = source.Load(c, e).Combinations.Single().Selections.Single();
            Assert.AreEqual(" A ", s.Course.Code);
            Assert.AreEqual(" Nombre á ", s.Course.Name);
            Assert.AreEqual(" Carrera ", s.Career);
            Assert.AreEqual("Área_Ñ", s.Area);
            Assert.AreEqual(0, s.Credits);
            Assert.HasCount(0, s.Course.Groups[0].Blocks);
            ScheduleBlock block = s.Group.Blocks.Single();
            Assert.AreEqual(WeekDay.Saturday, block.Day);
            Assert.AreEqual(30, block.StartMinute);
            Assert.AreEqual(140, block.EndMinute);
        });
    }

    [TestMethod]
    public void OverlappingSchedulesAndAcademicVerdictsAreNotReevaluated()
    {
        string catalog = Catalog(CourseData("A", 3, GroupData(1)), CourseData("B", 2, GroupData(1)));
        WithFiles(catalog, Evaluation(
            Row(5, true, null, Selection("A", 1, 3), Selection("B", 1, 2)),
            Row(3, false, new { codigo = "INCOMPATIBILIDAD", cursoA = "Z", cursoB = "Y" }, Selection("A", 1, 3))), (c, e) =>
        {
            ICombinationSource source = new JsonFilesCombinationAdapter();
            var rows = source.Load(c, e).Combinations;
            Assert.HasCount(2, rows);
            Assert.IsTrue(rows[0].IsAccepted);
            Assert.HasCount(2, rows[0].Selections);
            Assert.IsFalse(rows[1].IsAccepted);
            Assert.AreEqual(3, rows[1].TotalCredits);
            Assert.AreEqual("Z", rows[1].Reason?.CourseA);
            Assert.AreEqual("Y", rows[1].Reason?.CourseB);
        });
    }

    [TestMethod]
    [DataRow("Z", 1, 3, "carrera", "area", "referencia")]
    [DataRow("A", 9, 3, "carrera", "area", "referencia")]
    [DataRow("a", 1, 3, "carrera", "area", "referencia")]
    [DataRow("A ", 1, 3, "carrera", "area", "referencia")]
    [DataRow("A", 1, 4, "carrera", "area", "créditos")]
    [DataRow("A", 1, 3, "otra", "area", "carrera")]
    [DataRow("A", 1, 3, "Carrera", "area", "carrera")]
    [DataRow("A", 1, 3, "carrera ", "area", "carrera")]
    [DataRow("A", 1, 3, "carrera", "otra", "área")]
    [DataRow("A", 1, 3, "carrera", "Area", "área")]
    [DataRow("A", 1, 3, "carrera", "area ", "área")]
    public void RejectsMissingReferencesAndExactMetadataDifferences(string code, int group,
        int credits, string career, string area, string field)
    {
        WithFiles(Catalog(CourseData("A", 3, GroupData(1)), CourseData("B", 3, GroupData(9))),
            Evaluation(Row(credits, true, null, Selection(code, group, credits, career, area))), (c, e) =>
        {
            ICombinationSource source = new JsonFilesCombinationAdapter();
            var ex = Assert.ThrowsExactly<DataLoadException>(() => source.Load(c, e));
            Assert.AreEqual(DataLoadException.Reference, ex.Code);
            Assert.AreEqual(e, ex.FilePath);
            StringAssert.Contains(ex.Message, "Combinación 1, selección 1");
            StringAssert.Contains(ex.Message, $"curso '{code}', grupo {group}");
            StringAssert.Contains(ex.Message, field);
        });
    }

    [TestMethod]
    public void RejectsSelectedGroupWithoutBlocksEvenForRejectedCombination()
    {
        WithFiles(Catalog(CourseData("A", 3, GroupData(1, false))),
            Evaluation(Row(3, false, new { codigo = "BALANCE_CARRERA", carrera = "carrera" }, Selection("A", 1, 3))), (c, e) =>
        {
            ICombinationSource source = new JsonFilesCombinationAdapter();
            var ex = Assert.ThrowsExactly<DataLoadException>(() => source.Load(c, e));
            Assert.AreEqual(DataLoadException.Schedule, ex.Code);
            Assert.AreEqual(e, ex.FilePath);
            StringAssert.Contains(ex.Message, "Combinación 1, selección 1, curso 'A', grupo 1");
        });
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void RejectsAmbiguousCatalogEvenWhenNoSelections(bool duplicateCourse)
    {
        string catalog = duplicateCourse
            ? Catalog(CourseData("A", 3, GroupData(1)), CourseData("A", 3, GroupData(2)))
            : Catalog(CourseData("A", 3, GroupData(1), GroupData(1)));
        WithFiles(catalog, Evaluation(), (c, e) =>
        {
            ICombinationSource source = new JsonFilesCombinationAdapter();
            var ex = Assert.ThrowsExactly<DataLoadException>(() => source.Load(c, e));
            Assert.AreEqual(DataLoadException.Reference, ex.Code);
            Assert.AreEqual(c, ex.FilePath);
            StringAssert.Contains(ex.Message, "A");
        });
    }

    [TestMethod]
    public void FailureInLastCombinationDoesNotPublishPartialDatasetAndNextLoadIsIndependent()
    {
        object valid = Row(3, true, null, Selection("A", 1, 3));
        WithFiles(Catalog(CourseData("A", 3, GroupData(1))), Evaluation(valid), (c, e) =>
        {
            ICombinationSource source = new JsonFilesCombinationAdapter();
            CombinationDataset previous = source.Load(c, e);
            File.WriteAllText(e, Evaluation(valid, Row(6, true, null, Selection("A", 1, 3), Selection("Z", 1, 3))));
            var ex = Assert.ThrowsExactly<DataLoadException>(() => source.Load(c, e));
            Assert.AreEqual(DataLoadException.Reference, ex.Code);
            Assert.AreEqual(e, ex.FilePath);
            StringAssert.Contains(ex.Message, "Combinación 2, selección 2, curso 'Z', grupo 1");
            Assert.HasCount(1, previous.Combinations);

            File.WriteAllText(c, Catalog(CourseData("B", 4, GroupData(1))));
            File.WriteAllText(e, Evaluation(Row(4, true, null, Selection("B", 1, 4))));
            CombinationDataset next = source.Load(c, e);
            Assert.HasCount(1, next.Combinations);
            Assert.AreEqual(1, next.Combinations[0].Ordinal);
            Assert.AreEqual("B", next.Combinations[0].Selections[0].Course.Code);
            Assert.AreEqual("A", previous.Combinations[0].Selections[0].Course.Code);
            File.WriteAllText(e, Evaluation(valid));
            Assert.AreEqual(DataLoadException.Reference,
                Assert.ThrowsExactly<DataLoadException>(() => source.Load(c, e)).Code);
        });
    }

    [TestMethod]
    [DataRow(true, false, DataLoadException.JsonSyntax)]
    [DataRow(false, false, DataLoadException.JsonSyntax)]
    [DataRow(true, true, DataLoadException.Schema)]
    [DataRow(false, true, DataLoadException.Schema)]
    public void PropagatesReaderErrors(bool invalidCatalog, bool validJson, string expectedCode)
    {
        WithFiles(Catalog(), Evaluation(), (c, e) =>
        {
            string invalidPath = invalidCatalog ? c : e;
            File.WriteAllText(invalidPath, validJson ? "{}" : "{");
            ICombinationSource source = new JsonFilesCombinationAdapter();
            var ex = Assert.ThrowsExactly<DataLoadException>(() => source.Load(c, e));
            Assert.AreEqual(expectedCode, ex.Code);
            Assert.AreEqual(invalidPath, ex.FilePath);
            if (!validJson)
                Assert.IsInstanceOfType<JsonException>(ex.InnerException);
        });
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void PropagatesMissingFileError(bool missingCatalog)
    {
        WithFiles(Catalog(), Evaluation(), (c, e) =>
        {
            string missing = missingCatalog ? c : e;
            File.Delete(missing);
            ICombinationSource source = new JsonFilesCombinationAdapter();
            var ex = Assert.ThrowsExactly<DataLoadException>(() => source.Load(c, e));
            Assert.AreEqual(DataLoadException.InputIo, ex.Code);
            Assert.AreEqual(missing, ex.FilePath);
            Assert.IsNotNull(ex.InnerException);
        });
    }

    [TestMethod]
    public void RejectsIncompatibleRealPair()
    {
        string catalog = Fixture("real", "salida.json");
        string evaluation = Fixture("real", "evaluacion_ie.json");
        ICombinationSource source = new JsonFilesCombinationAdapter();
        var ex = Assert.ThrowsExactly<DataLoadException>(() => source.Load(catalog, evaluation));
        Assert.AreEqual(DataLoadException.Reference, ex.Code);
        Assert.AreEqual(evaluation, ex.FilePath);
        StringAssert.Contains(ex.Message, "Combinación 1");
        StringAssert.Contains(ex.Message, "FI2103");
    }

    [TestMethod]
    [DataRow(true, "")]
    [DataRow(false, "")]
    [DataRow(true, "   ")]
    [DataRow(false, "   ")]
    public void BlankPathsAreArgumentErrors(bool catalogArgument, string invalid)
    {
        ICombinationSource source = new JsonFilesCombinationAdapter();
        var ex = Assert.ThrowsExactly<ArgumentException>(() => source.Load(
            catalogArgument ? invalid : "catalog.json", catalogArgument ? "evaluation.json" : invalid));
        Assert.AreEqual(catalogArgument ? "catalogPath" : "evaluationPath", ex.ParamName);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void NullPathsAreArgumentErrors(bool catalogArgument)
    {
        ICombinationSource source = new JsonFilesCombinationAdapter();
        var ex = Assert.ThrowsExactly<ArgumentNullException>(() => source.Load(
            catalogArgument ? null! : "catalog.json", catalogArgument ? "evaluation.json" : null!));
        Assert.AreEqual(catalogArgument ? "catalogPath" : "evaluationPath", ex.ParamName);
    }

    private static void AssertReason(JsonElement expected, RejectionReason? actual)
    {
        if (expected.ValueKind == JsonValueKind.Null)
        {
            Assert.IsNull(actual);
            return;
        }
        Assert.IsNotNull(actual);
        RejectionKind kind = expected.GetProperty("codigo").GetString() switch
        {
            "BALANCE_CARRERA" => RejectionKind.CareerBalance,
            "LIMITE_AREA" => RejectionKind.AreaLimit,
            "INCOMPATIBILIDAD" => RejectionKind.Incompatibility,
            _ => throw new InvalidOperationException("Razón desconocida en fixture.")
        };
        Assert.AreEqual(kind, actual.Kind);
        Assert.AreEqual(OptionalText(expected, "carrera"), actual.Career);
        Assert.AreEqual(OptionalText(expected, "area"), actual.Area);
        Assert.AreEqual(OptionalText(expected, "cursoA"), actual.CourseA);
        Assert.AreEqual(OptionalText(expected, "cursoB"), actual.CourseB);
    }

    private static string? OptionalText(JsonElement element, string key) =>
        element.TryGetProperty(key, out JsonElement value) ? value.GetString() : null;

    private static void AssertBlocks(JsonElement expected, CourseGroup actual)
    {
        Assert.HasCount(expected.GetArrayLength(), actual.Blocks);
        for (int i = 0; i < expected.GetArrayLength(); i++)
        {
            JsonElement block = expected[i];
            WeekDay day = block.GetProperty("dia").GetString() switch
            {
                "LUN" => WeekDay.Monday, "MAR" => WeekDay.Tuesday, "MIE" => WeekDay.Wednesday,
                "JUE" => WeekDay.Thursday, "VIE" => WeekDay.Friday, "SAB" => WeekDay.Saturday,
                _ => throw new InvalidOperationException("Día desconocido en fixture.")
            };
            Assert.AreEqual(day, actual.Blocks[i].Day);
            Assert.AreEqual(Minute(block.GetProperty("inicio").GetString()!), actual.Blocks[i].StartMinute);
            Assert.AreEqual(Minute(block.GetProperty("fin").GetString()!), actual.Blocks[i].EndMinute);
        }
    }

    private static int Minute(string text)
    {
        TimeOnly time = TimeOnly.ParseExact(text, "HH:mm", CultureInfo.InvariantCulture);
        return time.Hour * 60 + time.Minute;
    }

    private static string Catalog(params object[] courses) =>
        JsonSerializer.Serialize(new { schemaVersion = "3.0", cursos = courses });
    private static string Evaluation(params object[] rows) =>
        JsonSerializer.Serialize(new { schemaVersion = "1.0", combinaciones = rows });

    private static object CourseData(string code, int credits, params object[] groups) =>
        CourseData(code, credits, "carrera", "area", "Nombre " + code, groups);
    private static object CourseData(string code, int credits, string career, string area, string name,
        params object[] groups) => new { codigo = code, nombre = name, creditos = credits,
            carrera = career, area, grupos = groups };

    private static object GroupData(int number, bool hasBlocks = true) => new
    {
        numero = number,
        horarios = hasBlocks ? new object[] { new { dia = "SAB", inicio = "00:30", fin = "02:20" } } : Array.Empty<object>()
    };

    private static object Selection(string code, int group, int credits, string career = "carrera", string area = "area") =>
        new { curso = code, grupo = group, creditos = credits, carrera = career, area };
    private static object Row(int credits, bool accepted, object? reason, params object[] selections) =>
        new { creditosTotales = credits, cumple = accepted, razon = reason, selecciones = selections };

    private static void WithFiles(string catalog, string evaluation, Action<string, string> action)
    {
        string directory = Path.Combine(Path.GetTempPath(), "CEmestre-Adapter-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            string catalogPath = Path.Combine(directory, "catalog.json");
            string evaluationPath = Path.Combine(directory, "evaluation.json");
            File.WriteAllText(catalogPath, catalog);
            File.WriteAllText(evaluationPath, evaluation);
            action(catalogPath, evaluationPath);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
