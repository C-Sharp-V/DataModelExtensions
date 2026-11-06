namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class NamespaceContractExtensionTest
{
    [TestCase("System", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", ExpectedResult = true)]
    [TestCase("System.", ExpectedResult = false)]
    [TestCase("System.Int32`1", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    public bool TestIsNamespaceValid(string @namespace)
        => Sample.CreateNamespaceContract(@namespace).IsNamespaceValid;

    [Test]
    public void TestIsNamespaceValidEmpty()
        => Assert.That(Sample.CreateNamespaceContract(string.Empty).IsNamespaceValid, Is.False);

    [Test]
    public void TestIsTypesValid()
    {
        TypeContract Other = Sample.CreateTypeContract("System.String");
        NamespaceContract Empty = Sample.CreateNamespaceContract() with { Types = [] };
        NamespaceContract Valid = Sample.CreateNamespaceContract() with { Types = [Sample.CreateTypeContract(), Other] };
        NamespaceContract InvalidSignature = Sample.CreateNamespaceContract() with { Types = [Other, Sample.CreateTypeContract(Sample.Invalid)] };
        TypeContract InvalidMethodType = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(Sample.Invalid)] };
        NamespaceContract InvalidMethod = Sample.CreateNamespaceContract() with { Types = [Other, InvalidMethodType] };
        TypeContract InvalidInvariantType = Sample.CreateTypeContract() with { Invariants = [Sample.CreateInvariant(string.Empty)] };
        NamespaceContract InvalidInvariant = Sample.CreateNamespaceContract() with { Types = [Other, InvalidInvariantType] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsTypesValid, Is.True);
        Assert.That(Valid.IsTypesValid, Is.True);
        Assert.That(InvalidSignature.IsTypesValid, Is.False);
        Assert.That(InvalidMethod.IsTypesValid, Is.False);
        Assert.That(InvalidInvariant.IsTypesValid, Is.False);
        Assert.That(InvalidInvariant.IsValid, Is.False);
    }

    [Test]
    public void TestIsTypesValidUsesNamespace()
    {
        TypeContract Type = Sample.CreateTypeContract();
        NamespaceContract SameNamespace = new(Sample.Namespace, [Type]);
        NamespaceContract OtherNamespace = new(Sample.OtherNamespace, [Type]);
        NamespaceContract GenericNamespace = new(Sample.GenericNamespace, [Sample.CreateGenericTypeContract()]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Type.IsValid, Is.True);
        Assert.That(SameNamespace.IsTypesValid, Is.True);
        Assert.That(OtherNamespace.IsTypesValid, Is.False);
        Assert.That(GenericNamespace.IsTypesValid, Is.True);
    }

    [Test]
    public void TestIsTypesValidInvalidNamespace()
    {
        TypeContract Type = Sample.CreateTypeContract();
        NamespaceContract WithValidType = new(Sample.Invalid, [Type]);
        NamespaceContract WithInvalidType = new(Sample.Invalid, [Sample.CreateTypeContract(Sample.Invalid)]);
        NamespaceContract WithValidAndInvalidType = new(Sample.Invalid, [Type, Sample.CreateTypeContract(Sample.Invalid)]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithValidType.IsTypesValid, Is.True);
        Assert.That(WithInvalidType.IsTypesValid, Is.False);
        Assert.That(WithValidAndInvalidType.IsTypesValid, Is.False);
    }

    [Test]
    public void TestIsTypesValidDuplicates()
    {
        const string OtherCaseTypeSignature = "System.int32";

        TypeContract Type = Sample.CreateTypeContract();
        TypeContract DifferentContent = Sample.CreateTypeContract() with { Methods = [] };
        NamespaceContract Identical = Sample.CreateNamespaceContract() with { Types = [Type, Type] };
        NamespaceContract SameSignatureOnly = Sample.CreateNamespaceContract() with { Types = [Type, DifferentContent] };
        NamespaceContract NotAdjacent = Sample.CreateNamespaceContract() with { Types = [Type, Sample.CreateTypeContract("System.String"), DifferentContent] };
        NamespaceContract OtherCase = Sample.CreateNamespaceContract() with { Types = [Type, Sample.CreateTypeContract(OtherCaseTypeSignature)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(DifferentContent, Is.Not.EqualTo(Type));
        Assert.That(Identical.IsTypesValid, Is.False);
        Assert.That(SameSignatureOnly.IsTypesValid, Is.False);
        Assert.That(NotAdjacent.IsTypesValid, Is.False);
        Assert.That(OtherCase.IsTypesValid, Is.True);
    }

    [Test]
    public void TestIsTypesValidDuplicatesInvalidNamespace()
    {
        TypeContract Type = Sample.CreateTypeContract();
        NamespaceContract Duplicates = new(Sample.Invalid, [Type, Type]);

        Assert.That(Duplicates.IsTypesValid, Is.False);
    }

    [Test]
    public void TestIsValidDuplicateTypes()
    {
        TypeContract Type = Sample.CreateTypeContract();
        NamespaceContract Duplicates = Sample.CreateNamespaceContract() with { Types = [Type, Type] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Duplicates.IsNamespaceValid, Is.True);
        Assert.That(Duplicates.IsValid, Is.False);
    }

    [Test]
    public void TestIsValid()
    {
        NamespaceContract WithTypes = Sample.CreateNamespaceContract();
        NamespaceContract NoType = Sample.CreateNamespaceContract() with { Types = [] };
        NamespaceContract Generic = new(Sample.GenericNamespace, [Sample.CreateGenericTypeContract()]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithTypes.IsValid, Is.True);
        Assert.That(NoType.IsValid, Is.True);
        Assert.That(Generic.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidInvalidMember()
    {
        NamespaceContract InvalidNamespace = Sample.CreateNamespaceContract(Sample.Invalid);
        NamespaceContract OtherNamespace = Sample.CreateNamespaceContract(Sample.OtherNamespace);
        NamespaceContract InvalidType = Sample.CreateNamespaceContract() with { Types = [Sample.CreateTypeContract(Sample.Invalid)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidNamespace.IsTypesValid, Is.True);
        Assert.That(InvalidNamespace.IsValid, Is.False);
        Assert.That(OtherNamespace.IsNamespaceValid, Is.True);
        Assert.That(OtherNamespace.IsValid, Is.False);
        Assert.That(InvalidType.IsNamespaceValid, Is.True);
        Assert.That(InvalidType.IsValid, Is.False);
    }
}
