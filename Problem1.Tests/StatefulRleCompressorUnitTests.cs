using Problem1.Implementation;

namespace Problem1.Tests;

public class StatefulRleCompressorUnitTests
{
    [Fact]
    public void SingleChunkCompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();
        string source = "aaabbcccdde";
        string expected = "a3b2c3d2e";

        compressor.Compress(source, fakeOutput.Consume, isFinal: true);

        Assert.Equal(expected, fakeOutput.ToString());
    }

    [Fact]
    public void MultipleChunksCompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();

        compressor.Compress("aaa".AsSpan(), fakeOutput.Consume, isFinal: false);
        compressor.Compress("aaa".AsSpan(), fakeOutput.Consume, isFinal: false);
        compressor.Compress("b".AsSpan(), fakeOutput.Consume, isFinal: true);

        Assert.Equal("a6b", fakeOutput.ToString());
    }

    [Fact]
    public void EmptySourceCompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();

        compressor.Compress(string.Empty, fakeOutput.Consume, isFinal: true);

        Assert.Empty(fakeOutput.ToString());
    }

    [Fact]
    public void IdenticalCompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();
        string source = "abcde";

        compressor.Compress(source, fakeOutput.Consume, isFinal: true);

        Assert.Equal(source, fakeOutput.ToString());
    }

    [Fact]
    public void OneInstanceMultipleUsageCompression()
    {
        StatefulRleCompressor compressor = new();
        string expectedMsg = "Compressor already finished";

        compressor.Compress("aaa", _ => { }, isFinal: true);

        var ex = Assert.Throws<InvalidOperationException>(() => compressor.Compress("bbb", _ => { }, isFinal: true));
        Assert.Equal(expectedMsg, ex.Message);
    }

    [Fact]
    public void OneInstanceParallelCallsCompression()
    {
        var compressor = new StatefulRleCompressor();
        string expectedMsg = "Access from multiple threads is not allowed";

        Exception? ex1 = null;
        Exception? ex2 = null;

        Thread t1 = new(() =>
        {
            try
            {
                compressor.Compress("aaa", _ => { }, false);
            }
            catch (Exception ex)
            {
                ex1 = ex;
            }
        });

        Thread t2 = new(() =>
        {
            try
            {
                compressor.Compress("bbb", _ => { }, false);
            }
            catch (Exception ex)
            {
                ex2 = ex;
            }
        });

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Assert.True(ex1 is InvalidOperationException ^ ex2 is InvalidOperationException, "Expected that only one thread will get ownership");
        string msg = ex2?.Message ?? ex1!.Message;
        Assert.Equal(expectedMsg, msg);
    }

    [Theory]
    [Repeat(100)]
    public void OneInstanceParallelCallsCompressionRepeatable(int _) => OneInstanceParallelCallsCompression();

    [Fact]
    public void NullCallbackCompression()
    {
        StatefulRleCompressor compressor = new();
        string source = "aaa";

        var ex = Assert.Throws<ArgumentNullException>(() => compressor.Compress(source, null!, isFinal: true));
        Assert.Equal("callback", ex.ParamName);
    }

    [Fact]
    public void ForbiddenCharacterCompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();
        string source = "aaabb_cccdde";

        var ex = Assert.Throws<UnexpectedCharacterException>(() => compressor.Compress(source, fakeOutput.Consume, isFinal: true));
        Assert.Equal(5, ex.Position);
    }

    [Fact]
    public void SingleChunkDecompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();
        string source = "a3b2c3d2e";
        string expected = "aaabbcccdde";

        compressor.Decompress(source, fakeOutput.Consume, isFinal: true);

        Assert.Equal(expected, fakeOutput.ToString());
    }

    [Fact]
    public void MultipleChunksDecompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();

        compressor.Decompress("a1".AsSpan(), fakeOutput.Consume, isFinal: false);
        compressor.Decompress("0b".AsSpan(), fakeOutput.Consume, isFinal: false);
        compressor.Decompress("2c".AsSpan(), fakeOutput.Consume, isFinal: true);

        Assert.Equal("aaaaaaaaaabbc", fakeOutput.ToString());
    }

    [Fact]
    public void EmptySourceDecompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();

        compressor.Decompress(string.Empty, fakeOutput.Consume, isFinal: true);

        Assert.Empty(fakeOutput.ToString());
    }

    [Fact]
    public void IdenticalDecompression()
    {
        StatefulRleCompressor compressor = new();
        CallbackProvider fakeOutput = new();
        string source = "abcde";

        compressor.Decompress(source, fakeOutput.Consume, isFinal: true);

        Assert.Equal(source, fakeOutput.ToString());
    }

    [Fact]
    public void OneInstanceMultipleUsageDecompression()
    {
        StatefulRleCompressor compressor = new();
        string expectedMsg = "Compressor already finished";

        compressor.Decompress("a3", _ => { }, isFinal: true);

        var ex = Assert.Throws<InvalidOperationException>(() => compressor.Decompress("b4", _ => { }, isFinal: true));
        Assert.Equal(expectedMsg, ex.Message);
    }

    [Fact]
    public void OneInstanceParallelCallsDecompression()
    {
        var compressor = new StatefulRleCompressor();
        string expectedMsg = "Access from multiple threads is not allowed";

        Exception? ex1 = null;
        Exception? ex2 = null;

        Thread t1 = new(() =>
        {
            try
            {
                compressor.Decompress("a99b100c101", _ => { }, false);
            }
            catch (Exception ex)
            {
                ex1 = ex;
            }
        });

        Thread t2 = new(() =>
        {
            try
            {
                compressor.Decompress("a9b10c11", _ => { }, false);
            }
            catch (Exception ex)
            {
                ex2 = ex;
            }
        });

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();

        Assert.True(ex1 is InvalidOperationException ^ ex2 is InvalidOperationException, "Expected that only one thread will get ownership");
        string msg = ex2?.Message ?? ex1!.Message;
        Assert.Equal(expectedMsg, msg);
    }

    [Theory]
    [Repeat(100)]
    public void OneInstanceParallelCallsDecompressionRepeatable(int _) => OneInstanceParallelCallsDecompression();

    [Fact]
    public void NullCallbackDecompression()
    {
        StatefulRleCompressor compressor = new();
        string source = "aaa";

        var ex = Assert.Throws<ArgumentNullException>(() => compressor.Decompress(source, null!, isFinal: true));
        Assert.Equal("callback", ex.ParamName);
    }

    [Fact]
    public void QuantifierWithoutCharacterDecompression()
    {
        StatefulRleCompressor compressor = new();
        string source = "5a3b2c3d2e";

        var ex = Assert.Throws<UnexpectedCharacterException>(() => compressor.Decompress(source, _ => { }, isFinal: true));
        Assert.Equal(0, ex.Position);
    }

    [Fact]
    public void ForbiddenCharacterDecompression()
    {
        StatefulRleCompressor compressor = new();
        string source = "a3b2_c3d2e";

        var ex = Assert.Throws<UnexpectedCharacterException>(() => compressor.Decompress(source, _ => { }, isFinal: true));
        Assert.Equal(4, ex.Position);
    }

    [Fact]
    public void LeadingZeroQuantifierDecompression()
    {
        StatefulRleCompressor compressor = new();
        string source = "a3b04565c3d2e";

        var ex = Assert.Throws<InvalidQuantifierException>(() => compressor.Decompress(source, _ => { }, isFinal: true));
        Assert.Equal(3, ex.Position);
    }

    [Fact]
    public void ExplicitOneQuantifierDecompression()
    {
        StatefulRleCompressor compressor = new();
        string source = "a3b1c3d2e";

        var ex = Assert.Throws<InvalidQuantifierException>(() => compressor.Decompress(source, _ => { }, isFinal: true));
        Assert.Equal(3, ex.Position);
    }

    [Fact]
    public void OverflowQuantifierDecompression()
    {
        StatefulRleCompressor compressor = new();
        string source = "a3b999999999999999999999999999999999999c3d2e";

        var ex = Assert.Throws<InvalidQuantifierException>(() => compressor.Decompress(source, _ => { }, isFinal: true));
        Assert.Equal(3, ex.Position);
    }

    [Fact]
    public void OneInstanceSimultaneousCompessionDecompression()
    {
        StatefulRleCompressor compressor = new();
        string expectedMsg = "Cannot mix Compress and Decompress mode";

        compressor.Compress("aaa", _ => { }, isFinal: false);
        var ex = Assert.Throws<InvalidOperationException>(() => compressor.Decompress("b3", _ => { }, isFinal: false));
        Assert.Equal(expectedMsg, ex.Message);
    }
}
