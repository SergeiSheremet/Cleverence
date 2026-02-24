namespace Problem1;

public interface IChunkCompressor
{
    void Compress(ReadOnlySpan<char> input, Action<ReadOnlySpan<char>> callback, bool isFinal);
    void Decompress(ReadOnlySpan<char> input, Action<ReadOnlySpan<char>> callback, bool isFinal);
}
