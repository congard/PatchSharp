namespace PatchSharp.Utils;

public static class ScopeExtensions
{
    public static T Also<T>(this T scope, Action<T> action)
    {
        action(scope);
        return scope;
    }
    
    public static TResult Let<T, TResult>(this T scope, Func<T, TResult> action) => action(scope);
    
    public static void Do<T>(this T scope, Action<T> action) => action(scope);
}