using PatchSharp.Attributes;

namespace PatchSharp.Tests.TestObjects.PartialPatching;

[Patchable]
public sealed class Project
{
    [UserOwnershipZone]
    public required string Name { get; set; }
    
    [UploaderOwnershipZone]
    public required bool IsUploaded { get; set; }
}