namespace Problem3;

public enum LogLevel : byte
{
    Info,
    Warning,
    Error,
    Debug
}

public sealed record LogRecord
{
    public DateOnly Date { get; init; }
    public string Time { get; init; } = null!;
    public LogLevel LogLevel { get; init; }
    public string Method
    {
        get;
        init
        {
            if (!string.IsNullOrEmpty(value))
                field = value;
        }
    } = "DEFAULT";
    public string Message { get; init; } = null!;
}
