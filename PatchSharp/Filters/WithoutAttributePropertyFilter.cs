using System.Reflection;

namespace PatchSharp.Filters;

public class WithoutAttributePropertyFilter<T> : IPatcherPropertyFilter where T : Attribute
{
    public bool Filter(PropertyInfo propertyInfo) => 
        propertyInfo.GetCustomAttribute<T>() == null;
}