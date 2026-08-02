using PatchSharp.Patchers;

namespace PatchSharp.Attributes;

using System;

[AttributeUsage(AttributeTargets.Property)]
public class PatchWithAttribute : Attribute
{
    public PatchWithAttribute(Type patcherType)
    {
        if (!typeof(IPatcher).IsAssignableFrom(patcherType))
            throw new ArgumentException($"{patcherType.Name} must implement the ICustomPatcher interface.", nameof(patcherType));
        PatcherType = patcherType;
    }
    
    public Type PatcherType { get; }
}