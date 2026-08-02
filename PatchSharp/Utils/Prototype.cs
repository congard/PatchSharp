namespace PatchSharp.Utils;

public readonly struct Prototype<T>(T master, IObjectPatcher? objectPatcher = null) where T : class
{
    public T Instantiate() => master.CopyByPatching(objectPatcher);
}