using PatchSharp.Filters;
using PatchSharp.Tests.TestObjects.PartialPatching;
using PatchSharp.Utils;

namespace PatchSharp.Tests;

[TestFixture]
public class PartialPatchingTests
{
    [Test]
    public void Patch_TwoObjectsWithDifferentOwnershipZones_MergesWithoutOverwrites()
    {
        var userPatcher = new ObjectPatcher(new WithAttributePropertyFilter<UserOwnershipZoneAttribute>());
        var uploaderPatcher = new ObjectPatcher(new WithAttributePropertyFilter<UploaderOwnershipZoneAttribute>());
        
        var originalProject = new Project { Name = "Apple", IsUploaded = false };
        
        var userProject = originalProject
            .CopyByPatching()
            .Also(it => it.Name = "Banana");
        
        var uploaderProject = originalProject
            .CopyByPatching()
            .Also(it => it.IsUploaded = true);
        
        var expectedProject = new Project { Name = "Banana", IsUploaded = true };
        
        // merge user changes
        originalProject.Patch(userProject, userPatcher);
        
        // merge uploader changes
        originalProject.Patch(uploaderProject, uploaderPatcher);

        // without custom filters, the second patch would overwrite the Name property
        // (it would revert to "Apple" instead of the expected "Banana")
        using (Assert.EnterMultipleScope())
        {
            Assert.That(originalProject.Name, Is.EqualTo(expectedProject.Name));
            Assert.That(originalProject.IsUploaded, Is.EqualTo(expectedProject.IsUploaded));
        }
    }
}