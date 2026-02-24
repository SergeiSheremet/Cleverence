namespace Problem3;

public class LogConverter
{
    private class DefaultOutputLogFormatter : ILogFormatter
    {
        public string ToString(LogRecord record) => record.ToString();
        public bool TryParse(string line, out LogRecord? record) => throw new NotSupportedException();
    }

    private const string _problemRecordsFileName = "problems.txt";
    private readonly ICollection<ILogFormatter> _inputFormats = [];
    private ILogFormatter _outputFormat = new DefaultOutputLogFormatter();

    public void RegisterInputFormatter(ILogFormatter inputFormatter)
    {
        ArgumentNullException.ThrowIfNull(inputFormatter);
        _inputFormats.Add(inputFormatter);
    }

    public void SetOutputFormatter(ILogFormatter outputFormatter)
    {
        ArgumentNullException.ThrowIfNull(outputFormatter);
        _outputFormat = outputFormatter;
    }

    public void Convert(FileStream inputFile, FileStream outputFile)
    {
        ArgumentNullException.ThrowIfNull(inputFile);
        ArgumentNullException.ThrowIfNull(outputFile);

        var errorFileName = Path.Combine(Path.GetDirectoryName(outputFile.Name)!, _problemRecordsFileName);

        using var reader = new StreamReader(inputFile);
        using var writer = new StreamWriter(outputFile);
        using var errorWriter = new StreamWriter(errorFileName);

        string? line;

        while ((line = reader.ReadLine()) != null)
        {
            if (TryConvert(line, out var logRecord))
            {
                writer.WriteLine(_outputFormat.ToString(logRecord!));
                continue;
            }

            errorWriter.WriteLine(line);
        }
    }

    private bool TryConvert(string line, out LogRecord? logRecord)
    {
        logRecord = null;

        foreach (var formatter in _inputFormats)
            if (formatter.TryParse(line, out logRecord))
                return true;

        return false;
    }
}
