using PatchSharp.Attributes;
using PatchSharp.Patchers;

namespace PatchSharp.Tests.TestObjects.ObjectsWithCollections;

[Patchable]
public class ShallowTagsProduct : IProduct
{
    public required string Name { get; set; }
    
    [PatchWith(typeof(CollectionShallowPatcher))]
    public required HashSet<string> Tags { get; set; }
}