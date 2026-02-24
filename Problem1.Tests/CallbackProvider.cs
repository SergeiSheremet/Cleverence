using System.Text;

namespace Problem1.Tests;

internal class CallbackProvider
{
    private readonly StringBuilder _sb = new();

    public void Consume(ReadOnlySpan<char> span) => _sb.Append(span);

    public override string ToString() => _sb.ToString();
}
