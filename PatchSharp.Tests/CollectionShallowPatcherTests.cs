using PatchSharp.Patchers;

namespace PatchSharp.Tests;

[TestFixture]
public class CollectionShallowPatcherTests
{
    [Test]
    public void Patch_NonNullCollection_ReturnsPatchedCollection()
    {
        var target = new HashSet<string> { "Foo", "Baz" };
        var source = new HashSet<string> { "Foo", "Bar", "Qux" };

        var patched = new CollectionShallowPatcher().Patch(target, source, new ObjectPatcher());

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target, Is.EqualTo(source));
            Assert.That(patched, Is.SameAs(target));
        }
    }
    
    [Test]
    public void Patch_NullCollection_ReturnsSourceCollection()
    {
        var source = new HashSet<string> { "Foo", "Bar", "Qux" };
        
        var patched = new CollectionShallowPatcher().Patch(null, source, new ObjectPatcher());

        Assert.That(patched, Is.SameAs(source));
    }
}