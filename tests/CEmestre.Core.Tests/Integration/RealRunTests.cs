using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CEmestre.Core.Application;
using CEmestre.Core.Domain;
using CEmestre.Core.IO;
using CEmestre.Core.Ordering;
using CEmestre.Core.Presentation;

namespace CEmestre.Core.Tests.Integration;

/// <summary>
/// E4-11 (KANE3-55): verifica las corridas reales C -> Racket -> Prolog guardadas por
/// scripts/Invoke-Corrida.ps1 en tests/fixtures/runs/&lt;corrida&gt;/ y mide su carga.
/// El oráculo son los JSON originales, no los lectores. Las mediciones se registran
/// sin umbrales: no se inventan límites de tiempo ni de memoria.
/// </summary>
[TestClass]
[DoNotParallelize]
public sealed class RealRunTests
{
    private const int MeasuredLoads = 5;

#if DEBUG
    private const string Configuration = "Debug";
#else
    private const string Configuration = "Release";
#endif

    public TestContext TestContext { get; set; } = null!;

    private static string RunsRoot => Path.Combine(AppContext.BaseDirectory, "fixtures", "runs");

    private static string[] RunDirectories()
    {
        if (!Directory.Exists(RunsRoot))
            return Array.Empty<string>();

        return Directory.GetDirectories(RunsRoot)
            .Where(d => File.Exists(Path.Combine(d, "catalogo.json")) && File.Exists(Path.Combine(d, "evaluacion.json")))
            .OrderBy(d => d, StringComparer.Ordinal)
            .ToArray();
    }

    [TestMethod]
    public void HayAlMenosDosCorridasRealesConProcedenciaYResultadosDistintos()
    {
        string[] runs = RunDirectories();
        if (runs.Length == 0)
            Assert.Inconclusive("No hay corridas en tests/fixtures/runs. Ejecutar scripts/corridas-e4-11.ps1.");

        Assert.IsGreaterThanOrEqualTo(2, runs.Length, "E4-11 exige al menos dos corridas reales.");

        foreach (string run in runs)
            VerifyProvenance(run);

        int distinctEvaluations = runs
            .Select(r => Sha256(Path.Combine(r, "evaluacion.json")))
            .Distinct(StringComparer.Ordinal)
            .Count();
        Assert.AreEqual(runs.Length, distinctEvaluations,
            "Dos corridas produjeron exactamente la misma evaluación; revisar que los parámetros cambien.");
    }

    [TestMethod]
    public void CorridasRealesSeCarganCompletasExploranYSeMiden()
    {
        string[] runs = RunDirectories();
        if (runs.Length == 0)
            Assert.Inconclusive("No hay corridas en tests/fixtures/runs. Ejecutar scripts/corridas-e4-11.ps1.");

        var report = new StringBuilder();
        report.AppendLine("# Mediciones E4-11 (generado por RealRunTests)");
        report.AppendLine();
        report.AppendLine(Invariant($"- Fecha: {DateTime.Now:yyyy-MM-dd HH:mm}"));
        report.AppendLine(Invariant($"- Configuración: {Configuration}; .NET {Environment.Version}; {Environment.OSVersion}; {Environment.ProcessorCount} núcleos lógicos"));
        report.AppendLine(Invariant($"- Cargas medidas por corrida: {MeasuredLoads}, después de una carga de calentamiento"));
        report.AppendLine();
        report.AppendLine("| Corrida | Catálogo (bytes) | Evaluación (bytes) | Cursos | Grupos | Sesiones | Combinaciones | Aceptadas | Balance | Área | Incompat. | Selecciones | Carga mín / mediana / máx (ms) | Asignado por carga (MB) | Retenido por dataset (MB) | Ordenar 4 criterios (ms) |");
        report.AppendLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|---:|---:|---:|");

        foreach (string run in runs)
            report.AppendLine(VerifyAndMeasure(run));

        report.AppendLine();
        report.AppendLine(Invariant($"Pico de memoria del proceso de pruebas (working set): {Mb(Process.GetCurrentProcess().PeakWorkingSet64)} MB. Incluye el runner de MSTest; es contexto, no la memoria de la aplicación."));

        string reportPath = Path.Combine(AppContext.BaseDirectory, "mediciones-e4-11.md");
        File.WriteAllText(reportPath, report.ToString(), new UTF8Encoding(false));
        TestContext.WriteLine(report.ToString());
        TestContext.WriteLine("Reporte: " + reportPath);
    }

    private static string VerifyAndMeasure(string run)
    {
        string name = Path.GetFileName(run);
        string catalogPath = Path.Combine(run, "catalogo.json");
        string evaluationPath = Path.Combine(run, "evaluacion.json");
        ICombinationSource source = new JsonFilesCombinationAdapter();

        // Calentamiento (JIT) y cargas medidas.
        CombinationDataset dataset = source.Load(catalogPath, evaluationPath);
        var times = new double[MeasuredLoads];
        for (int i = 0; i < MeasuredLoads; i++)
        {
            var stopwatch = Stopwatch.StartNew();
            dataset = source.Load(catalogPath, evaluationPath);
            stopwatch.Stop();
            times[i] = stopwatch.Elapsed.TotalMilliseconds;
        }
        Array.Sort(times);

        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        CombinationDataset allocationProbe = source.Load(catalogPath, evaluationPath);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
        GC.KeepAlive(allocationProbe);

        long retainedBefore = GC.GetTotalMemory(forceFullCollection: true);
        CombinationDataset retainedProbe = source.Load(catalogPath, evaluationPath);
        long retainedAfter = GC.GetTotalMemory(forceFullCollection: true);
        GC.KeepAlive(retainedProbe);

        RunCounts counts = VerifyAgainstOriginals(name, dataset, catalogPath, evaluationPath);
        double sortMilliseconds = VerifySessionAndProjection(name, dataset, catalogPath);

        long catalogBytes = new FileInfo(catalogPath).Length;
        long evaluationBytes = new FileInfo(evaluationPath).Length;
        return Invariant($"| {name} | {catalogBytes} | {evaluationBytes} | {counts.Courses} | {counts.Groups} | {counts.Sessions} | ")
            + Invariant($"{counts.Combinations} | {counts.Accepted} | {counts.CareerBalance} | {counts.AreaLimit} | {counts.Incompatibility} | {counts.Selections} | ")
            + Invariant($"{times[0]:F1} / {times[MeasuredLoads / 2]:F1} / {times[^1]:F1} | {Mb(allocated)} | {Mb(retainedAfter - retainedBefore)} | {sortMilliseconds:F1} |");
    }

    private static RunCounts VerifyAgainstOriginals(string name, CombinationDataset dataset, string catalogPath, string evaluationPath)
    {
        using JsonDocument catalog = JsonDocument.Parse(File.ReadAllText(catalogPath));
        using JsonDocument evaluation = JsonDocument.Parse(File.ReadAllText(evaluationPath));

        Assert.AreEqual("3.0", catalog.RootElement.GetProperty("schemaVersion").GetString(), $"{name}: versión del catálogo");
        Assert.AreEqual("1.0", evaluation.RootElement.GetProperty("schemaVersion").GetString(), $"{name}: versión de la evaluación");

        JsonElement courses = catalog.RootElement.GetProperty("cursos");
        var coursesByCode = courses.EnumerateArray()
            .ToDictionary(c => c.GetProperty("codigo").GetString()!, StringComparer.Ordinal);
        int groupCount = courses.EnumerateArray().Sum(c => c.GetProperty("grupos").GetArrayLength());
        int sessionCount = courses.EnumerateArray()
            .Sum(c => c.GetProperty("grupos").EnumerateArray().Sum(g => g.GetProperty("horarios").GetArrayLength()));

        JsonElement rows = evaluation.RootElement.GetProperty("combinaciones");
        Assert.HasCount(rows.GetArrayLength(), dataset.Combinations, $"{name}: cardinalidad");

        int selectionCount = 0;
        int accepted = 0, careerBalance = 0, areaLimit = 0, incompatibility = 0;

        for (int i = 0; i < rows.GetArrayLength(); i++)
        {
            JsonElement expected = rows[i];
            Combination actual = dataset.Combinations[i];
            string where = $"{name}: combinación {i + 1}";

            Assert.AreEqual(i + 1, actual.Ordinal, where);
            Assert.AreEqual(expected.GetProperty("creditosTotales").GetInt32(), actual.TotalCredits, where);
            Assert.AreEqual(expected.GetProperty("cumple").GetBoolean(), actual.IsAccepted, where);
            AssertReason(expected.GetProperty("razon"), actual.Reason, where);

            switch (actual.Reason?.Kind)
            {
                case null: accepted++; break;
                case RejectionKind.CareerBalance: careerBalance++; break;
                case RejectionKind.AreaLimit: areaLimit++; break;
                default: incompatibility++; break;
            }

            JsonElement selections = expected.GetProperty("selecciones");
            Assert.HasCount(selections.GetArrayLength(), actual.Selections, where);
            selectionCount += selections.GetArrayLength();

            for (int j = 0; j < selections.GetArrayLength(); j++)
            {
                JsonElement selection = selections[j];
                CourseSelection resolved = actual.Selections[j];
                string code = selection.GetProperty("curso").GetString()!;
                int groupNumber = selection.GetProperty("grupo").GetInt32();
                string at = $"{where}, selección {j + 1} ({code} G{groupNumber})";

                Assert.AreEqual(code, resolved.Course.Code, at);
                Assert.AreEqual(groupNumber, resolved.Group.Number, at);
                Assert.AreEqual(selection.GetProperty("creditos").GetInt32(), resolved.Credits, at);
                Assert.AreEqual(selection.GetProperty("carrera").GetString(), resolved.Career, at);
                Assert.AreEqual(selection.GetProperty("area").GetString(), resolved.Area, at);

                JsonElement original = coursesByCode[code];
                Assert.AreEqual(original.GetProperty("nombre").GetString(), resolved.Course.Name, at);
                JsonElement originalGroup = original.GetProperty("grupos").EnumerateArray()
                    .Single(g => g.GetProperty("numero").GetInt32() == groupNumber);
                AssertBlocks(originalGroup.GetProperty("horarios"), resolved.Group, at);
            }
        }

        return new RunCounts(courses.GetArrayLength(), groupCount, sessionCount, rows.GetArrayLength(),
            selectionCount, accepted, careerBalance, areaLimit, incompatibility);
    }

    /// <summary>Exploración con los cuatro criterios y proyección de muestras. Devuelve el tiempo total de ordenar.</summary>
    private static double VerifySessionAndProjection(string name, CombinationDataset dataset, string catalogPath)
    {
        if (dataset.Combinations.Count == 0)
            return 0;

        IOrderingCriterion[] criteria =
        [
            new FewerDaysCriterion(),
            new FewerGapsCriterion(),
            new EarlierAverageStartCriterion(),
            new ShorterLongestDayCriterion()
        ];
        int[] expectedOrdinals = Enumerable.Range(1, dataset.Combinations.Count).ToArray();

        var session = new ExplorerSession(criteria[0]);
        session.Replace(dataset);
        Combination? firstRejected = dataset.Combinations.FirstOrDefault(c => !c.IsAccepted);
        Combination? firstAccepted = dataset.Combinations.FirstOrDefault(c => c.IsAccepted);
        Combination target = firstRejected ?? dataset.Combinations[^1];
        session.Select(target.Ordinal);

        double sortMilliseconds = 0;
        foreach (IOrderingCriterion criterion in criteria)
        {
            var stopwatch = Stopwatch.StartNew();
            session.ChangeCriterion(criterion);
            stopwatch.Stop();
            sortMilliseconds += stopwatch.Elapsed.TotalMilliseconds;

            string where = $"{name}: criterio {criterion.Id}";
            CollectionAssert.AreEquivalent(expectedOrdinals,
                session.OrderedCombinations.Select(c => c.Ordinal).ToArray(), where);
            Assert.IsNotNull(session.SelectedCombination, where);
            Assert.AreEqual(target.Ordinal, session.SelectedCombination.Ordinal, where);
        }

        using JsonDocument catalog = JsonDocument.Parse(File.ReadAllText(catalogPath));
        var coursesByCode = catalog.RootElement.GetProperty("cursos").EnumerateArray()
            .ToDictionary(c => c.GetProperty("codigo").GetString()!, StringComparer.Ordinal);

        var samples = new List<Combination> { dataset.Combinations[0], dataset.Combinations[^1] };
        if (firstRejected is not null) samples.Add(firstRejected);
        if (firstAccepted is not null) samples.Add(firstAccepted);

        foreach (Combination sample in samples)
        {
            var expectedBlocks = new List<string>();
            foreach (CourseSelection selection in sample.Selections)
            {
                JsonElement course = coursesByCode[selection.Course.Code];
                JsonElement group = course.GetProperty("grupos").EnumerateArray()
                    .Single(g => g.GetProperty("numero").GetInt32() == selection.Group.Number);
                foreach (JsonElement block in group.GetProperty("horarios").EnumerateArray())
                {
                    expectedBlocks.Add(BlockKey(
                        Day(block.GetProperty("dia").GetString()!),
                        Minute(block.GetProperty("inicio").GetString()!),
                        Minute(block.GetProperty("fin").GetString()!),
                        selection.Course.Code,
                        course.GetProperty("nombre").GetString()!,
                        selection.Group.Number));
                }
            }

            string[] actualBlocks = WeeklyScheduleProjector.Project(sample)
                .Select(b => BlockKey(b.Day, b.StartMinute, b.EndMinute, b.CourseCode, b.CourseName, b.GroupNumber))
                .ToArray();
            expectedBlocks.Sort(StringComparer.Ordinal);
            Array.Sort(actualBlocks, StringComparer.Ordinal);
            CollectionAssert.AreEqual(expectedBlocks.ToArray(), actualBlocks,
                $"{name}: bloques de la combinación {sample.Ordinal}");
        }

        return sortMilliseconds;
    }

    private static void VerifyProvenance(string run)
    {
        string name = Path.GetFileName(run);
        string provenancePath = Path.Combine(run, "procedencia.json");
        Assert.IsTrue(File.Exists(provenancePath), $"{name}: falta procedencia.json");

        using JsonDocument provenance = JsonDocument.Parse(File.ReadAllText(provenancePath));
        JsonElement steps = provenance.RootElement.GetProperty("pasos");
        Assert.AreEqual(3, steps.GetArrayLength(), $"{name}: se esperan los pasos C, Racket y Prolog");

        foreach (JsonElement step in steps.EnumerateArray())
        {
            string stage = step.GetProperty("etapa").GetString()!;
            Assert.AreEqual(0, step.GetProperty("exitCode").GetInt32(), $"{name}: exit code de {stage}");

            JsonElement output = step.GetProperty("salida");
            string file = output.GetProperty("archivo").GetString()!;
            string path = Path.Combine(run, file);
            Assert.IsTrue(File.Exists(path), $"{name}: falta {file}");
            Assert.AreEqual(output.GetProperty("sha256").GetString(), Sha256(path),
                $"{name}: {file} no es el archivo que produjo {stage}");
        }
    }

    private static void AssertReason(JsonElement expected, RejectionReason? actual, string where)
    {
        if (expected.ValueKind == JsonValueKind.Null)
        {
            Assert.IsNull(actual, where);
            return;
        }

        Assert.IsNotNull(actual, where);
        RejectionKind kind = expected.GetProperty("codigo").GetString() switch
        {
            "BALANCE_CARRERA" => RejectionKind.CareerBalance,
            "LIMITE_AREA" => RejectionKind.AreaLimit,
            "INCOMPATIBILIDAD" => RejectionKind.Incompatibility,
            string other => throw new AssertFailedException($"{where}: código de razón desconocido '{other}'"),
            null => throw new AssertFailedException($"{where}: razón sin código")
        };
        Assert.AreEqual(kind, actual.Kind, where);
        Assert.AreEqual(OptionalText(expected, "carrera"), actual.Career, where);
        Assert.AreEqual(OptionalText(expected, "area"), actual.Area, where);
        Assert.AreEqual(OptionalText(expected, "cursoA"), actual.CourseA, where);
        Assert.AreEqual(OptionalText(expected, "cursoB"), actual.CourseB, where);
    }

    private static void AssertBlocks(JsonElement expected, CourseGroup actual, string where)
    {
        Assert.HasCount(expected.GetArrayLength(), actual.Blocks, where);
        for (int i = 0; i < expected.GetArrayLength(); i++)
        {
            JsonElement block = expected[i];
            Assert.AreEqual(Day(block.GetProperty("dia").GetString()!), actual.Blocks[i].Day, where);
            Assert.AreEqual(Minute(block.GetProperty("inicio").GetString()!), actual.Blocks[i].StartMinute, where);
            Assert.AreEqual(Minute(block.GetProperty("fin").GetString()!), actual.Blocks[i].EndMinute, where);
        }
    }

    private static string? OptionalText(JsonElement element, string key) =>
        element.TryGetProperty(key, out JsonElement value) ? value.GetString() : null;

    private static WeekDay Day(string text) => text switch
    {
        "LUN" => WeekDay.Monday,
        "MAR" => WeekDay.Tuesday,
        "MIE" => WeekDay.Wednesday,
        "JUE" => WeekDay.Thursday,
        "VIE" => WeekDay.Friday,
        "SAB" => WeekDay.Saturday,
        _ => throw new AssertFailedException($"Día desconocido en la corrida: '{text}'")
    };

    private static int Minute(string text)
    {
        TimeOnly time = TimeOnly.ParseExact(text, "HH:mm", CultureInfo.InvariantCulture);
        return time.Hour * 60 + time.Minute;
    }

    private static string BlockKey(WeekDay day, int start, int end, string code, string courseName, int group) =>
        Invariant($"{(int)day}|{start:D4}|{end:D4}|{code}|{group}|{courseName}");

    private static string Sha256(string path) =>
        Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));

    private static string Mb(long bytes) =>
        (bytes / (1024.0 * 1024.0)).ToString("F2", CultureInfo.InvariantCulture);

    private static string Invariant(FormattableString text) => FormattableString.Invariant(text);

    private sealed record RunCounts(int Courses, int Groups, int Sessions, int Combinations, int Selections,
        int Accepted, int CareerBalance, int AreaLimit, int Incompatibility);
}
