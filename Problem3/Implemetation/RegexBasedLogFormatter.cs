using System.Text.RegularExpressions;

namespace Problem3.Implemetation;

public abstract class RegexBasedLogFormatter : ILogFormatter
{
    protected abstract Regex Pattern { get; }

    public abstract string ToString(LogRecord record);

    public bool TryParse(string line, out LogRecord? record)
    {
        record = null;

        var match = Pattern.Match(line);

        if (!match.Success)
            return false;

        if (!DateOnly.TryParse(match.Groups["date"].Value, out var date))
            return false;

        if (!TryParseLogLevel(match.Groups["level"].Value, out var logLevel))
            return false;

        record = new LogRecord
        {
            Date = date,
            Time = match.Groups["time"].Value,
            LogLevel = logLevel,
            Method = match.Groups["method"].Value,
            Message = match.Groups["message"].Value,
        };

        return true;
    }

    protected abstract bool TryParseLogLevel(string line, out LogLevel level);
}
