using PatchSharp.Attributes;

namespace PatchSharp.Tests.TestObjects;

[Patchable]
public sealed class Person : IEquatable<Person>
{
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public Address? Address { get; set; }

    public bool Equals(Person? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name && Surname == other.Surname && Equals(Address, other.Address);
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj) || obj is Person other && Equals(other);
    }

    public override int GetHashCode() => 
        HashCode.Combine(Name, Surname, Address);

    public override string ToString() => 
        $"{nameof(Name)}: {Name}, {nameof(Surname)}: {Surname}, {nameof(Address)}: {Address}";
}