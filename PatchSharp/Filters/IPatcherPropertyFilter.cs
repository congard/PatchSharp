using System.Reflection;

namespace PatchSharp.Filters;

public interface IPatcherPropertyFilter
{
    bool Filter(PropertyInfo propertyInfo);
}