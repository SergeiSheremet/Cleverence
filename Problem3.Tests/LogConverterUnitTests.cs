using NSubstitute;
using System.Text;

namespace Problem3.Tests;

public class LogConverterUnitTests
{
    private const string inputFileName = "input.txt";
    private const string outputFileName = "output.txt";
    private const string problemsFileName = "problems.txt";

    private const string spaceLogLine = "10.03.2025 15:14:49.523 INFORMATION  Версия программы: '3.4.0.48729'";
    private const string pipeLogLine = "2025-03-10 15:14:51.5882|INFO|11|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'";
    private const string spaceToTabLogLine = "10-03-2025\t15:14:49.523\tINFO\tDEFAULT\t Версия программы: '3.4.0.48729'";
    private const string pipeToTabLogLine = "10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\t Код устройства: '@MINDEO-M40-D-410244015546'";
    
    private readonly LogRecord spaceLogRecord = new()
    {
        Date = new DateOnly(2025, 3, 10),
        Time = "15:14:49.523",
        LogLevel = LogLevel.Info,
        Method = "DEFAULT",
        Message = " Версия программы: '3.4.0.48729'"
    };
    
    private readonly LogRecord pipeLogRecord = new()
    {
        Date = new DateOnly(2025, 3, 10),
        Time = "15:14:51.5882",
        LogLevel = LogLevel.Info,
        Method = "MobileComputer.GetDeviceId",
        Message = " Код устройства: '@MINDEO-M40-D-410244015546'"
    };

    private static void StartWithFilePaths(Action<string, string, string> test)
    {
        Guid guid = Guid.NewGuid();
        string dirPath = Path.Combine(AppContext.BaseDirectory, guid.ToString());
        string inputFilePath = Path.Combine(dirPath, inputFileName);
        string outputFilePath = Path.Combine(dirPath, outputFileName);
        string problemsFilePath = Path.Combine(dirPath, problemsFileName);

        try
        {
            Directory.CreateDirectory(dirPath);
            test(inputFilePath, outputFilePath, problemsFilePath);
        }
        finally
        {
            if (Directory.Exists(dirPath))
                Directory.Delete(dirPath, true);
        }
    }

    [Fact]
    public void RegularCase()
    {
        StartWithFilePaths((inputFilePath, outputFilePath, problemsFilePath) =>
        {
            string[] inputContent = [spaceLogLine, pipeLogLine];
            LogRecord[] records = [spaceLogRecord, pipeLogRecord];
            string[] expectedOutput = [spaceToTabLogLine, pipeToTabLogLine];

            var inputFormatter1 = Substitute.For<ILogFormatter>();
            inputFormatter1.TryParse(spaceLogLine, out Arg.Any<LogRecord?>())
                .Returns(callInfo =>
                {
                    callInfo[1] = spaceLogRecord;
                    return true;
                });

            var inputFormatter2 = Substitute.For<ILogFormatter>();
            inputFormatter2.TryParse(pipeLogLine, out Arg.Any<LogRecord?>())
                .Returns(callInfo =>
                {
                    callInfo[1] = pipeLogRecord;
                    return true;
                });

            var outputFormatter = Substitute.For<ILogFormatter>();
            outputFormatter.ToString(spaceLogRecord)
                .Returns(spaceToTabLogLine);
            outputFormatter.ToString(pipeLogRecord)
                .Returns(pipeToTabLogLine);

            LogConverter converter = new();
            converter.RegisterInputFormatter(inputFormatter1);
            converter.RegisterInputFormatter(inputFormatter2);
            converter.SetOutputFormatter(outputFormatter);

            File.WriteAllLines(inputFilePath, inputContent, Encoding.UTF8);

            using var inputStream = new FileStream(inputFilePath, FileMode.Open);
            using var outputStream = new FileStream(outputFilePath, FileMode.OpenOrCreate);

            converter.Convert(inputStream, outputStream);

            Assert.Equal(expectedOutput, File.ReadAllLines(outputFilePath));
            Assert.Empty(File.ReadAllText(problemsFilePath));
        });
    }

    [Fact]
    public void UnknownFormat()
    {
        StartWithFilePaths((inputFilePath, outputFilePath, problemsFilePath) =>
        {
            string corruptedSpaceLogLine = spaceLogLine.Replace('.', '-');
            string[] inputContent = [corruptedSpaceLogLine, pipeLogLine];
            string[] expectedOutput = [pipeToTabLogLine];
            string[] expectedProblems = [corruptedSpaceLogLine];

            var inputFormatter1 = Substitute.For<ILogFormatter>();
            inputFormatter1.TryParse(spaceLogLine, out Arg.Any<LogRecord?>())
                .Returns(callInfo =>
                {
                    callInfo[1] = spaceLogRecord;
                    return true;
                });

            var inputFormatter2 = Substitute.For<ILogFormatter>();
            inputFormatter2.TryParse(pipeLogLine, out Arg.Any<LogRecord?>())
                .Returns(callInfo =>
                {
                    callInfo[1] = pipeLogRecord;
                    return true;
                });

            var outputFormatter = Substitute.For<ILogFormatter>();
            outputFormatter.ToString(spaceLogRecord)
                .Returns(spaceToTabLogLine);
            outputFormatter.ToString(pipeLogRecord)
                .Returns(pipeToTabLogLine);

            LogConverter converter = new();
            converter.RegisterInputFormatter(inputFormatter1);
            converter.RegisterInputFormatter(inputFormatter2);
            converter.SetOutputFormatter(outputFormatter);

            File.WriteAllLines(inputFilePath, inputContent, Encoding.UTF8);

            using var inputStream = new FileStream(inputFilePath, FileMode.Open);
            using var outputStream = new FileStream(outputFilePath, FileMode.OpenOrCreate);

            converter.Convert(inputStream, outputStream);

            Assert.Equal(expectedOutput, File.ReadAllLines(outputFilePath));
            Assert.Equal(expectedProblems, File.ReadAllLines(problemsFilePath));
        });
    }

    [Fact]
    public void InputFormattersNotSet()
    {
        StartWithFilePaths((inputFilePath, outputFilePath, problemsFilePath) =>
        {
            string[] inputContent = [spaceLogLine, pipeLogLine];
            LogRecord[] records = [spaceLogRecord, pipeLogRecord];
            string[] expectedOutput = [spaceToTabLogLine, pipeToTabLogLine];

            var outputFormatter = Substitute.For<ILogFormatter>();
            outputFormatter.ToString(spaceLogRecord)
                .Returns(spaceToTabLogLine);
            outputFormatter.ToString(pipeLogRecord)
                .Returns(pipeToTabLogLine);

            LogConverter converter = new();
            converter.SetOutputFormatter(outputFormatter);

            File.WriteAllLines(inputFilePath, inputContent, Encoding.UTF8);

            using var inputStream = new FileStream(inputFilePath, FileMode.Open);
            using var outputStream = new FileStream(outputFilePath, FileMode.OpenOrCreate);

            converter.Convert(inputStream, outputStream);

            Assert.Empty(File.ReadAllText(outputFilePath));
            Assert.Equal(inputContent, File.ReadAllLines(problemsFilePath));
        });
    }

    [Fact]
    public void OutputFormatterNotSet()
    {
        StartWithFilePaths((inputFilePath, outputFilePath, problemsFilePath) =>
        {
            string[] inputContent = [spaceLogLine, pipeLogLine];
            LogRecord[] records = [spaceLogRecord, pipeLogRecord];

            var inputFormatter1 = Substitute.For<ILogFormatter>();
            inputFormatter1.TryParse(spaceLogLine, out Arg.Any<LogRecord?>())
                .Returns(callInfo =>
                {
                    callInfo[1] = spaceLogRecord;
                    return true;
                });

            var inputFormatter2 = Substitute.For<ILogFormatter>();
            inputFormatter2.TryParse(pipeLogLine, out Arg.Any<LogRecord?>())
                .Returns(callInfo =>
                {
                    callInfo[1] = pipeLogRecord;
                    return true;
                });

            LogConverter converter = new();
            converter.RegisterInputFormatter(inputFormatter1);
            converter.RegisterInputFormatter(inputFormatter2);

            File.WriteAllLines(inputFilePath, inputContent, Encoding.UTF8);

            using var inputStream = new FileStream(inputFilePath, FileMode.Open);
            using var outputStream = new FileStream(outputFilePath, FileMode.OpenOrCreate);

            converter.Convert(inputStream, outputStream);

            Assert.Equal(inputContent.Length, File.ReadAllLines(outputFilePath).Length);
            Assert.Empty(File.ReadAllLines(problemsFilePath));
        }); 
    }

    [Fact]
    public void NullInputStream()
    {
        StartWithFilePaths((inputFilePath, outputFilePath, problemsFilePath) =>
        {
            LogConverter converter = new();

            using var outputStream = new FileStream(outputFilePath, FileMode.OpenOrCreate);

            var ex = Assert.Throws<ArgumentNullException>(() => converter.Convert(null!, outputStream));
            Assert.Equal("inputFile", ex.ParamName);
        });
    }

    [Fact]
    public void NullOutputStream()
    {
        StartWithFilePaths((inputFilePath, outputFilePath, problemsFilePath) =>
        {
            LogConverter converter = new();

            using var inputStream = new FileStream(inputFilePath, FileMode.OpenOrCreate);

            var ex = Assert.Throws<ArgumentNullException>(() => converter.Convert(inputStream, null!));
            Assert.Equal("outputFile", ex.ParamName);
        });
    }
}
