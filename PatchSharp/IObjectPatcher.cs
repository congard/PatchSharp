namespace PatchSharp;

public interface IObjectPatcher
{
    bool TryGetPatched(object source, out object? patched);
    void AddPatched(object source, object patched);
    void Patch<T>(T target, T source) where T : class;
}