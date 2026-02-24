namespace Problem2.Tests;

[CollectionDefinition("Server tests", DisableParallelization = true)]
public class ServerTestsCollection;

[Collection("Server tests")]
public class ServerUnitTests
{
    [Fact]
    public async Task MultipleReadersConcurrentRead()
    {
        const int serverValue = 11;
        Server.Reset();
        Server.AddToCount(serverValue);
        int readers = Environment.ProcessorCount * 10;

        var tasks = Enumerable.Range(0, readers)
            .Select(_ => Task.Run(() =>
            {
                int currValue = Server.GetCount();
                Assert.Equal(serverValue, currValue);
            }))
            .ToArray();

        await Task.WhenAll(tasks);
    }

    [Fact]
    public async Task MultipleWritersDoNotMissAddings()
    {
        Server.Reset();
        int writers = Environment.ProcessorCount * 2;
        const int incrementsPerWriter = 1_000_000;

        var tasks = Enumerable.Range(0, writers)
            .Select(_ => Task.Run(() =>
            {
                for (int i = 0; i < incrementsPerWriter; i++)
                    Server.AddToCount(1);
            }))
            .ToArray();

        await Task.WhenAll(tasks);

        Assert.Equal(writers * incrementsPerWriter, Server.GetCount());
    }
}
