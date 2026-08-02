using PatchSharp.Attributes;

namespace PatchSharp.Tests.TestObjects.ObjectsWithCollections;

[Patchable]
public class DefaultTagsProduct : IProduct
{
    public required string Name { get; set; }
    public required HashSet<string> Tags { get; set; }
}