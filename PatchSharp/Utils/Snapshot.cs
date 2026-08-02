namespace PatchSharp.Utils;

public readonly struct Snapshot<T>(T value, IObjectPatcher? objectPatcher = null) where T : class
{
    public T Value { get; } = value.CopyByPatching(objectPatcher);
}