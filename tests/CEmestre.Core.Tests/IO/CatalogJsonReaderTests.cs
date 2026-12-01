using CEmestre.Core.Domain;
using CEmestre.Core.IO;

namespace CEmestre.Core.Tests.IO;

[TestClass]
public sealed class CatalogJsonReaderTests
{
    private readonly CatalogJsonReader _reader = new();

    private static string GetRealCatalogPath() =>
        Path.Combine(AppContext.BaseDirectory, "fixtures", "real", "salida.json");

    private string WriteTempJson(string content)
    {
        string tempPath = Path.Combine(Path.GetTempPath(), $"cemestre_cat_{Guid.NewGuid():N}.json");
        File.WriteAllText(tempPath, content);
        return tempPath;
    }

    private void AssertThrowsCode(string jsonContent, string expectedCode)
    {
        string path = WriteTempJson(jsonContent);
        try
        {
            var ex = Assert.ThrowsExactly<DataLoadException>(() => _reader.Read(path));
            Assert.AreEqual(expectedCode, ex.Code);
            Assert.AreEqual(path, ex.FilePath);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void LeeCatalogoRealYConservaMetadatosYHorariosExactos()
    {
        string path = GetRealCatalogPath();
        IReadOnlyList<Course> courses = _reader.Read(path);

        Assert.HasCount(61, courses);

        Course ce1101 = courses.Single(c => c.Code == "CE1101");
        Assert.AreEqual("introducción a la programación", ce1101.Name);
        Assert.AreEqual(3, ce1101.Credits);
        Assert.AreEqual("computadores", ce1101.Career);
        Assert.AreEqual("computadores", ce1101.Area);

        CourseGroup g1 = ce1101.Groups.Single(g => g.Number == 1);
        Assert.HasCount(2, g1.Blocks);
        Assert.IsTrue(g1.Blocks.Any(b => b.Day == WeekDay.Thursday && b.StartMinute == 450 && b.EndMinute == 560));
        Assert.IsTrue(g1.Blocks.Any(b => b.Day == WeekDay.Tuesday && b.StartMinute == 450 && b.EndMinute == 560));

        Course cs1502 = courses.Single(c => c.Code == "CS1502");
        Assert.AreEqual("introducción a la técnica ciencia y tecnología", cs1502.Name);

        Assert.IsTrue(courses.Any(c => c.Credits == 0));
    }

    [TestMethod]
    public void PermiteSabadoYMadrugada()
    {
        const string json = """
        {
          "schemaVersion": "3.0",
          "plan": "IC",
          "cursos": [
            {
              "codigo": "CE9999",
              "nombre": "laboratorio nocturno",
              "creditos": 0,
              "carrera": "computadores",
              "area": "computadores",
              "semestre": 8,
              "grupos": [
                {
                  "numero": 1,
                  "horarios": [
                    { "dia": "SAB", "inicio": "00:30", "fin": "02:20" }
                  ]
                }
              ]
            }
          ]
        }
        """;

        string path = WriteTempJson(json);
        try
        {
            IReadOnlyList<Course> courses = _reader.Read(path);
            Assert.HasCount(1, courses);
            ScheduleBlock block = courses[0].Groups[0].Blocks[0];
            Assert.AreEqual(WeekDay.Saturday, block.Day);
            Assert.AreEqual(30, block.StartMinute);
            Assert.AreEqual(140, block.EndMinute);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void RechazaArchivoInexistente()
    {
        string missingPath = Path.Combine(Path.GetTempPath(), $"no_existe_{Guid.NewGuid():N}.json");
        var ex = Assert.ThrowsExactly<DataLoadException>(() => _reader.Read(missingPath));
        Assert.AreEqual(DataLoadException.InputIo, ex.Code);
    }

    [TestMethod]
    public void RechazaJsonTruncado()
    {
        AssertThrowsCode("""{"schemaVersion":"3.0","cursos":[""", DataLoadException.JsonSyntax);
    }

    [TestMethod]
    public void RechazaVersionNoSoportada()
    {
        AssertThrowsCode("""{"schemaVersion":"1.0","cursos":[]}""", DataLoadException.Schema);
    }

    [TestMethod]
    public void RechazaSchemaVersionAusente()
    {
        AssertThrowsCode("""{"cursos":[]}""", DataLoadException.Schema);
    }

    [TestMethod]
    public void RechazaCursoSinArea()
    {
        const string json = """
        {
          "schemaVersion": "3.0",
          "cursos": [
            { "codigo": "CE1101", "nombre": "intro", "creditos": 3, "carrera": "computadores", "grupos": [] }
          ]
        }
        """;
        AssertThrowsCode(json, DataLoadException.Schema);
    }

    [TestMethod]
    public void RechazaCreditosComoString()
    {
        const string json = """
        {
          "schemaVersion": "3.0",
          "cursos": [
            { "codigo": "CE1101", "nombre": "intro", "creditos": "3", "carrera": "computadores", "area": "computadores", "grupos": [] }
          ]
        }
        """;
        AssertThrowsCode(json, DataLoadException.Schema);
    }

    [TestMethod]
    public void RechazaCreditosNegativos()
    {
        const string json = """
        {
          "schemaVersion": "3.0",
          "cursos": [
            { "codigo": "CE1101", "nombre": "intro", "creditos": -1, "carrera": "computadores", "area": "computadores", "grupos": [] }
          ]
        }
        """;
        AssertThrowsCode(json, DataLoadException.Schema);
    }

    [TestMethod]
    public void RechazaGrupoCero()
    {
        const string json = """
        {
          "schemaVersion": "3.0",
          "cursos": [
            {
              "codigo": "CE1101",
              "nombre": "intro",
              "creditos": 3,
              "carrera": "computadores",
              "area": "computadores",
              "grupos": [ { "numero": 0, "horarios": [] } ]
            }
          ]
        }
        """;
        AssertThrowsCode(json, DataLoadException.Schema);
    }

    [TestMethod]
    public void RechazaDiaInvalido()
    {
        const string json = """
        {
          "schemaVersion": "3.0",
          "cursos": [
            {
              "codigo": "CE1101",
              "nombre": "intro",
              "creditos": 3,
              "carrera": "computadores",
              "area": "computadores",
              "grupos": [
                { "numero": 1, "horarios": [ { "dia": "DOM", "inicio": "07:30", "fin": "09:20" } ] }
              ]
            }
          ]
        }
        """;
        AssertThrowsCode(json, DataLoadException.Schedule);
    }

    [TestMethod]
    [DataRow("7:30", "09:20")]
    [DataRow("07:30", "24:00")]
    [DataRow("09:20", "07:30")]
    [DataRow("07:30", "07:30")]
    public void RechazaHorasOIntervaloInvalido(string inicio, string fin)
    {
        string json = $$"""
        {
          "schemaVersion": "3.0",
          "cursos": [
            {
              "codigo": "CE1101",
              "nombre": "intro",
              "creditos": 3,
              "carrera": "computadores",
              "area": "computadores",
              "grupos": [
                { "numero": 1, "horarios": [ { "dia": "LUN", "inicio": "{{inicio}}", "fin": "{{fin}}" } ] }
              ]
            }
          ]
        }
        """;
        AssertThrowsCode(json, DataLoadException.Schedule);
    }

    [TestMethod]
    public void RechazaCursoDuplicado()
    {
        const string json = """
        {
          "schemaVersion": "3.0",
          "cursos": [
            { "codigo": "CE1101", "nombre": "intro", "creditos": 3, "carrera": "computadores", "area": "computadores", "grupos": [] },
            { "codigo": "CE1101", "nombre": "intro", "creditos": 3, "carrera": "computadores", "area": "computadores", "grupos": [] }
          ]
        }
        """;
        AssertThrowsCode(json, DataLoadException.Reference);
    }

    [TestMethod]
    public void RechazaGrupoDuplicadoEnMismoCurso()
    {
        const string json = """
        {
          "schemaVersion": "3.0",
          "cursos": [
            {
              "codigo": "CE1101",
              "nombre": "intro",
              "creditos": 3,
              "carrera": "computadores",
              "area": "computadores",
              "grupos": [
                { "numero": 1, "horarios": [] },
                { "numero": 1, "horarios": [] }
              ]
            }
          ]
        }
        """;
        AssertThrowsCode(json, DataLoadException.Reference);
    }
}