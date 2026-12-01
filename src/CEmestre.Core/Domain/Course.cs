namespace CEmestre.Core.Domain;

/// <summary>Curso del catálogo de C. Los textos se conservan exactos (sin trim ni cambio de caso).</summary>
public sealed class Course
{
    public Course(string code, string name, int credits, string career, string area, IReadOnlyList<CourseGroup> groups)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(career);
        ArgumentException.ThrowIfNullOrWhiteSpace(area);
        if (credits < 0)
            throw new ArgumentOutOfRangeException(nameof(credits), credits, "Los créditos no pueden ser negativos.");

        IReadOnlyList<CourseGroup> copy = DomainGuard.CopyWithoutNulls(groups, nameof(groups));
        var seen = new HashSet<int>();
        foreach (CourseGroup group in copy)
        {
            if (!seen.Add(group.Number))
                throw new ArgumentException($"El curso {code} tiene el grupo {group.Number} repetido.", nameof(groups));
        }

        Code = code;
        Name = name;
        Credits = credits;
        Career = career;
        Area = area;
        Groups = copy;
    }

    public string Code { get; }
    public string Name { get; }
    public int Credits { get; }
    public string Career { get; }
    public string Area { get; }
    public IReadOnlyList<CourseGroup> Groups { get; }
}
