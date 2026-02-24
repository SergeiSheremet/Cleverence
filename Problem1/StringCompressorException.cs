using System.Diagnostics.CodeAnalysis;

namespace Problem1;

public class StringCompressorException(string message, long position)
    : Exception(message)
{
    public long Position => position;
}

public class UnexpectedCharacterException(char character, long position)
    : StringCompressorException($"Unexpected character \'{character}\' at position {position}", position);

public class InvalidQuantifierException(string message, long position)
    : StringCompressorException(message, position)
{
    [DoesNotReturn]
    public static void ThrowLeadingZero(long position) => throw new InvalidQuantifierException($"Quantifier cannot start with zero", position);

    [DoesNotReturn]
    public static void ThrowExplicitSingular(long position) => throw new InvalidQuantifierException($"Explicit '1' as character count is not allowed", position);

    [DoesNotReturn]
    public static void ThrowOverflow(long position) => throw new InvalidQuantifierException($"Quantifier is too large to be a character count", position);
}