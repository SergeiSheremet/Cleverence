using System.Text.RegularExpressions;

namespace Problem3.Implemetation;

public partial class PipeSeparatedLogFormatter : RegexBasedLogFormatter
{
    protected override Regex Pattern => PipedLogRegex();

    [GeneratedRegex(@"^(?<date>\d{4}-\d{2}-\d{2})\s(?<time>(?:[01]\d|2[0-3]):[0-5]\d:[0-5]\d(?:\.\d{1,7})?)\|(?<level>INFO|WARN|ERROR|DEBUG)\|(?<eventId>\d+)\|(?<method>[^|]+)\|(?<message>.+)$")]
    private static partial Regex PipedLogRegex();

    public override string ToString(LogRecord record) => $"{record.Date:yyyy-MM-dd} {record.Time}|{record.LogLevel.ToShortUpperString()}|11|{record.Method}|{record.Message}";

    protected override bool TryParseLogLevel(string line, out LogLevel level) => LogLevel.TryParseShortUpperName(line, out level);
}
