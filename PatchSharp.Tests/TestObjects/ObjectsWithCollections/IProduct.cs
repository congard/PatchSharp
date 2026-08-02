namespace PatchSharp.Tests.TestObjects.ObjectsWithCollections;

public interface IProduct : IEquatable<IProduct>
{
    string Name { get; set; }
    HashSet<string> Tags { get; set; }

    bool IEquatable<IProduct>.Equals(IProduct? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name && Tags.SetEquals(other.Tags);
    }
}