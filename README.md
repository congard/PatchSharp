# PatchSharp

A lightweight, reflection-based object patching library for .NET. Apply partial updates (patches) to objects by copying non-null property values from a source object to a target object - recursively, with support for custom patchers, property filters, and circular reference handling.

## Features

- **Recursive patching** - nested `[Patchable]` objects are patched automatically.
- **Null-safe** - `null` values in the source are skipped, leaving the target unchanged.
- **Custom patchers** - use `[PatchWith]` to plug in custom logic for specific properties (e.g. shallow collection sync).
- **Property filters** - use `WithAttributePropertyFilter<T>` / `WithoutAttributePropertyFilter<T>` to patch only a subset of properties (e.g. ownership-zone based partial updates).
- **Circular reference handling** - objects already patched in the current operation are reused, preventing infinite loops.
- **Deep copy via patching** - `CopyByPatching` creates a deep copy of any `[Patchable]` object.

## Quick start

Mark your classes with `[Patchable]` and call `Patch`:

```csharp
using PatchSharp.Attributes;
using PatchSharp.Utils;

[Patchable]
public class Person
{
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public Address? Address { get; set; }
}

[Patchable]
public class Address
{
    public required string City { get; set; }
    public string? Street { get; set; }
}

// Apply a partial update
var target = new Person { Name = "John", Surname = "Doe", Address = new() { City = "Cracow" } };
var source = new Person { Name = "Joe", Surname = "Doe", Address = null };

target.Patch(source);
// target.Name == "Joe", target.Surname == "Doe", target.Address.City == "Cracow" (unchanged)
```

## Usage patterns

See `PatchSharp.Tests` for more detailed examples.

### Deep copy

```csharp
var copy = original.CopyByPatching();
```

### Custom patcher for a property

```csharp
[Patchable]
public class Product
{
    public required string Name { get; set; }

    [PatchWith(typeof(CollectionShallowPatcher))]
    public required HashSet<string> Tags { get; set; }
}
```

### Partial patching with property filters

```csharp
var userPatcher = new ObjectPatcher(new WithAttributePropertyFilter<UserOwnershipZoneAttribute>());
var uploaderPatcher = new ObjectPatcher(new WithAttributePropertyFilter<UploaderOwnershipZoneAttribute>());

// Merge user changes
project.Patch(userProject, userPatcher);

// Merge uploader changes without overwriting user changes
project.Patch(uploaderProject, uploaderPatcher);
```

## License

MIT