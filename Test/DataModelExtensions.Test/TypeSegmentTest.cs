namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class TypeSegmentTest
{
    [Test]
    public void TestMembers()
    {
        const string Identifier = "List";

        TypeSegment Instance = new(Identifier, 1);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Identifier, Is.EqualTo(Identifier));
        Assert.That(Instance.GenericParameterCount, Is.EqualTo(1));
    }

    [Test]
    public void TestNoValidation()
    {
        const string Identifier = "not valid";

        TypeSegment Instance = new(Identifier, Sample.NegativeCount);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Identifier, Is.EqualTo(Identifier));
        Assert.That(Instance.GenericParameterCount, Is.EqualTo(Sample.NegativeCount));
    }

    [Test]
    public void TestEqual()
    {
        TypeSegment First = new("List", 1);
        TypeSegment Second = new("List", 1);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(First, Is.EqualTo(Second));
        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [TestCase("List", 2)]
    [TestCase("list", 1)]
    [TestCase("Dictionary", 1)]
    public void TestNotEqual(string identifier, int genericParameterCount)
        => Assert.That(new TypeSegment("List", 1), Is.Not.EqualTo(new TypeSegment(identifier, genericParameterCount)));
}
