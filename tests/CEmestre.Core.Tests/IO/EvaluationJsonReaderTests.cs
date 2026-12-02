using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using CEmestre.Core.Domain;
using CEmestre.Core.IO;
using CEmestre.Core.IO.Models;

namespace CEmestre.Core.Tests.IO;

[TestClass]
public sealed class EvaluationJsonReaderTests
{
    private const string ValidSelection = """{"curso":" CE01 ","grupo":2,"creditos":0,"carrera":" Carrera ","area":"Área_Ñ"}""";
    private const string ValidRow = """{"selecciones":[{"curso":" CE01 ","grupo":2,"creditos":0,"carrera":" Carrera ","area":"Área_Ñ"}],"creditosTotales":0,"cumple":true,"razon":null}""";
    private const string EmptyRow = """{"selecciones":[],"creditosTotales":0,"cumple":true,"razon":null}""";
    private readonly EvaluationJsonReader reader = new();

    private static string Document(params string[] rows)
        => "{\"combinaciones\":[" + string.Join(",", rows) + "],\"schemaVersion\":\"1.0\"}";

    private static void WithFile(string json, Action<string> action)
    {
        string path = Path.Combine(Path.GetTempPath(), $"cemestre-evaluation-{Guid.NewGuid():N}.json");
        try
        {
            File.WriteAllText(path, json, new UTF8Encoding(false));
            action(path);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private void ExpectSchema(string json, string location)
    {
        WithFile(json, path =>
        {
            var ex = Assert.ThrowsExactly<DataLoadException>(() => reader.Read(path));
            Assert.AreEqual(DataLoadException.Schema, ex.Code);
            Assert.AreEqual(path, ex.FilePath);
            StringAssert.Contains(ex.Message, location);
        });
    }

    [TestMethod]
    [DataRow("real", "evaluacion_ic.json", 48, 28, 16, 1, 3, 240)]
    [DataRow("real", "evaluacion_ie.json", 248, 162, 24, 14, 48, 1324)]
    [DataRow("synthetic", "evaluacion_prolog_fixture_provisional.json", 5, 2, 1, 1, 1, 7)]
    public void FixturePreservesEveryValueAndOriginalOrder(string directory, string filename,
        int count, int accepted, int balance, int area, int incompatible, int selections)
    {
        string path = FixturePath(directory, filename);
        var rows = reader.Read(path);
        Assert.HasCount(count, rows);
        Assert.AreEqual(accepted, rows.Count(row => row.IsAccepted));
        Assert.AreEqual(balance, rows.Count(row => row.Reason?.Kind == RejectionKind.CareerBalance));
        Assert.AreEqual(area, rows.Count(row => row.Reason?.Kind == RejectionKind.AreaLimit));
        Assert.AreEqual(incompatible, rows.Count(row => row.Reason?.Kind == RejectionKind.Incompatibility));
        Assert.AreEqual(selections, rows.Sum(row => row.Selections.Count));

        // Oráculo independiente: contrastar cada valor de salida con el JSON de entrada.
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
        var originals = document.RootElement.GetProperty("combinaciones");
        for (int i = 0; i < rows.Count; i++)
        {
            var expected = originals[i];
            var actual = rows[i];
            Assert.AreEqual(expected.GetProperty("creditosTotales").GetInt32(), actual.TotalCredits);
            Assert.AreEqual(expected.GetProperty("cumple").GetBoolean(), actual.IsAccepted);
            var expectedSelections = expected.GetProperty("selecciones");
            Assert.HasCount(expectedSelections.GetArrayLength(), actual.Selections);
            for (int j = 0; j < actual.Selections.Count; j++)
            {
                var s = expectedSelections[j];
                var a = actual.Selections[j];
                Assert.AreEqual(s.GetProperty("curso").GetString(), a.CourseCode);
                Assert.AreEqual(s.GetProperty("grupo").GetInt32(), a.GroupNumber);
                Assert.AreEqual(s.GetProperty("creditos").GetInt32(), a.Credits);
                Assert.AreEqual(s.GetProperty("carrera").GetString(), a.Career);
                Assert.AreEqual(s.GetProperty("area").GetString(), a.Area);
            }
            AssertReason(expected.GetProperty("razon"), actual.Reason);
        }
    }

    private static void AssertReason(JsonElement expected, RejectionReason? actual)
    {
        if (expected.ValueKind == JsonValueKind.Null)
        {
            Assert.IsNull(actual);
            return;
        }
        Assert.IsNotNull(actual);
        string? code = expected.GetProperty("codigo").GetString();
        RejectionKind kind = code switch
        {
            "BALANCE_CARRERA" => RejectionKind.CareerBalance,
            "LIMITE_AREA" => RejectionKind.AreaLimit,
            "INCOMPATIBILIDAD" => RejectionKind.Incompatibility,
            _ => throw new InvalidOperationException("Fixture con código desconocido.")
        };
        Assert.AreEqual(kind, actual.Kind);
        Assert.AreEqual(OptionalText(expected, "carrera"), actual.Career);
        Assert.AreEqual(OptionalText(expected, "area"), actual.Area);
        Assert.AreEqual(OptionalText(expected, "cursoA"), actual.CourseA);
        Assert.AreEqual(OptionalText(expected, "cursoB"), actual.CourseB);
    }

    private static string? OptionalText(JsonElement value, string name)
        => value.TryGetProperty(name, out var item) ? item.GetString() : null;

    private static string FixturePath(string directory, string filename)
    {
        // No modifica el csproj compartido: busca la raíz de la solución desde bin/.
        for (DirectoryInfo? current = new(AppContext.BaseDirectory); current is not null; current = current.Parent)
        {
            string path = Path.Combine(current.FullName, "tests", "fixtures", directory, filename);
            if (File.Exists(path))
                return path;
        }
        throw new FileNotFoundException($"Fixture versionado no encontrado: {directory}/{filename}");
    }

    [TestMethod]
    public void PreservesEmptyCollectionsDuplicatesExactTextsAndUnknownFields()
    {
        WithFile(Document(), path => Assert.HasCount(0, reader.Read(path)));
        string extra = ValidRow.Replace("\"razon\":null", "\"razon\":null,\"future\":{\"anything\":true}");
        WithFile(Document(extra, EmptyRow, extra), path =>
        {
            var rows = reader.Read(path);
            Assert.HasCount(3, rows);
            Assert.HasCount(0, rows[1].Selections);
            Assert.IsNull(rows[1].Reason);
            foreach (int i in new[] { 0, 2 })
            {
                Assert.HasCount(1, rows[i].Selections);
                Assert.AreEqual(" CE01 ", rows[i].Selections[0].CourseCode);
                Assert.AreEqual(" Carrera ", rows[i].Selections[0].Career);
                Assert.AreEqual("Área_Ñ", rows[i].Selections[0].Area);
                Assert.AreEqual(0, rows[i].Selections[0].Credits);
            }
            Assert.ThrowsExactly<NotSupportedException>(() => ((IList<EvaluationRow>)rows).Clear());
        });
        // El orden de las selecciones tampoco se modifica ni se eliminan duplicados.
        string two = ValidRow.Replace(ValidSelection, ValidSelection + "," + ValidSelection.Replace("CE01", "XX02") + "," + ValidSelection);
        WithFile(Document(two), path =>
        {
            var row = reader.Read(path)[0];
            CollectionAssert.AreEqual(new[] { " CE01 ", " XX02 ", " CE01 " },
                row.Selections.Select(s => s.CourseCode).ToArray());
        });
    }

    [TestMethod]
    [DataRow("BALANCE_CARRERA", "\"carrera\":\" Química \"", RejectionKind.CareerBalance, " Química ", null, null, null)]
    [DataRow("LIMITE_AREA", "\"area\":\" Área \"", RejectionKind.AreaLimit, null, " Área ", null, null)]
    [DataRow("INCOMPATIBILIDAD", "\"cursoA\":\" Z \",\"cursoB\":\" A \"", RejectionKind.Incompatibility, null, null, " Z ", " A ")]
    public void PreservesReasonWithoutReevaluatingPolicy(string code, string payload, RejectionKind kind,
        string? career, string? area, string? courseA, string? courseB)
    {
        // Una combinación vacía rechazada es estructuralmente válida; no se ejecutan políticas.
        string row = "{\"selecciones\":[],\"creditosTotales\":0,\"cumple\":false,\"razon\":{\"codigo\":\"" + code + "\"," + payload + "}}";
        WithFile(Document(row), path =>
        {
            var result = reader.Read(path)[0];
            Assert.IsFalse(result.IsAccepted);
            var reason = result.Reason;
            Assert.IsNotNull(reason);
            Assert.AreEqual(kind, reason.Kind);
            Assert.AreEqual(career, reason.Career);
            Assert.AreEqual(area, reason.Area);
            Assert.AreEqual(courseA, reason.CourseA);
            Assert.AreEqual(courseB, reason.CourseB);
        });
    }

    [TestMethod]
    [DataRow("schemaVersion")]
    [DataRow("combinaciones")]
    public void MissingRootFieldIsSchemaError(string field)
    {
        var root = JsonNode.Parse(Document(ValidRow))!.AsObject();
        root.Remove(field);
        ExpectSchema(root.ToJsonString(), "$." + field);
    }

    [TestMethod]
    [DataRow("selecciones")]
    [DataRow("creditosTotales")]
    [DataRow("cumple")]
    [DataRow("razon")]
    public void MissingEvaluationFieldIsNotDefaulted(string field)
    {
        var row = JsonNode.Parse(ValidRow)!.AsObject();
        row.Remove(field);
        ExpectSchema(Document(row.ToJsonString()), "$.combinaciones[0]." + field);
    }

    [TestMethod]
    [DataRow("curso")]
    [DataRow("grupo")]
    [DataRow("creditos")]
    [DataRow("carrera")]
    [DataRow("area")]
    public void MissingSelectionFieldIsNotDefaulted(string field)
    {
        var row = JsonNode.Parse(ValidRow)!.AsObject();
        row["selecciones"]!.AsArray()[0]!.AsObject().Remove(field);
        ExpectSchema(Document(row.ToJsonString()), "$.combinaciones[0].selecciones[0]." + field);
    }

    [TestMethod]
    [DataRow("[]", "$")]
    [DataRow("null", "$")]
    [DataRow("{\"schemaVersion\":\"3.0\",\"combinaciones\":[]}", "$.schemaVersion")]
    [DataRow("{\"schemaVersion\":1.0,\"combinaciones\":[]}", "$.schemaVersion")]
    [DataRow("{\"schemaVersion\":null,\"combinaciones\":[]}", "$.schemaVersion")]
    [DataRow("{\"schemaVersion\":\"1.0 \",\"combinaciones\":[]}", "$.schemaVersion")]
    [DataRow("{\"schemaVersion\":\"1.0\",\"combinaciones\":null}", "$.combinaciones")]
    [DataRow("{\"schemaVersion\":\"1.0\",\"combinaciones\":{}}", "$.combinaciones")]
    [DataRow("{\"schemaVersion\":\"1.0\",\"combinaciones\":[null]}", "$.combinaciones[0]")]
    [DataRow("{\"schemaVersion\":\"1.0\",\"schemaVersion\":\"1.0\",\"combinaciones\":[]}", "$.schemaVersion")]
    [DataRow("{\"SchemaVersion\":\"1.0\",\"combinaciones\":[]}", "$.schemaVersion")]
    public void InvalidRootIsSchemaError(string json, string location) => ExpectSchema(json, location);

    [TestMethod]
    [DataRow("selecciones", "null")]
    [DataRow("selecciones", "{}")]
    [DataRow("creditosTotales", "-1")]
    [DataRow("creditosTotales", "1.0")]
    [DataRow("creditosTotales", "2147483648")]
    [DataRow("creditosTotales", "\"0\"")]
    [DataRow("creditosTotales", "1")]
    [DataRow("cumple", "null")]
    [DataRow("cumple", "\"true\"")]
    [DataRow("cumple", "false")]
    [DataRow("razon", "{}")]
    [DataRow("razon", "\"null\"")]
    public void InvalidEvaluationFieldIsSchemaError(string field, string replacement)
    {
        var row = JsonNode.Parse(ValidRow)!.AsObject();
        row[field] = JsonNode.Parse(replacement);
        string location = field == "cumple" && replacement == "false" ? "razon" : field;
        ExpectSchema(Document(row.ToJsonString()), "$.combinaciones[0]." + location);
    }

    [TestMethod]
    [DataRow("curso", "null")]
    [DataRow("curso", "\" \"")]
    [DataRow("curso", "3")]
    [DataRow("grupo", "0")]
    [DataRow("grupo", "-1")]
    [DataRow("grupo", "2.0")]
    [DataRow("grupo", "\"2\"")]
    [DataRow("grupo", "2147483648")]
    [DataRow("creditos", "-1")]
    [DataRow("creditos", "null")]
    [DataRow("creditos", "0.5")]
    [DataRow("creditos", "2147483648")]
    [DataRow("carrera", "\"\"")]
    [DataRow("area", "false")]
    public void InvalidSelectionFieldIsSchemaError(string field, string replacement)
    {
        var row = JsonNode.Parse(ValidRow)!.AsObject();
        row["selecciones"]!.AsArray()[0]!.AsObject()[field] = JsonNode.Parse(replacement);
        ExpectSchema(Document(row.ToJsonString()), "$.combinaciones[0].selecciones[0]." + field);
    }

    [TestMethod]
    [DataRow("null")]
    [DataRow("[]")]
    [DataRow("{}")]
    [DataRow("{\"codigo\":\"OTRO\"}")]
    [DataRow("{\"codigo\":\"balance_carrera\",\"carrera\":\"c\"}")]
    [DataRow("{\"codigo\":\"BALANCE_CARRERA\"}")]
    [DataRow("{\"codigo\":\"BALANCE_CARRERA\",\"carrera\":null}")]
    [DataRow("{\"codigo\":\"LIMITE_AREA\",\"area\":\" \"}")]
    [DataRow("{\"codigo\":\"INCOMPATIBILIDAD\",\"cursoA\":\"C\"}")]
    [DataRow("{\"codigo\":\"INCOMPATIBILIDAD\",\"cursoA\":\"C\",\"cursoB\":2}")]
    [DataRow("{\"codigo\":\"LIMITE_AREA\",\"area\":\"a\",\"area\":\"b\"}")]
    public void RejectedRowRequiresKnownCompleteReason(string reason)
    {
        string row = "{\"selecciones\":[],\"creditosTotales\":0,\"cumple\":false,\"razon\":" + reason + "}";
        ExpectSchema(Document(row), "$.combinaciones[0].razon");
    }

    [TestMethod]
    public void RejectsDuplicateConsumedFieldsAndDoesNotReturnPartialData()
    {
        string duplicate = ValidRow.Replace("\"grupo\":2", "\"grupo\":2,\"grupo\":3");
        ExpectSchema(Document(ValidRow, duplicate), "$.combinaciones[1].selecciones[0].grupo");
        string missingEvaluation = """{"selecciones":[],"creditosTotales":0}""";
        ExpectSchema(Document(ValidRow, missingEvaluation), "$.combinaciones[1].cumple");
        ExpectSchema(Document(ValidRow, "null"), "$.combinaciones[1]");
        ExpectSchema(Document(ValidRow.Replace(ValidSelection, "null")), "$.combinaciones[0].selecciones[0]");
        // Salida de Racket sin evaluación: ni versión compatible ni campos de política.
        ExpectSchema("""{"schemaVersion":"2.0","combinaciones":[{"selecciones":[],"creditosTotales":0}]}""", "$.schemaVersion");
    }

    [TestMethod]
    public void SafeCreditSumAcceptsIntMaxAndRejectsWrappedTotal()
    {
        string selection = ValidSelection.Replace("\"creditos\":0", "\"creditos\":2147483647");
        string valid = ValidRow.Replace(ValidSelection, selection).Replace("\"creditosTotales\":0", "\"creditosTotales\":2147483647");
        WithFile(Document(valid), path => Assert.AreEqual(int.MaxValue, reader.Read(path)[0].TotalCredits));
        // 2147483647 + 2147483647 + 2 = 4294967296; un int sin checked daría 0.
        string overflow = ValidRow.Replace(ValidSelection, selection + "," + selection + "," + ValidSelection.Replace("\"creditos\":0", "\"creditos\":2"));
        ExpectSchema(Document(overflow), "$.combinaciones[0].creditosTotales");
        ExpectSchema(Document(EmptyRow.Replace("\"creditosTotales\":0", "\"creditosTotales\":1")), "$.combinaciones[0].creditosTotales");
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("{")]
    [DataRow("{\"schemaVersion\":\"1.0\",\"combinaciones\":[")]
    [DataRow("{\"schemaVersion\":\"1.0\",\"combinaciones\":[],}")]
    public void InvalidJsonIsSyntaxError(string json)
    {
        WithFile(json, path =>
        {
            var ex = Assert.ThrowsExactly<DataLoadException>(() => reader.Read(path));
            Assert.AreEqual(DataLoadException.JsonSyntax, ex.Code);
            Assert.AreEqual(path, ex.FilePath);
            Assert.IsInstanceOfType<JsonException>(ex.InnerException);
        });
    }

    [TestMethod]
    public void Utf8BomIsAcceptedAndInvalidUtf8IsNotReplaced()
    {
        WithFile(Document(ValidRow), path =>
        {
            File.WriteAllText(path, Document(ValidRow), new UTF8Encoding(true));
            Assert.AreEqual("Área_Ñ", reader.Read(path)[0].Selections[0].Area);
            byte[] invalid = Encoding.UTF8.GetBytes(Document(ValidRow));
            int offset = Array.IndexOf(invalid, (byte)0xC3); // primer byte de Á
            Assert.IsGreaterThanOrEqualTo(0, offset);
            invalid[offset] = 0xFF;
            File.WriteAllBytes(path, invalid);
            var ex = Assert.ThrowsExactly<DataLoadException>(() => reader.Read(path));
            Assert.AreEqual(DataLoadException.JsonSyntax, ex.Code);
            Assert.IsInstanceOfType<DecoderFallbackException>(ex.InnerException);
        });
    }

    [TestMethod]
    public void FileNotFoundAndDirectoryAreIoErrors()
    {
        string missing = Path.Combine(Path.GetTempPath(), $"cemestre-missing-{Guid.NewGuid():N}.json");
        foreach (string path in new[] { missing, Path.GetTempPath() })
        {
            var ex = Assert.ThrowsExactly<DataLoadException>(() => reader.Read(path));
            Assert.AreEqual(DataLoadException.InputIo, ex.Code);
            Assert.AreEqual(path, ex.FilePath);
            Assert.IsNotNull(ex.InnerException);
        }
    }

    [TestMethod]
    public void BlankPathIsAnArgumentError()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => reader.Read(null!));
        Assert.ThrowsExactly<ArgumentException>(() => reader.Read(" "));
    }
}
