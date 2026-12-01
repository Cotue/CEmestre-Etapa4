using System.Globalization;
using System.Text.Json;
using CEmestre.Core.Domain;

namespace CEmestre.Core.IO;

///lee el catalogo generado por el json
internal sealed class CatalogJsonReader
{
    private const string ExpectedSchemaVersion = "3.0";

    internal IReadOnlyList<Course> Read(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new DataLoadException(DataLoadException.InputIo, path ?? string.Empty, "La ruta del catálogo está vacía.");

        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            throw new DataLoadException(DataLoadException.InputIo, path, $"No se pudo leer el archivo del catálogo '{path}': {ex.Message}", ex);
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException ex)
        {
            throw new DataLoadException(DataLoadException.JsonSyntax, path, $"El catálogo '{path}' tiene sintaxis JSON inválida: {ex.Message}", ex);
        }

        using (document)
        {
            JsonElement root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                throw new DataLoadException(DataLoadException.Schema, path, "La raíz del catálogo debe ser un objeto JSON.");

            string version = ReadRequiredString(root, "schemaVersion", path, "la raíz");
            if (!string.Equals(version, ExpectedSchemaVersion, StringComparison.Ordinal))
                throw new DataLoadException(DataLoadException.Schema, path, $"Versión de esquema '{version}' no soportada; se esperaba '{ExpectedSchemaVersion}'.");

            JsonElement coursesElement = ReadRequiredArray(root, "cursos", path, "la raíz");

            var courses = new List<Course>();
            var seenCourseCodes = new HashSet<string>(StringComparer.Ordinal);
            int courseIndex = 0;

            foreach (JsonElement courseElement in coursesElement.EnumerateArray())
            {
                Course course = ParseCourse(courseElement, courseIndex, path);
                if (!seenCourseCodes.Add(course.Code))
                    throw new DataLoadException(DataLoadException.Reference, path, $"El curso '{course.Code}' (índice {courseIndex}) está duplicado en el catálogo.");

                courses.Add(course);
                courseIndex++;
            }

            return courses;
        }
    }

    private static Course ParseCourse(JsonElement element, int courseIndex, string path)
    {
        string context = $"curso en índice {courseIndex}";
        if (element.ValueKind != JsonValueKind.Object)
            throw new DataLoadException(DataLoadException.Schema, path, $"El elemento en {context} debe ser un objeto.");

        string code = ReadRequiredString(element, "codigo", path, context);
        context = $"curso '{code}' (índice {courseIndex})";

        string name = ReadRequiredString(element, "nombre", path, context);
        int credits = ReadRequiredInt(element, "creditos", path, context);
        if (credits < 0)
            throw new DataLoadException(DataLoadException.Schema, path, $"Los créditos de {context} no pueden ser negativos ({credits}).");

        string career = ReadRequiredString(element, "carrera", path, context);
        string area = ReadRequiredString(element, "area", path, context);
        JsonElement groupsElement = ReadRequiredArray(element, "grupos", path, context);

        var groups = new List<CourseGroup>();
        var seenGroupNumbers = new HashSet<int>();
        int groupIndex = 0;

        foreach (JsonElement groupElement in groupsElement.EnumerateArray())
        {
            CourseGroup group = ParseGroup(groupElement, groupIndex, code, path);
            if (!seenGroupNumbers.Add(group.Number))
                throw new DataLoadException(DataLoadException.Reference, path, $"El curso '{code}' tiene el grupo {group.Number} duplicado.");

            groups.Add(group);
            groupIndex++;
        }

        try
        {
            return new Course(code, name, credits, career, area, groups);
        }
        catch (ArgumentException ex)
        {
            throw new DataLoadException(DataLoadException.Schema, path, $"Datos inválidos en {context}: {ex.Message}", ex);
        }
    }

    private static CourseGroup ParseGroup(JsonElement element, int groupIndex, string courseCode, string path)
    {
        string context = $"grupo en índice {groupIndex} del curso '{courseCode}'";
        if (element.ValueKind != JsonValueKind.Object)
            throw new DataLoadException(DataLoadException.Schema, path, $"El {context} debe ser un objeto.");

        int number = ReadRequiredInt(element, "numero", path, context);
        if (number <= 0)
            throw new DataLoadException(DataLoadException.Schema, path, $"El número de grupo en {context} debe ser positivo ({number}).");

        context = $"grupo {number} del curso '{courseCode}'";
        JsonElement schedulesElement = ReadRequiredArray(element, "horarios", path, context);

        var blocks = new List<ScheduleBlock>();
        int blockIndex = 0;

        foreach (JsonElement scheduleElement in schedulesElement.EnumerateArray())
        {
            blocks.Add(ParseScheduleBlock(scheduleElement, blockIndex, courseCode, number, path));
            blockIndex++;
        }

        try
        {
            return new CourseGroup(number, blocks);
        }
        catch (ArgumentException ex)
        {
            throw new DataLoadException(DataLoadException.Schema, path, $"Datos inválidos en {context}: {ex.Message}", ex);
        }
    }

    private static ScheduleBlock ParseScheduleBlock(JsonElement element, int blockIndex, string courseCode, int groupNumber, string path)
    {
        string context = $"horario {blockIndex} del grupo {groupNumber} en curso '{courseCode}'";
        if (element.ValueKind != JsonValueKind.Object)
            throw new DataLoadException(DataLoadException.Schema, path, $"El {context} debe ser un objeto.");

        string dayText = ReadRequiredString(element, "dia", path, context);
        WeekDay day = ParseWeekDay(dayText, path, context);

        string startText = ReadRequiredString(element, "inicio", path, context);
        string endText = ReadRequiredString(element, "fin", path, context);

        int startMinute = ParseTimeToMinutes(startText, "inicio", path, context);
        int endMinute = ParseTimeToMinutes(endText, "fin", path, context);

        if (endMinute <= startMinute)
            throw new DataLoadException(DataLoadException.Schedule, path, $"Intervalo inválido en {context}: inicio '{startText}' debe ser menor que fin '{endText}'.");

        try
        {
            return new ScheduleBlock(day, startMinute, endMinute);
        }
        catch (ArgumentException ex)
        {
            throw new DataLoadException(DataLoadException.Schedule, path, $"Horario inválido en {context}: {ex.Message}", ex);
        }
    }

    private static WeekDay ParseWeekDay(string dayText, string path, string context)
    {
        return dayText switch
        {
            "LUN" => WeekDay.Monday,
            "MAR" => WeekDay.Tuesday,
            "MIE" => WeekDay.Wednesday,
            "JUE" => WeekDay.Thursday,
            "VIE" => WeekDay.Friday,
            "SAB" => WeekDay.Saturday,
            _ => throw new DataLoadException(DataLoadException.Schedule, path, $"Día '{dayText}' inválido en {context}.")
        };
    }

    private static int ParseTimeToMinutes(string timeText, string fieldName, string path, string context)
    {
        if (timeText.Length != 5 || timeText[2] != ':')
            throw new DataLoadException(DataLoadException.Schedule, path, $"Hora '{timeText}' inválida en '{fieldName}' de {context}; se esperaba HH:mm.");

        if (!int.TryParse(timeText.AsSpan(0, 2), NumberStyles.None, CultureInfo.InvariantCulture, out int hours) ||
            !int.TryParse(timeText.AsSpan(3, 2), NumberStyles.None, CultureInfo.InvariantCulture, out int minutes))
        {
            throw new DataLoadException(DataLoadException.Schedule, path, $"Hora '{timeText}' inválida en '{fieldName}' de {context}.");
        }

        if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59)
            throw new DataLoadException(DataLoadException.Schedule, path, $"Hora fuera de rango '{timeText}' en '{fieldName}' de {context}.");

        return (hours * 60) + minutes;
    }

    private static string ReadRequiredString(JsonElement parent, string propertyName, string path, string context)
    {
        if (!parent.TryGetProperty(propertyName, out JsonElement prop))
            throw new DataLoadException(DataLoadException.Schema, path, $"Falta el campo obligatorio '{propertyName}' en {context}.");

        if (prop.ValueKind != JsonValueKind.String)
            throw new DataLoadException(DataLoadException.Schema, path, $"El campo '{propertyName}' en {context} debe ser string.");

        string value = prop.GetString()!;
        if (string.IsNullOrWhiteSpace(value))
            throw new DataLoadException(DataLoadException.Schema, path, $"El campo '{propertyName}' en {context} no puede estar en blanco.");

        return value;
    }

    private static int ReadRequiredInt(JsonElement parent, string propertyName, string path, string context)
    {
        if (!parent.TryGetProperty(propertyName, out JsonElement prop))
            throw new DataLoadException(DataLoadException.Schema, path, $"Falta el campo obligatorio '{propertyName}' en {context}.");

        if (prop.ValueKind != JsonValueKind.Number || !prop.TryGetInt32(out int value))
            throw new DataLoadException(DataLoadException.Schema, path, $"El campo '{propertyName}' en {context} debe ser un entero.");

        return value;
    }

    private static JsonElement ReadRequiredArray(JsonElement parent, string propertyName, string path, string context)
    {
        if (!parent.TryGetProperty(propertyName, out JsonElement prop))
            throw new DataLoadException(DataLoadException.Schema, path, $"Falta el campo obligatorio '{propertyName}' en {context}.");

        if (prop.ValueKind != JsonValueKind.Array)
            throw new DataLoadException(DataLoadException.Schema, path, $"El campo '{propertyName}' en {context} debe ser un arreglo.");

        return prop;
    }
}