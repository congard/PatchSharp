using PatchSharp.Attributes;

namespace PatchSharp.Tests.TestObjects.RecursiveRef;

[Patchable]
public class Monarch
{
    public required string Name { get; set; }
    public Monarch? Succeeds { get; set; }
    public Monarch? SucceededBy { get; set; }
}