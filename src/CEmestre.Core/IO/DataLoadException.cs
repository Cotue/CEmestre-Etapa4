namespace CEmestre.Core.IO;

/// <summary>Error estructural al cargar los archivos de entrada. Nunca representa un rechazo académico.</summary>
public sealed class DataLoadException : Exception
{
    public const string InputIo = "E4_INPUT_IO";
    public const string JsonSyntax = "E4_JSON_SYNTAX";
    public const string Schema = "E4_SCHEMA";
    public const string Reference = "E4_REFERENCE";
    public const string Schedule = "E4_SCHEDULE";

    public DataLoadException(string code, string filePath, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        Code = code;
        FilePath = filePath;
    }

    public string Code { get; }
    public string FilePath { get; }
}
