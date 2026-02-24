namespace Problem3.Implemetation;

internal static class LogLevelExtensions
{
    extension(LogLevel)
    {
        internal static bool TryParseFullUpperName(string value, out LogLevel level)
        {
            switch (value)
            {
                case "INFORMATION":
                    level = LogLevel.Info;
                    return true;
                case "WARNING":
                    level = LogLevel.Warning;
                    return true;
                case "ERROR":
                    level = LogLevel.Error;
                    return true;
                case "DEBUG":
                    level = LogLevel.Debug;
                    return true;
                default:
                    level = default;
                    return false;
            }
        }

        internal static bool TryParseShortUpperName(string value, out LogLevel level)
        {
            switch (value)
            {
                case "INFO":
                    level = LogLevel.Info;
                    return true;
                case "WARN":
                    level = LogLevel.Warning;
                    return true;
                case "ERROR":
                    level = LogLevel.Error;
                    return true;
                case "DEBUG":
                    level = LogLevel.Debug;
                    return true;
                default:
                    level = default;
                    return false;
            }
        }
    }

    extension(LogLevel level)
    {
        internal string ToFullUpperString() => level switch
        {
            LogLevel.Info => "INFORMATION",
            LogLevel.Warning => "WARNING",
            LogLevel.Error => "ERROR",
            LogLevel.Debug => "DEBUG",
            _ => throw new NotSupportedException($"Unknown LogLevel value ({level})")
        };
    }

    extension(LogLevel level)
    {
        internal string ToShortUpperString() => level switch
        {
            LogLevel.Info => "INFO",
            LogLevel.Warning => "WARN",
            LogLevel.Error => "ERROR",
            LogLevel.Debug => "DEBUG",
            _ => throw new NotSupportedException($"Unknown LogLevel value ({level})")
        };
    }
}
