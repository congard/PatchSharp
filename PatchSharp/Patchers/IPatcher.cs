namespace PatchSharp.Patchers;

public interface IPatcher
{
    public object? Patch(object? targetValue, object? sourceValue, IObjectPatcher patcher);
}