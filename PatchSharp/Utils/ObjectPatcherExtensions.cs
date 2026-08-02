namespace PatchSharp.Utils;

public static class ObjectPatcherExtensions
{
    public static void Patch<T>(this T target, T source, IObjectPatcher? patcher = null) where T : class
    {
        (patcher ?? new ObjectPatcher()).Patch(target, source);
    }

    public static T CopyByPatching<T>(this T source, IObjectPatcher? patcher = null) where T : class
    {
        var target = Activator.CreateInstance<T>();
        Patch(target, source, patcher);
        return target;
    }
    
    public static bool Sync<T>(this ICollection<T> target, ICollection<T> source)
    {
        var toAdd = source.Except(target).ToList();
        var toRemove = target.Except(source).ToList();

        foreach (var item in toRemove)
            target.Remove(item);

        foreach (var item in toAdd)
            target.Add(item);
        
        return toAdd.Count != 0 || toRemove.Count != 0;
    }
}