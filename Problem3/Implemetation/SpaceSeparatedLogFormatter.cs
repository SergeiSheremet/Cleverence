using System.Text.RegularExpressions;

namespace Problem3.Implemetation;

public partial class SpaceSeparatedLogFormatter : RegexBasedLogFormatter
{
    protected override Regex Pattern => SpaceLogRegex();

    [GeneratedRegex(@"^(?<date>\d{2}\.\d{2}\.\d{4})\s(?<time>(?:[01]\d|2[0-3]):[0-5]\d:[0-5]\d(?:\.\d{1,7})?)\s(?<level>INFORMATION|WARNING|ERROR|DEBUG)\s(?<message>.+)$")]
    private static partial Regex SpaceLogRegex();

    public override string ToString(LogRecord record) => $"{record.Date:dd.MM.yyyy} {record.Time} {record.LogLevel.ToFullUpperString()} {record.Message}";

    protected override bool TryParseLogLevel(string line, out LogLevel level) => LogLevel.TryParseFullUpperName(line, out level);
}
