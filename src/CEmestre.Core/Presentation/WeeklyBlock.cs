using CEmestre.Core.Domain;

namespace CEmestre.Core.Presentation;

/// <summary>Bloque listo para dibujar en el horario semanal. Sin coordenadas ni colores.</summary>
public sealed class WeeklyBlock
{
    public WeeklyBlock(WeekDay day, int startMinute, int endMinute, string courseCode, string courseName, int groupNumber)
    {
        if (!Enum.IsDefined(day))
            throw new ArgumentOutOfRangeException(nameof(day), day, "El día no es un valor válido de WeekDay.");
        if (startMinute < 0 || startMinute >= ScheduleBlock.MinutesPerDay)
            throw new ArgumentOutOfRangeException(nameof(startMinute), startMinute, "El inicio debe estar entre 0 y 1439.");
        if (endMinute <= startMinute || endMinute >= ScheduleBlock.MinutesPerDay)
            throw new ArgumentOutOfRangeException(nameof(endMinute), endMinute, "El fin debe ser mayor que el inicio y menor que 1440.");
        ArgumentException.ThrowIfNullOrWhiteSpace(courseCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(courseName);
        if (groupNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(groupNumber), groupNumber, "El número de grupo debe ser positivo.");

        Day = day;
        StartMinute = startMinute;
        EndMinute = endMinute;
        CourseCode = courseCode;
        CourseName = courseName;
        GroupNumber = groupNumber;
    }

    public WeekDay Day { get; }
    public int StartMinute { get; }
    public int EndMinute { get; }
    public string CourseCode { get; }
    public string CourseName { get; }
    public int GroupNumber { get; }
}
