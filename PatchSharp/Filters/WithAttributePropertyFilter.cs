using System.Reflection;

namespace PatchSharp.Filters;

public sealed class WithAttributePropertyFilter<T> : IPatcherPropertyFilter where T : Attribute
{
    public bool Filter(PropertyInfo propertyInfo) => 
        propertyInfo.GetCustomAttribute<T>() != null;
}