using PatchSharp.Tests.TestObjects.RecursiveRef;
using PatchSharp.Utils;

namespace PatchSharp.Tests;

[TestFixture]
public class RecursivePatchingTests
{
    [Test]
    public void Patch_ObjectWithRecursiveDependency_ReturnsPatchedObject()
    {
        var predecessor = new Monarch { Name = "Duchess Odette of the Dark Lake" };
        var successor = new Monarch { Name = "Count Florian of the Mirror Castle" };
        
        predecessor.SucceededBy = successor;
        successor.Succeeds = predecessor;

        var newPredecessor = new Monarch { Name = predecessor.Name };
        var newSuccessor = new Monarch { Name = "Lord Bastien of the Forgotten Whispers" };

        newPredecessor.SucceededBy = newSuccessor;
        newSuccessor.Succeeds = newPredecessor;
        
        predecessor.Patch(newPredecessor);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(predecessor.SucceededBy?.Name, Is.EqualTo(newPredecessor.SucceededBy?.Name));
            Assert.That(predecessor.SucceededBy, Is.Not.SameAs(newPredecessor.SucceededBy));
        }
    }

    [Test]
    public void CopyByPatching_SourceObject_ReturnsDeepCopiedObjectByPatching()
    {
        var predecessor = new Monarch { Name = "Duchess Odette of the Dark Lake" };
        var successor = new Monarch { Name = "Count Florian of the Mirror Castle" };
        
        predecessor.SucceededBy = successor;
        successor.Succeeds = predecessor;

        var copiedMonarch = predecessor.CopyByPatching();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(copiedMonarch, Is.Not.SameAs(predecessor));
            Assert.That(copiedMonarch.Name, Is.EqualTo(predecessor.Name));
            Assert.That(copiedMonarch.SucceededBy, Is.Not.SameAs(predecessor.SucceededBy));
            Assert.That(copiedMonarch.SucceededBy.Name, Is.EqualTo(predecessor.SucceededBy.Name));
            Assert.That(copiedMonarch.SucceededBy.Succeeds, Is.SameAs(copiedMonarch));
            Assert.That(copiedMonarch.Succeeds, Is.Null);
        }
    }
}