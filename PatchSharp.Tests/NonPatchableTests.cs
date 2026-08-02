using PatchSharp.Tests.TestObjects;
using PatchSharp.Utils;

namespace PatchSharp.Tests;

[TestFixture]
public class NonPatchableTests
{
    [Test]
    public void Patch_NonPatchableType_Throws()
    {
        var target = new Currency { Amount = 0, Symbol = "$" };
        var source = new Currency { Amount = 0, Symbol = "€" };

        Assert.Throws<ArgumentException>(() => target.Patch(source));
    }
}