using PatchSharp.Tests.TestObjects;
using PatchSharp.Utils;

namespace PatchSharp.Tests;

[TestFixture]
public class PersonPatcherTests
{
    private static IEnumerable<TestCaseData> PersonTestCases()
    {
        yield return new TestCaseData(
            new Person { Name = "John", Surname = "Doe" },
            new Person { Name = "Joe", Surname = "Doe", Address = new() { City = "Cracow" } },
            new Person { Name = "Joe", Surname = "Doe", Address = new() { City = "Cracow" } }
        ).SetName("Patch_NameAndAddress_ExpectedPatchedNameAndInitializedAddress");
        
        yield return new TestCaseData(
            new Person { Name = "John", Surname = "Doe", Address = new() { City = "Cracow" } },
            new Person { Name = "Joe", Surname = "Doe", Address = null },
            new Person { Name = "Joe", Surname = "Doe", Address = new() { City = "Cracow" } }
        ).SetName("Patch_NameOnly_ExpectedPatchedName");
    }
    
    [Test]
    [TestCaseSource(nameof(PersonTestCases))]
    public void Patch_Person_ExpectedPatchedPerson(Person target, Person source, Person expected)
    {
        target.Patch(source);
        Console.WriteLine(target.Equals(source));
        Assert.That(target, Is.EqualTo(expected));
    }
}