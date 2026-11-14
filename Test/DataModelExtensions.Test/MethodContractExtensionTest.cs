namespace CSharpV.Models.Test;

using System;
using System.Text.Json;
using NUnit.Framework;

[TestFixture]
internal class MethodContractExtensionTest
{
    [TestCase("Clone", ExpectedResult = true)]
    [TestCase("Parse(System.String)", ExpectedResult = true)]
    [TestCase("#ctor(System.Int32)", ExpectedResult = true)]
    [TestCase("Convert``1(``0)", ExpectedResult = true)]
    [TestCase("Add(`0)", ExpectedResult = true)]
    [TestCase("Add(`99)", ExpectedResult = true)]
    [TestCase("Convert``1(``1)", ExpectedResult = false)]
    [TestCase("Clone()", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    public bool TestIsSignatureValid(string signature)
        => Sample.CreateMethodContract(signature).IsSignatureValid;

    [Test]
    public void TestIsSignatureValidEmpty()
        => Assert.That(Sample.CreateMethodContract(string.Empty).IsSignatureValid, Is.False);

    [TestCase("Parse(System.String)", 0, ExpectedResult = true)]
    [TestCase("Add(`0)", 1, ExpectedResult = true)]
    [TestCase("Add(`0)", 0, ExpectedResult = false)]
    [TestCase("Add(`1)", 1, ExpectedResult = false)]
    [TestCase("Add(`1)", 2, ExpectedResult = true)]
    [TestCase("not valid", 1, ExpectedResult = false)]
    public bool TestIsSignatureValidForDeclaringType(string signature, int declaringTypeGenericParameterCount)
        => Sample.CreateMethodContract(signature).IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount);

    [Test]
    public void TestIsSignatureValidForDeclaringTypeNegativeCount()
    {
        MethodContract Instance = Sample.CreateMethodContract();

        Assert.That(() => Instance.IsSignatureValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void TestIsInheritDocValidNull()
        => Assert.That(Sample.CreateMethodContract().IsInheritDocValid, Is.True);

    [TestCase("System", "Int32", "Parse(System.String)", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", "List`1", "Add(`0)", ExpectedResult = true)]
    [TestCase("not valid", "Int32", "Parse(System.String)", ExpectedResult = false)]
    [TestCase("System", "not valid", "Parse(System.String)", ExpectedResult = false)]
    [TestCase("System", "Int32", "not valid", ExpectedResult = false)]
    [TestCase("System", "Int32", "Add(`0)", ExpectedResult = false)]
    public bool TestIsInheritDocValid(string @namespace, string typeName, string signature)
    {
        MethodContract Instance = Sample.CreateInheritingMethodContract() with { InheritDoc = new FullMemberName(@namespace, typeName, signature) };

        return Instance.IsInheritDocValid;
    }

    [Test]
    public void TestIsInheritDocValidEmpty()
    {
        MethodContract Instance = Sample.CreateInheritingMethodContract() with { InheritDoc = FullMemberName.Empty };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(FullMemberName.Empty.IsValid, Is.False);
        Assert.That(Instance.IsInheritDocValid, Is.True);
    }

    [Test]
    public void TestIsInheritDocValidEmptyFromJson()
    {
        const string EmptyObject = "{}";

        FullMemberName? Deserialized = JsonSerializer.Deserialize(EmptyObject, DataModelJsonContext.Default.FullMemberName);

        Assert.That(Deserialized, Is.Not.Null);

        MethodContract Instance = Sample.CreateInheritingMethodContract() with { InheritDoc = Deserialized };

        Assert.That(Instance.IsInheritDocValid, Is.True);
    }

    [Test]
    public void TestIsInheritDocValidPartlyEmpty()
    {
        MethodContract Inheriting = Sample.CreateInheritingMethodContract();
        MethodContract EmptyNamespace = Inheriting with { InheritDoc = new FullMemberName(string.Empty, Sample.TypeName, Sample.MethodSignature) };
        MethodContract EmptyTypeName = Inheriting with { InheritDoc = new FullMemberName(Sample.Namespace, string.Empty, Sample.MethodSignature) };
        MethodContract EmptySignature = Inheriting with { InheritDoc = new FullMemberName(Sample.Namespace, Sample.TypeName, string.Empty) };
        MethodContract OnlySignature = Inheriting with { InheritDoc = new FullMemberName(string.Empty, string.Empty, Sample.MethodSignature) };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(EmptyNamespace.IsInheritDocValid, Is.False);
        Assert.That(EmptyTypeName.IsInheritDocValid, Is.False);
        Assert.That(EmptySignature.IsInheritDocValid, Is.False);
        Assert.That(OnlySignature.IsInheritDocValid, Is.False);
    }

    [Test]
    public void TestIsContractValid()
    {
        MethodContract Valid = Sample.CreateMethodContract();
        MethodContract Empty = Sample.CreateMethodContract() with { Contract = MemberContract.Empty };
        MethodContract Invalid = Sample.CreateMethodContract() with { Contract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Valid.IsContractValid, Is.True);
        Assert.That(Empty.IsContractValid, Is.True);
        Assert.That(Invalid.IsContractValid, Is.False);
    }

    [Test]
    public void TestIsValid()
        => Assert.That(Sample.CreateMethodContract().IsValid, Is.True);

    [Test]
    public void TestIsValidEmptyContract()
    {
        MethodContract Instance = new(Sample.MethodSignature, InheritDoc: null, MemberContract.Empty);

        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidWithoutDeclaringType()
    {
        MethodContract Instance = Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature);

        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidInvalidMember()
    {
        MethodContract InvalidSignature = Sample.CreateMethodContract(Sample.Invalid);
        MethodContract InvalidContract = Sample.CreateMethodContract() with { Contract = Sample.CreateMemberContract() with { Preconditions = [Sample.CreatePrecondition(string.Empty)] } };
        MethodContract InvalidInheritDoc = Sample.CreateInheritingMethodContract() with { InheritDoc = Sample.CreateFullMemberName(Sample.Invalid) };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidSignature.IsValid, Is.False);
        Assert.That(InvalidContract.IsValid, Is.False);
        Assert.That(InvalidInheritDoc.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidInheritDoc()
    {
        MethodContract Inheriting = Sample.CreateInheritingMethodContract();
        MethodContract WithContract = Inheriting with { Contract = Sample.CreateMemberContract() };
        MethodContract WithNoThrow = Inheriting with { Contract = MemberContract.Empty with { ThrowBehavior = ThrowBehavior.NoThrow } };
        MethodContract WithInvalidContract = Inheriting with { Contract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Inheriting.IsValid, Is.True);
        Assert.That(WithContract.IsValid, Is.True);
        Assert.That(WithNoThrow.IsValid, Is.True);
        Assert.That(WithInvalidContract.IsContractValid, Is.False);
        Assert.That(WithInvalidContract.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidInheritDocProperty()
    {
        MethodContract Instance = Sample.CreateInheritingMethodContract() with { InheritDoc = Sample.CreateFullMemberName(Sample.IndexerSignature) };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsInheritDocValid, Is.True);
        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidEmptyInheritDoc()
    {
        MethodContract Inheriting = Sample.CreateInheritingMethodContract() with { InheritDoc = FullMemberName.Empty };
        MethodContract WithContract = Inheriting with { Contract = Sample.CreateMemberContract() };
        MethodContract WithInvalidContract = Inheriting with { Contract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Inheriting.IsValid, Is.True);
        Assert.That(WithContract.IsValid, Is.True);
        Assert.That(WithInvalidContract.IsValid, Is.False);
    }

    [TestCase("Parse(System.String)", 0, ExpectedResult = true)]
    [TestCase("Parse(System.String)", 3, ExpectedResult = true)]
    [TestCase("Add(`0)", 1, ExpectedResult = true)]
    [TestCase("Add(`0)", 0, ExpectedResult = false)]
    [TestCase("Add(`1)", 1, ExpectedResult = false)]
    [TestCase("not valid", 1, ExpectedResult = false)]
    public bool TestIsValidForDeclaringType(string signature, int declaringTypeGenericParameterCount)
        => Sample.CreateMethodContract(signature).IsValidForDeclaringType(declaringTypeGenericParameterCount);

    [Test]
    public void TestIsValidForDeclaringTypeOtherChecks()
    {
        const int Count = 1;
        MethodContract Valid = Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature);
        MethodContract InvalidContract = Valid with { Contract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };
        MethodContract InvalidInheritDoc = Valid with { InheritDoc = Sample.CreateFullMemberName(Sample.Invalid), Contract = MemberContract.Empty };
        MethodContract InheritingWithContract = Valid with { InheritDoc = Sample.CreateFullMemberName() };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Valid.IsValidForDeclaringType(Count), Is.True);
        Assert.That(InvalidContract.IsValidForDeclaringType(Count), Is.False);
        Assert.That(InvalidInheritDoc.IsValidForDeclaringType(Count), Is.False);
        Assert.That(InheritingWithContract.IsValidForDeclaringType(Count), Is.True);
    }

    [Test]
    public void TestIsValidForDeclaringTypeNegativeCount()
    {
        MethodContract Valid = Sample.CreateMethodContract();
        MethodContract Invalid = Valid with { Contract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => Valid.IsValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => Invalid.IsValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
