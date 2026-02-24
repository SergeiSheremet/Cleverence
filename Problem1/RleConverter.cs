namespace Problem1;

public class RleConverter(IChunkCompressorFactory factory)
{
    public void Compress(string inputPath, string outputPath)
    {
        using var reader = new StreamReader(inputPath);
        using var writer = new StreamWriter(outputPath);

        IChunkCompressor compressor = factory.Create();
        Span<char> buffer = stackalloc char[1024];
        int read;

        while ((read = reader.Read(buffer)) > 0)
            compressor.Compress(buffer[..read], writer.Write, isFinal: false);

        compressor.Compress([], writer.Write, isFinal: true);
    }

    public void Decompress(string inputPath, string outputPath)
    {
        using var reader = new StreamReader(inputPath);
        using var writer = new StreamWriter(outputPath);

        IChunkCompressor compressor = factory.Create();
        Span<char> buffer = stackalloc char[1024];
        int read;

        while ((read = reader.Read(buffer)) > 0)
            compressor.Decompress(buffer[..read], writer.Write, isFinal: false);

        compressor.Decompress([], writer.Write, isFinal: true);
    }
}
