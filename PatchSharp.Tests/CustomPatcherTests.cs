using PatchSharp.Tests.TestObjects.ObjectsWithCollections;
using PatchSharp.Utils;

namespace PatchSharp.Tests;

[TestFixture]
public class CustomPatcherTests
{
    private static IEnumerable<TestCaseData> ProductTestCases()
    {
        yield return new TestCaseData(
            new DefaultTagsProduct { Name = "Yellow Banana", Tags = ["Fruit", "Yellow"] },
            new DefaultTagsProduct { Name = "Banana", Tags = ["Fruit", "Edible"] }
        ).SetName("Patch_ProductWithTagsWithoutCustomPatcher_ExpectedTags");
        
        yield return new TestCaseData(
            new ShallowTagsProduct { Name = "Yellow Banana", Tags = ["Fruit", "Yellow"] },
            new ShallowTagsProduct { Name = "Banana", Tags = ["Fruit", "Edible"] }
        ).SetName("Patch_ProductWithTagsWithShallowPatcher_ExpectedTags");
    }
    
    [Test]
    [TestCaseSource(nameof(ProductTestCases))]
    public void Patch_Product_ProductWithExpectedTags<T>(T target, T source) where T : class, IProduct
    {
        var targetBeforeTags = target.Tags;
        
        target.Patch(source);
        
        Assert.That(target, Is.EqualTo(source));
        Assert.That(target.Tags, Is.SameAs(targetBeforeTags));
    }
}