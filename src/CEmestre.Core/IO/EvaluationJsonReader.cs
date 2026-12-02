using System.Security;
using System.Text;
using System.Text.Json;
using CEmestre.Core.Domain;
using CEmestre.Core.IO.Models;

namespace CEmestre.Core.IO;

/// <summary>Lee el resultado de Prolog 1.0 sin reevaluar políticas ni consultar el catálogo.</summary>
internal sealed class EvaluationJsonReader
{
    internal IReadOnlyList<EvaluationRow> Read(string path)
    {
        // DataLoadException exige una ruta no blanca; una ruta ausente es un error de llamada.
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
            or ArgumentException or NotSupportedException or SecurityException)
        {
            throw new DataLoadException(DataLoadException.InputIo, path,
                "No se pudo leer el archivo de evaluación.", ex);
        }

        try
        {
            // UTF-8 estricto, con o sin BOM. No sustituir bytes inválidos por caracteres de reemplazo.
            int offset = bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }) ? 3 : 0;
            string json = new UTF8Encoding(false, true).GetString(bytes, offset, bytes.Length - offset);
            using JsonDocument document = JsonDocument.Parse(json);
            return ReadDocument(document.RootElement, path);
        }
        catch (Exception ex) when (ex is JsonException or DecoderFallbackException)
        {
            throw new DataLoadException(DataLoadException.JsonSyntax, path,
                "JSON de evaluación inválido o truncado.", ex);
        }
    }

    private static IReadOnlyList<EvaluationRow> ReadDocument(JsonElement root, string path)
    {
        const string location = "$";
        string version = ReadText(root, "schemaVersion", path, location);
        if (!string.Equals(version, "1.0", StringComparison.Ordinal))
            throw SchemaError(path, "$.schemaVersion", "se esperaba la versión 1.0.");

        JsonElement combinations = ReadArray(root, "combinaciones", path, location);
        var rows = new List<EvaluationRow>(combinations.GetArrayLength());
        foreach (JsonElement combination in combinations.EnumerateArray())
        {
            rows.Add(ReadEvaluation(combination, path, $"$.combinaciones[{rows.Count}]"));
        }
        return Array.AsReadOnly(rows.ToArray());
    }

    private static EvaluationRow ReadEvaluation(JsonElement value, string path, string location)
    {
        JsonElement selections = ReadArray(value, "selecciones", path, location);
        int totalCredits = ReadInteger(value, "creditosTotales", 0, path, location);
        bool isAccepted = ReadBoolean(value, "cumple", path, location);
        JsonElement reasonValue = Required(value, "razon", path, location);
        RejectionReason? reason = ReadReason(reasonValue, isAccepted, path, $"{location}.razon");

        var rows = new List<SelectionRow>(selections.GetArrayLength());
        long sum = 0;
        foreach (JsonElement selection in selections.EnumerateArray())
        {
            SelectionRow row = ReadSelection(selection, path, $"{location}.selecciones[{rows.Count}]");
            sum += row.Credits;
            rows.Add(row);
        }

        // Integridad del dato, no una evaluación de límites académicos.
        if (sum != totalCredits)
            throw SchemaError(path, $"{location}.creditosTotales",
                $"el total declarado ({totalCredits}) no coincide con la suma ({sum}).");

        return new EvaluationRow(rows, totalCredits, isAccepted, reason);
    }

    private static SelectionRow ReadSelection(JsonElement value, string path, string location)
    {
        return new SelectionRow(
            ReadText(value, "curso", path, location),
            ReadInteger(value, "grupo", 1, path, location),
            ReadInteger(value, "creditos", 0, path, location),
            ReadText(value, "carrera", path, location),
            ReadText(value, "area", path, location));
    }

    private static RejectionReason? ReadReason(JsonElement value, bool isAccepted,
        string path, string location)
    {
        if (isAccepted)
        {
            if (value.ValueKind != JsonValueKind.Null)
                throw SchemaError(path, location, "una combinación aceptada requiere null explícito.");
            return null;
        }

        string code = ReadText(value, "codigo", path, location);
        return code switch
        {
            "BALANCE_CARRERA" => RejectionReason.ForCareerBalance(
                ReadText(value, "carrera", path, location)),
            "LIMITE_AREA" => RejectionReason.ForAreaLimit(
                ReadText(value, "area", path, location)),
            "INCOMPATIBILIDAD" => RejectionReason.ForIncompatibility(
                ReadText(value, "cursoA", path, location), ReadText(value, "cursoB", path, location)),
            _ => throw SchemaError(path, $"{location}.codigo", "código de razón no reconocido.")
        };
    }

    // Solo los campos consumidos son obligatorios y deben aparecer exactamente una vez.
    // Las propiedades adicionales ajenas al contrato no se interpretan.
    private static JsonElement Required(JsonElement obj, string name, string path, string location)
    {
        if (obj.ValueKind != JsonValueKind.Object)
            throw SchemaError(path, location, "se esperaba un objeto JSON.");

        JsonElement result = default;
        bool found = false;
        foreach (JsonProperty property in obj.EnumerateObject())
        {
            bool matches;
            try
            {
                matches = property.NameEquals(name);
            }
            catch (InvalidOperationException ex)
            {
                throw new DataLoadException(DataLoadException.Schema, path,
                    $"{location}: nombre de propiedad JSON inválido.", ex);
            }
            if (!matches)
                continue;
            if (found)
                throw SchemaError(path, $"{location}.{name}", "campo obligatorio duplicado.");
            result = property.Value;
            found = true;
        }
        if (!found)
            throw SchemaError(path, $"{location}.{name}", "campo obligatorio ausente.");
        return result;
    }

    private static string ReadText(JsonElement obj, string name, string path, string location)
    {
        JsonElement value = Required(obj, name, path, location);
        if (value.ValueKind != JsonValueKind.String)
            throw SchemaError(path, $"{location}.{name}", "se esperaba un string no blanco.");

        string? text;
        try
        {
            text = value.GetString();
        }
        catch (InvalidOperationException ex)
        {
            throw new DataLoadException(DataLoadException.Schema, path,
                $"{location}.{name}: texto JSON inválido.", ex);
        }
        if (string.IsNullOrWhiteSpace(text))
            throw SchemaError(path, $"{location}.{name}", "se esperaba un string no blanco.");
        return text;
    }

    private static int ReadInteger(JsonElement obj, string name, int minimum,
        string path, string location)
    {
        JsonElement value = Required(obj, name, path, location);
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out int number) || number < minimum)
            throw SchemaError(path, $"{location}.{name}",
                $"se esperaba un entero Int32 mayor o igual que {minimum}.");
        return number;
    }

    private static bool ReadBoolean(JsonElement obj, string name, string path, string location)
    {
        JsonElement value = Required(obj, name, path, location);
        if (value.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
            throw SchemaError(path, $"{location}.{name}", "se esperaba un booleano.");
        return value.GetBoolean();
    }

    private static JsonElement ReadArray(JsonElement obj, string name, string path, string location)
    {
        JsonElement value = Required(obj, name, path, location);
        if (value.ValueKind != JsonValueKind.Array)
            throw SchemaError(path, $"{location}.{name}", "se esperaba un array.");
        return value;
    }

    private static DataLoadException SchemaError(string path, string location, string message)
        => new(DataLoadException.Schema, path, $"{location}: {message}");
}
