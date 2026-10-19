namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class FullTypeNameExtensionTest
{
    [TestCase("System", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", ExpectedResult = true)]
    [TestCase("class.event", ExpectedResult = true)]
    [TestCase("System.", ExpectedResult = false)]
    [TestCase("System.List`1", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    public bool TestIsNamespaceValid(string @namespace)
        => new FullTypeName(@namespace, Sample.TypeName).IsNamespaceValid;

    [Test]
    public void TestIsNamespaceValidEmpty()
        => Assert.That(new FullTypeName(string.Empty, Sample.TypeName).IsNamespaceValid, Is.False);

    [TestCase("Int32", ExpectedResult = true)]
    [TestCase("List`1", ExpectedResult = true)]
    [TestCase("Dictionary`2", ExpectedResult = true)]
    [TestCase("List`0", ExpectedResult = false)]
    [TestCase("List`01", ExpectedResult = false)]
    [TestCase("System.Int32", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    [TestCase("Outer`1.Inner`1", ExpectedResult = true)]
    [TestCase("Outer`1.Inner`1.Deepest", ExpectedResult = true)]
    [TestCase("Outer.Inner`1", ExpectedResult = false)]
    [TestCase("Outer`1.Inner`0", ExpectedResult = false)]
    public bool TestIsTypeNameValid(string typeName)
        => new FullTypeName(Sample.Namespace, typeName).IsTypeNameValid;

    [Test]
    public void TestIsTypeNameValidEmpty()
        => Assert.That(new FullTypeName(Sample.Namespace, string.Empty).IsTypeNameValid, Is.False);

    [TestCase("System", "Int32", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", "List`1", ExpectedResult = true)]
    [TestCase("not valid", "Int32", ExpectedResult = false)]
    [TestCase("System", "not valid", ExpectedResult = false)]
    [TestCase("not valid", "not valid", ExpectedResult = false)]
    [TestCase("Ns", "Outer`1.Inner`1", ExpectedResult = true)]
    [TestCase("Ns.NonGenericOuter", "Nested", ExpectedResult = true)]
    [TestCase("Ns", "NonGenericOuter.Nested", ExpectedResult = false)]
    public bool TestIsValid(string @namespace, string typeName)
        => new FullTypeName(@namespace, typeName).IsValid;

    [Test]
    public void TestMembersAreIndependent()
    {
        FullTypeName InvalidNamespace = new(Sample.Invalid, Sample.TypeName);
        FullTypeName InvalidTypeName = new(Sample.Namespace, Sample.Invalid);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidNamespace.IsNamespaceValid, Is.False);
        Assert.That(InvalidNamespace.IsTypeNameValid, Is.True);
        Assert.That(InvalidTypeName.IsNamespaceValid, Is.True);
        Assert.That(InvalidTypeName.IsTypeNameValid, Is.False);
    }
}
