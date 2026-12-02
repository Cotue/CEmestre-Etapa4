namespace CEmestre.Core.Domain;

/// <summary>
/// Una sesión de clase en un día, como intervalo [inicio, fin) en minutos desde medianoche.
/// No cruza medianoche y no se redondea.
/// </summary>
public sealed class ScheduleBlock
{
    public const int MinutesPerDay = 1440;

    public ScheduleBlock(WeekDay day, int startMinute, int endMinute)
    {
        if (!Enum.IsDefined(day))
            throw new ArgumentOutOfRangeException(nameof(day), day, "El día no es un valor válido de WeekDay.");
        if (startMinute < 0 || startMinute >= MinutesPerDay)
            throw new ArgumentOutOfRangeException(nameof(startMinute), startMinute, "El inicio debe estar entre 0 y 1439.");
        if (endMinute <= startMinute || endMinute >= MinutesPerDay)
            throw new ArgumentOutOfRangeException(nameof(endMinute), endMinute, "El fin debe ser mayor que el inicio y menor que 1440.");

        Day = day;
        StartMinute = startMinute;
        EndMinute = endMinute;
    }

    public WeekDay Day { get; }
    public int StartMinute { get; }
    public int EndMinute { get; }
    public int DurationMinutes => EndMinute - StartMinute;
}
