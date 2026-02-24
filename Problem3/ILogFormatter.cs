namespace Problem3;

public interface ILogFormatter
{
    string ToString(LogRecord record);
    bool TryParse(string line, out LogRecord? record);
}
