using PatchSharp.Attributes;

namespace PatchSharp.Tests.TestObjects;

[Patchable]
public sealed class Address : IEquatable<Address>
{
    public required string City { get; set; }
    public string? Street { get; set; }

    public bool Equals(Address? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return City == other.City && Street == other.Street;
    }

    public override bool Equals(object? obj)
    {
        return ReferenceEquals(this, obj) || obj is Address other && Equals(other);
    }

    public override int GetHashCode() => 
        HashCode.Combine(City, Street);

    public override string ToString() => 
        $"{nameof(City)}: {City}, {nameof(Street)}: {Street}";
}