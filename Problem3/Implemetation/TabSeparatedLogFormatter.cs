using System.Text.RegularExpressions;

namespace Problem3.Implemetation;

public partial class TabSeparatedLogFormatter : RegexBasedLogFormatter
{
    protected override Regex Pattern => TabLogRegex();

    [GeneratedRegex(@"^(?<date>\d{2}-\d{2}-\d{4})\t(?<time>(?:[01]\d|2[0-3]):[0-5]\d:[0-5]\d(?:\.\d{1,7})?)\t(?<level>INFO|WARN|ERROR|DEBUG)\t(?<method>[^\t]+)\t(?<message>.+)$")]
    private static partial Regex TabLogRegex();

    public override string ToString(LogRecord record) => $"{record.Date:dd-MM-yyyy}\t{record.Time}\t{record.LogLevel.ToShortUpperString()}\t{record.Method}\t{record.Message}";

    protected override bool TryParseLogLevel(string line, out LogLevel level) => LogLevel.TryParseShortUpperName(line, out level);
}
