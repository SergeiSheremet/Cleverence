using System.Reflection;
using Xunit.Sdk;

namespace Problem1.Tests;

[AttributeUsage(AttributeTargets.Method)]
public class RepeatAttribute(int count) : DataAttribute
{
    private readonly int _count = count > 0 ? count : throw new ArgumentException("Must be greater than 0", nameof(count));

    public override IEnumerable<object[]> GetData(MethodInfo testMethod)
    {
        for (int i = 0; i < _count; i++)
            yield return new object[] { i };
    }
}
