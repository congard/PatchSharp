using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using PatchSharp.Attributes;
using PatchSharp.Filters;
using PatchSharp.Patchers;
using PatchSharp.Utils;

namespace PatchSharp;

public sealed class ObjectPatcher : IObjectPatcher
{
    /// <summary>
    /// Contains { source, patched } pairs
    /// </summary>
    private readonly Dictionary<object, object> _patched = new();

    private readonly InternalObjectPatcher _internalObjectPatcher;

    private readonly IPatcherPropertyFilter? _propertyFilter;

    public ObjectPatcher(IPatcherPropertyFilter? propertyFilter = null)
    {
        _internalObjectPatcher = new InternalObjectPatcher(this);
        _propertyFilter = propertyFilter;
    }

    public bool TryGetPatched(object source, out object? patched) =>
        _patched.TryGetValue(source, out patched);

    public void AddPatched(object source, object patched) =>
        _patched[source] = patched;

    /// <summary>
    /// Applies a partial update (patch) to the <paramref name="target"/> object using the properties from the <paramref name="source"/> object.
    /// </summary>
    /// <param name="target">The destination object to apply the patch to. This object will be mutated. The patch will be applied recursively to nested properties.</param>
    /// <param name="source">The source object containing the new values.</param>
    /// <typeparam name="T">The type of the objects. This type must be a class and must be decorated with the <see cref="PatchableAttribute"/>.</typeparam>
    /// <exception cref="ArgumentException">Thrown if the root type <typeparamref name="T"/> is not decorated with the <see cref="PatchableAttribute"/>.</exception>
    public void Patch<T>(T target, T source) where T : class
    {
        _patched.Clear();
        PatchInternal(target, source);
    }
    
    private void PatchInternal<T>(T target, T source) where T : class
    {
        AddPatched(source, target);
        
        var type = typeof(T);

        if (type.GetCustomAttribute<PatchableAttribute>() == null)
            throw new ArgumentException("The provided type is not marked as patchable");
        
        var properties = type.GetProperties().Where(p => p.CanWrite);

        foreach (var prop in properties)
        {
            if (_propertyFilter != null && !_propertyFilter.Filter(prop))
                continue;
            
            var sourceValue = prop.GetValue(source);
            
            if (sourceValue != null && TryGetPatched(sourceValue, out var alreadyPatchedValue))
            {
                prop.SetValue(target, alreadyPatchedValue);
                continue;
            }

            // Try to use a custom patcher, if defined
            var customPatcherAttr = prop.GetCustomAttribute<PatchWithAttribute>();
            
            if (customPatcherAttr != null)
            {
                var patcher = (IPatcher)Activator.CreateInstance(customPatcherAttr.PatcherType)!;
                PatchWithPatcher(prop, patcher, target, sourceValue);
                continue;
            }
            
            if (sourceValue == null)
                continue;
            
            var patchableAttr = prop.PropertyType.GetCustomAttribute<PatchableAttribute>();
            
            if (patchableAttr != null)
            {
                // TODO: handle cases like this:
                //  target.Foo = ref_1
                //  target.Bar = ref_1
                //  source.Foo = ref_1
                //  source.Bar = ref_2
                //  => target.Bar patching will lead to target.Foo modification
                //  Solution: store a set of processed target properties
                dynamic? targetValue =
                    prop.GetValue(target) ??
                    Activator.CreateInstance(prop.PropertyType).Also(it => prop.SetValue(target, it));
                PatchInternal(targetValue!, (dynamic)sourceValue);
            }
            else if (TryGetPatcherByType(prop.PropertyType, out var patcher))
            {
                PatchWithPatcher(prop, patcher, target, sourceValue);
            }
            else
            {
                prop.SetValue(target, sourceValue);
            }
        }
    }

    private void PatchWithPatcher(PropertyInfo prop, IPatcher patcher, object targetObject, object? sourceValue)
    {
        var targetValue = prop.GetValue(targetObject);
        var patchedValue = patcher.Patch(targetValue, sourceValue, _internalObjectPatcher);
        prop.SetValue(targetObject, patchedValue);
    }

    private static bool TryGetPatcherByType(Type type, [NotNullWhen(true)] out IPatcher? patcher)
    {
        if (type.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICollection<>)))
        {
            // TODO: should be CollectionDeepPatcher
            patcher = new CollectionShallowPatcher();
            return true;
        }
        
        patcher = null;
        return false;
    }

    /// <summary>
    /// The object patcher that is passed to patchers during recursive patching.
    /// </summary>
    private sealed class InternalObjectPatcher(ObjectPatcher objectPatcher) : IObjectPatcher
    {
        public bool TryGetPatched(object source, out object? patched) =>
            objectPatcher.TryGetPatched(source, out patched);

        public void AddPatched(object source, object patched) =>
            objectPatcher.AddPatched(source, patched);

        public void Patch<T>(T target, T source) where T : class =>
            objectPatcher.PatchInternal(target, source);
    }
}