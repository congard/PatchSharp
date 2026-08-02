using PatchSharp.Utils;

namespace PatchSharp.Patchers;

public sealed class CollectionShallowPatcher : IPatcher
{
    public object? Patch(object? targetValue, object? sourceValue, IObjectPatcher patcher)
    {
        if (targetValue == null || sourceValue == null)
            return sourceValue;
        ObjectPatcherExtensions.Sync((dynamic)targetValue, (dynamic)sourceValue);
        return targetValue;
    }
}