namespace Problem1.Implementation;

internal sealed class StatefulRleCompressor : IChunkCompressor
{
    private enum OperationMode : byte
    {
        None,
        Compress,
        Decompress
    }

    private const int Unowned = 0;
    private const int Invalidated = -1;

    private const int MaxTokenLength = 20; //char + quantifier (19-digits long)
    private const int MaxCallbackChunkLength = 1024;

    private volatile int _ownerThreadId = 0;
    private OperationMode _mode = OperationMode.None;

    private char? _curr = null;
    private long _count = 0;
    private long _globalInputIndex = -1;

    public bool IsNew => _ownerThreadId == Unowned;
    public bool Started => _ownerThreadId > Unowned;
    public bool Finished => _ownerThreadId == Invalidated;

    public void Compress(ReadOnlySpan<char> input, Action<ReadOnlySpan<char>> callback, bool isFinal)
    {
        ArgumentNullException.ThrowIfNull(callback);
        EnsureSingleAccess(OperationMode.Compress);
        CompressInternal(input, callback, isFinal);
    }

    public void Decompress(ReadOnlySpan<char> input, Action<ReadOnlySpan<char>> callback, bool isFinal)
    {
        ArgumentNullException.ThrowIfNull(callback);
        EnsureSingleAccess(OperationMode.Decompress);
        DecompressInternal(input, callback, isFinal);
    }

    private void EnsureSingleAccess(OperationMode requestedMode)
    {
        int currentThreadId = Environment.CurrentManagedThreadId;
        int previousOwner = Interlocked.CompareExchange(ref _ownerThreadId, currentThreadId, Unowned);

        if (previousOwner == Unowned)
        {
            _mode = requestedMode;
            return;
        }

        if (previousOwner == Invalidated)
            throw new InvalidOperationException("Compressor already finished");

        if (previousOwner != currentThreadId)
            throw new InvalidOperationException("Access from multiple threads is not allowed");

        if (_mode == OperationMode.None)
            _mode = requestedMode;
        else if (_mode != requestedMode)
            throw new InvalidOperationException("Cannot mix Compress and Decompress mode");
    }

    private void Finish()
    {
        _ownerThreadId = Invalidated;
        _mode = OperationMode.None;
    }

    private void CompressInternal(ReadOnlySpan<char> input, Action<ReadOnlySpan<char>> callback, bool isFinal)
    {
        foreach (char c in input)
        {
            ++_globalInputIndex;

            if (c is < 'a' or > 'z')
                throw new UnexpectedCharacterException(c, _globalInputIndex);
            
            if (c == _curr)
            {
                ++_count;
                continue;
            }

            EmitCompressed(callback);
            _curr = c;
            _count = 1;
        }

        if (isFinal)
        {
            EmitCompressed(callback);
            Finish();
        }
    }

    private void EmitCompressed(Action<ReadOnlySpan<char>> callback)
    {
        if (_curr is null)
            return;

        Span<char> buffer = stackalloc char[MaxTokenLength];
        buffer[0] = _curr.Value;

        int written = 0;
        if (_count > 1 && !_count.TryFormat(buffer[1..], out written))
            throw new InvalidOperationException("Unexpected problem with integer serializatiion");

        callback(buffer[..(1 + written)]);
    }

    private void DecompressInternal(ReadOnlySpan<char> input, Action<ReadOnlySpan<char>> callback, bool isFinal)
    {
        foreach (char c in input)
        {
            ++_globalInputIndex;

            switch (c)
            {
                case >= 'a' and <= 'z':
                    if (_count == 1)
                        InvalidQuantifierException.ThrowExplicitSingular(_globalInputIndex - 1);

                    EmitDecompressed(callback);
                    _curr = c;
                    _count = 0;
                    break;

                case >= '0' and <= '9':
                    int digit = c - '0';

                    if (_curr is null)
                        throw new UnexpectedCharacterException(c, _globalInputIndex);

                    if (_count == 0 && digit == 0)
                        InvalidQuantifierException.ThrowLeadingZero(_globalInputIndex);

                    if (_count > (long.MaxValue - digit) / 10)
                        InvalidQuantifierException.ThrowOverflow(_globalInputIndex - _count.ToString().Length);

                    _count = _count * 10 + digit;
                    break;

                default:
                    throw new UnexpectedCharacterException(c, _globalInputIndex);
            }
        }

        if (isFinal)
        {
            EmitDecompressed(callback);
            Finish();
        }
    }

    private void EmitDecompressed(Action<ReadOnlySpan<char>> callback)
    {
        if (_curr is null)
            return;

        long count = _count == 0 ? 1 : _count;

        Span<char> buffer = stackalloc char[MaxCallbackChunkLength];
        buffer.Fill(_curr.Value);

        while (count > 0)
        {
            int n = (int)Math.Min(buffer.Length, count);
            callback(buffer[..n]);
            count -= n;
        }
    }
}
