namespace CEmestre.Core.Domain;

/// <summary>
/// Un curso con el grupo elegido en una combinación.
/// El grupo debe ser la misma instancia contenida en Course.Groups (no basta el número).
/// </summary>
public sealed class CourseSelection
{
    public CourseSelection(Course course, CourseGroup group)
    {
        ArgumentNullException.ThrowIfNull(course);
        ArgumentNullException.ThrowIfNull(group);

        bool belongs = false;
        foreach (CourseGroup candidate in course.Groups)
        {
            if (ReferenceEquals(candidate, group))
            {
                belongs = true;
                break;
            }
        }
        if (!belongs)
            throw new ArgumentException($"El grupo {group.Number} no pertenece al curso {course.Code}.", nameof(group));
        if (group.Blocks.Count == 0)
            throw new ArgumentException($"El grupo {group.Number} de {course.Code} no tiene sesiones y no puede seleccionarse.", nameof(group));

        Course = course;
        Group = group;
    }

    public Course Course { get; }
    public CourseGroup Group { get; }
    public int Credits => Course.Credits;
    public string Career => Course.Career;
    public string Area => Course.Area;
}
