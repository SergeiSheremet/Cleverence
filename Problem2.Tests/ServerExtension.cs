namespace Problem2.Tests;

internal static class ServerExtension
{
    extension(Server)
    {
        internal static void Reset() => Server.AddToCount(-Server.GetCount());
    }
}
