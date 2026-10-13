namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class AssemblyContractExtensionTest
{
    [Test]
    public void TestIsNamespacesValid()
    {
        NamespaceContract Other = new(Sample.GenericNamespace, [Sample.CreateGenericTypeContract()]);
        AssemblyContract Empty = Sample.CreateAssemblyContract() with { Namespaces = [] };
        AssemblyContract Valid = Sample.CreateAssemblyContract() with { Namespaces = [Sample.CreateNamespaceContract(), Other] };
        AssemblyContract InvalidNamespace = Sample.CreateAssemblyContract() with { Namespaces = [Other, Sample.CreateNamespaceContract(Sample.Invalid)] };
        AssemblyContract TypeInOtherNamespace = Sample.CreateAssemblyContract() with { Namespaces = [Other, Sample.CreateNamespaceContract(Sample.OtherNamespace)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsNamespacesValid, Is.True);
        Assert.That(Valid.IsNamespacesValid, Is.True);
        Assert.That(InvalidNamespace.IsNamespacesValid, Is.False);
        Assert.That(TypeInOtherNamespace.IsNamespacesValid, Is.False);
    }

    [Test]
    public void TestIsNamespacesValidDuplicates()
    {
        const string OtherCaseNamespace = "system";

        NamespaceContract First = Sample.CreateNamespaceContract();
        NamespaceContract DifferentContent = Sample.CreateNamespaceContract() with { Types = [] };
        NamespaceContract Other = new(Sample.GenericNamespace, [Sample.CreateGenericTypeContract()]);
        NamespaceContract OtherCase = new(OtherCaseNamespace, []);
        AssemblyContract Identical = Sample.CreateAssemblyContract() with { Namespaces = [First, First] };
        AssemblyContract SameNamespaceOnly = Sample.CreateAssemblyContract() with { Namespaces = [First, DifferentContent] };
        AssemblyContract NotAdjacent = Sample.CreateAssemblyContract() with { Namespaces = [First, Other, DifferentContent] };
        AssemblyContract DifferentCase = Sample.CreateAssemblyContract() with { Namespaces = [First, OtherCase] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(DifferentContent, Is.Not.EqualTo(First));
        Assert.That(Identical.IsNamespacesValid, Is.False);
        Assert.That(SameNamespaceOnly.IsNamespacesValid, Is.False);
        Assert.That(NotAdjacent.IsNamespacesValid, Is.False);
        Assert.That(DifferentCase.IsNamespacesValid, Is.True);
    }

    [Test]
    public void TestIsValidDuplicateNamespaces()
    {
        NamespaceContract First = Sample.CreateNamespaceContract();
        AssemblyContract Duplicates = Sample.CreateAssemblyContract() with { Namespaces = [First, First] };

        Assert.That(Duplicates.IsValid, Is.False);
    }

    [Test]
    public void TestIsValid()
    {
        AssemblyContract WithNamespaces = Sample.CreateAssemblyContract();
        AssemblyContract NoNamespace = Sample.CreateAssemblyContract() with { Namespaces = [] };
        AssemblyContract EmptyStrings = Sample.CreateAssemblyContract() with { Hash = string.Empty, Name = string.Empty, Version = string.Empty };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithNamespaces.IsValid, Is.True);
        Assert.That(NoNamespace.IsValid, Is.True);
        Assert.That(EmptyStrings.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidInvalidNamespaces()
    {
        AssemblyContract Instance = Sample.CreateAssemblyContract() with { Namespaces = [Sample.CreateNamespaceContract(Sample.Invalid)] };

        Assert.That(Instance.IsValid, Is.False);
    }
}
