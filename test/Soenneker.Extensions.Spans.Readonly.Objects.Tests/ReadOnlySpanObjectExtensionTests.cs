using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.Spans.Readonly.Objects.Tests;

public sealed class ReadOnlySpanObjectExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void Object_types_preserve_order_and_return_independent_arrays()
    {
        object[] input = [42, "s"];
        var first = ReadOnlySpanObjectExtension.ToTypes(input);
        first[0] = typeof(bool);
        var second = ReadOnlySpanObjectExtension.ToTypes(input);
        if (second.Length != 2 || second[0] != typeof(int) || second[1] != typeof(string))
            throw new System.InvalidOperationException();
    }
}
