using Problem3.Implemetation;

namespace Problem3.Tests;

public class SpaceSeparatedLogUnitTests
{
    [Fact]
    public void RegularSerialize()
    {
        SpaceSeparatedLogFormatter formatter = new();
        LogRecord source = new()
        {
            Date = new(year: 2025, month: 3, day: 10),
            Time = "15:14:49.523",
            LogLevel = LogLevel.Info,
            Message = " Версия программы: '3.4.0.48729'"
        };
        string expected = @"10.03.2025 15:14:49.523 INFORMATION  Версия программы: '3.4.0.48729'";

        Assert.Equal(expected, formatter.ToString(source));
    }

    [Fact]
    public void RegularParse()
    {
        SpaceSeparatedLogFormatter formatter = new();
        string line = @"10.03.2025 15:14:49.523 INFORMATION  Версия программы: '3.4.0.48729'";
        LogRecord expected = new()
        {
            Date = new(year: 2025, month: 3, day: 10),
            Time = "15:14:49.523",
            LogLevel = LogLevel.Info,
            Message = " Версия программы: '3.4.0.48729'"
        };

        bool success = formatter.TryParse(line, out var record);

        Assert.True(success);
        Assert.Equal(expected, record);
    }
}
