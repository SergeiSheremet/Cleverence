using NSubstitute;
using Problem1.Implementation;

namespace Problem1.Tests;

public class RleConverterUnitTests
{
    private readonly string inputFilePath = Path.Combine(AppContext.BaseDirectory, "input.txt");
    private readonly string outputFilePath = Path.Combine(AppContext.BaseDirectory, "output.txt");

    [Fact]
    public void Compression()
    {
        var factory = Substitute.For<IChunkCompressorFactory>();
        factory.Create().Returns(new StatefulRleCompressor());
        var converter = new RleConverter(factory);
        (char ch, int num)[] rle =
        [
            ('a', 8),
            ('b', 1),
            ('c', 71),
            ('d', 2)
        ];

        string inputString = string.Concat(rle.Select(x => new string(x.ch, x.num)));
        string expectedOutput = string.Concat(rle.Select(x => $"{x.ch}{(x.num > 1 ? x.num.ToString() : string.Empty)}"));

        try
        {
            File.WriteAllText(inputFilePath, inputString);
            converter.Compress(inputFilePath, outputFilePath);

            Assert.Equal(expectedOutput, File.ReadAllText(outputFilePath));
        }
        finally
        {
            File.Delete(inputFilePath);
            File.Delete(outputFilePath);
        }

    }
}
