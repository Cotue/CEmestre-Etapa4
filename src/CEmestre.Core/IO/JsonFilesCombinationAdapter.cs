using CEmestre.Core.Domain;
using CEmestre.Core.IO.Models;

namespace CEmestre.Core.IO;

/// <summary>
/// Adapta el catálogo de C y las evaluaciones de Prolog al dominio común.
/// Los archivos deben corresponder a la misma corrida; no se reevaluan políticas.
/// </summary>
public sealed class JsonFilesCombinationAdapter : ICombinationSource
{
    private readonly CatalogJsonReader catalogReader = new();
    private readonly EvaluationJsonReader evaluationReader = new();

    public CombinationDataset Load(string catalogPath, string evaluationPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(catalogPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(evaluationPath);

        IReadOnlyList<Course> courses = catalogReader.Read(catalogPath);
        var index = BuildIndex(courses, catalogPath);
        IReadOnlyList<EvaluationRow> evaluations = evaluationReader.Read(evaluationPath);
        var combinations = new List<Combination>(evaluations.Count);

        foreach (EvaluationRow row in evaluations)
        {
            int ordinal = combinations.Count + 1;
            var selections = new List<CourseSelection>(row.Selections.Count);
            foreach (SelectionRow selection in row.Selections)
            {
                selections.Add(ResolveSelection(selection, index, evaluationPath,
                    ordinal, selections.Count + 1));
            }

            combinations.Add(new Combination(ordinal, selections, row.TotalCredits,
                row.IsAccepted, row.Reason));
        }

        // No se publica ningún resultado hasta que todas las filas sean válidas.
        return new CombinationDataset(combinations);
    }

    private static Dictionary<(string CourseCode, int GroupNumber), (Course Course, CourseGroup Group)>
        BuildIndex(IReadOnlyList<Course> courses, string catalogPath)
    {
        // La igualdad predeterminada de la tupla usa igualdad ordinal para string.
        var index = new Dictionary<(string CourseCode, int GroupNumber), (Course Course, CourseGroup Group)>();
        foreach (Course course in courses)
        {
            foreach (CourseGroup group in course.Groups)
            {
                if (!index.TryAdd((course.Code, group.Number), (course, group)))
                    throw new DataLoadException(DataLoadException.Reference, catalogPath,
                        $"Clave ambigua en el catálogo: curso '{course.Code}', grupo {group.Number}.");
            }
        }
        return index;
    }

    private static CourseSelection ResolveSelection(SelectionRow selection,
        Dictionary<(string CourseCode, int GroupNumber), (Course Course, CourseGroup Group)> index,
        string evaluationPath, int ordinal, int selectionNumber)
    {
        string context = $"Combinación {ordinal}, selección {selectionNumber}, " +
            $"curso '{selection.CourseCode}', grupo {selection.GroupNumber}";

        if (!index.TryGetValue((selection.CourseCode, selection.GroupNumber), out var entry))
            throw new DataLoadException(DataLoadException.Reference, evaluationPath,
                $"{context}: referencia no encontrada en el catálogo.");

        Course course = entry.Course;
        CourseGroup group = entry.Group;

        if (selection.Credits != course.Credits)
            throw new DataLoadException(DataLoadException.Reference, evaluationPath,
                $"{context}: créditos distintos (Prolog: {selection.Credits}, catálogo: {course.Credits}).");
        if (!string.Equals(selection.Career, course.Career, StringComparison.Ordinal))
            throw new DataLoadException(DataLoadException.Reference, evaluationPath,
                $"{context}: carrera distinta (Prolog: '{selection.Career}', catálogo: '{course.Career}').");
        if (!string.Equals(selection.Area, course.Area, StringComparison.Ordinal))
            throw new DataLoadException(DataLoadException.Reference, evaluationPath,
                $"{context}: área distinta (Prolog: '{selection.Area}', catálogo: '{course.Area}').");
        if (group.Blocks.Count == 0)
            throw new DataLoadException(DataLoadException.Schedule, evaluationPath,
                $"{context}: el grupo seleccionado no tiene bloques horarios.");

        return new CourseSelection(course, group);
    }
}
