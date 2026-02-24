namespace Problem1.Implementation;

internal class StatefulRleCompressorFactory : IChunkCompressorFactory
{
    public IChunkCompressor Create() => new StatefulRleCompressor();
}
