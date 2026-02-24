using Problem3.Implemetation;

namespace Problem3.Tests;

public class TabSeparatedLogUnitTest
{
    [Fact]
    public void RegularSerialize()
    {
        TabSeparatedLogFormatter formatter = new();
        LogRecord source = new()
        {
            Date = new(year: 2025, month: 3, day: 10),
            Time = "15:14:51.5882",
            LogLevel = LogLevel.Info,
            Method = "MobileComputer.GetDeviceId",
            Message = " Код устройства: '@MINDEO-M40-D-410244015546'"
        };
        string expected = "10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\t Код устройства: '@MINDEO-M40-D-410244015546'";

        Assert.Equal(expected, formatter.ToString(source));
    }

    [Fact]
    public void RegularParse()
    {
        TabSeparatedLogFormatter formatter = new();
        string line = "10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\t Код устройства: '@MINDEO-M40-D-410244015546'";
        LogRecord expected = new()
        {
            Date = new(year: 2025, month: 3, day: 10),
            Time = "15:14:51.5882",
            LogLevel = LogLevel.Info,
            Method = "MobileComputer.GetDeviceId",
            Message = " Код устройства: '@MINDEO-M40-D-410244015546'"
        };

        bool success = formatter.TryParse(line, out var record);

        Assert.True(success);
        Assert.Equal(expected, record);
    }
}
