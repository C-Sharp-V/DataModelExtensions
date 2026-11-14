namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class PropertyContractExtensionTest
{
    [TestCase("Count", ExpectedResult = true)]
    [TestCase("Item(System.Int32)", ExpectedResult = true)]
    [TestCase("Item(`0)", ExpectedResult = true)]
    [TestCase("Item(`99)", ExpectedResult = true)]
    [TestCase("op_Implicit", ExpectedResult = true)]
    [TestCase("System#Collections#IList#Item(System.Int32)", ExpectedResult = true)]
    [TestCase("Item(``0)", ExpectedResult = false)]
    [TestCase("Item()", ExpectedResult = false)]
    [TestCase("Count``1", ExpectedResult = false)]
    [TestCase("#ctor", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    public bool TestIsSignatureValid(string signature)
        => Sample.CreatePropertyContract(signature).IsSignatureValid;

    [Test]
    public void TestIsSignatureValidEmpty()
        => Assert.That(Sample.CreatePropertyContract(string.Empty).IsSignatureValid, Is.False);

    [TestCase("Count", 0, ExpectedResult = true)]
    [TestCase("Item(`0)", 1, ExpectedResult = true)]
    [TestCase("Item(`0)", 0, ExpectedResult = false)]
    [TestCase("Item(`1)", 1, ExpectedResult = false)]
    [TestCase("Item(`1)", 2, ExpectedResult = true)]
    [TestCase("not valid", 1, ExpectedResult = false)]
    public bool TestIsSignatureValidForDeclaringType(string signature, int declaringTypeGenericParameterCount)
        => Sample.CreatePropertyContract(signature).IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount);

    [Test]
    public void TestIsSignatureValidForDeclaringTypeNegativeCount()
    {
        PropertyContract Instance = Sample.CreatePropertyContract();

        Assert.That(() => Instance.IsSignatureValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("System", "Int32", "Count", ExpectedResult = true)]
    [TestCase("System", "Int32", "Parse(System.String)", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", "List`1", "Item(`0)", ExpectedResult = true)]
    [TestCase("not valid", "Int32", "Count", ExpectedResult = false)]
    [TestCase("System", "not valid", "Count", ExpectedResult = false)]
    [TestCase("System", "Int32", "not valid", ExpectedResult = false)]
    [TestCase("System", "Int32", "Item(`0)", ExpectedResult = false)]
    public bool TestIsInheritDocValid(string @namespace, string typeName, string signature)
    {
        PropertyContract Instance = Sample.CreateInheritingPropertyContract() with { InheritDoc = new FullMemberName(@namespace, typeName, signature) };

        return Instance.IsInheritDocValid;
    }

    [Test]
    public void TestIsInheritDocValidSpecialValues()
    {
        PropertyContract NotInheriting = Sample.CreatePropertyContract();
        PropertyContract Empty = Sample.CreateInheritingPropertyContract() with { InheritDoc = FullMemberName.Empty };
        PropertyContract PartlyEmpty = Sample.CreateInheritingPropertyContract() with { InheritDoc = new FullMemberName(string.Empty, Sample.TypeName, Sample.PropertySignature) };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(NotInheriting.IsInheritDocValid, Is.True);
        Assert.That(Empty.IsInheritDocValid, Is.True);
        Assert.That(PartlyEmpty.IsInheritDocValid, Is.False);
    }

    [Test]
    public void TestIsGetterContractValid()
    {
        PropertyContract Valid = Sample.CreatePropertyContract();
        PropertyContract NoGetter = Sample.CreatePropertyContract() with { GetterContract = null };
        PropertyContract Invalid = Sample.CreatePropertyContract() with { GetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Valid.IsGetterContractValid, Is.True);
        Assert.That(NoGetter.IsGetterContractValid, Is.True);
        Assert.That(Invalid.IsGetterContractValid, Is.False);
        Assert.That(Invalid.IsSetterContractValid, Is.True);
    }

    [Test]
    public void TestIsSetterContractValid()
    {
        PropertyContract Valid = Sample.CreatePropertyContract();
        PropertyContract NoSetter = Sample.CreatePropertyContract() with { SetterContract = null };
        PropertyContract Invalid = Sample.CreatePropertyContract() with { SetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Valid.IsSetterContractValid, Is.True);
        Assert.That(NoSetter.IsSetterContractValid, Is.True);
        Assert.That(Invalid.IsSetterContractValid, Is.False);
        Assert.That(Invalid.IsGetterContractValid, Is.True);
    }

    [Test]
    public void TestIsValid()
    {
        PropertyContract Instance = Sample.CreatePropertyContract();
        PropertyContract Indexer = Sample.CreatePropertyContract(Sample.IndexerSignature);
        PropertyContract WithoutDeclaringType = Sample.CreatePropertyContract(Sample.DeclaringTypeParameterIndexerSignature);
        PropertyContract EmptyContracts = new(Sample.PropertySignature, InheritDoc: null, MemberContract.Empty, MemberContract.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsValid, Is.True);
        Assert.That(Indexer.IsValid, Is.True);
        Assert.That(WithoutDeclaringType.IsValid, Is.True);
        Assert.That(EmptyContracts.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidAccessors()
    {
        PropertyContract GetterOnly = Sample.CreatePropertyContract() with { SetterContract = null };
        PropertyContract SetterOnly = Sample.CreatePropertyContract() with { GetterContract = null };
        PropertyContract NoAccessor = Sample.CreatePropertyContract() with { GetterContract = null, SetterContract = null };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(GetterOnly.IsValid, Is.True);
        Assert.That(SetterOnly.IsValid, Is.True);
        Assert.That(NoAccessor.IsGetterContractValid, Is.True);
        Assert.That(NoAccessor.IsSetterContractValid, Is.True);
        Assert.That(NoAccessor.IsValid, Is.False);
        Assert.That(PropertyContract.Empty.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidInvalidMember()
    {
        PropertyContract InvalidSignature = Sample.CreatePropertyContract(Sample.Invalid);
        PropertyContract InvalidInheritDoc = Sample.CreateInheritingPropertyContract() with { InheritDoc = Sample.CreateFullMemberName(Sample.Invalid) };
        PropertyContract InvalidGetter = Sample.CreatePropertyContract() with { GetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };
        PropertyContract InvalidSetter = Sample.CreatePropertyContract() with { SetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidSignature.IsValid, Is.False);
        Assert.That(InvalidInheritDoc.IsValid, Is.False);
        Assert.That(InvalidGetter.IsValid, Is.False);
        Assert.That(InvalidSetter.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidInheritDoc()
    {
        PropertyContract Inheriting = Sample.CreateInheritingPropertyContract();
        PropertyContract GetterOnly = Inheriting with { SetterContract = null };
        PropertyContract SetterOnly = Inheriting with { GetterContract = null };
        PropertyContract WithGetterContract = Inheriting with { GetterContract = Sample.CreateMemberContract() };
        PropertyContract WithSetterContract = Inheriting with { SetterContract = Sample.CreateMemberContract() };
        PropertyContract WithNoThrow = Inheriting with { GetterContract = MemberContract.Empty with { ThrowBehavior = ThrowBehavior.NoThrow } };
        PropertyContract WithInvalidGetter = Inheriting with { GetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };
        PropertyContract WithInvalidSetter = Inheriting with { SetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };
        PropertyContract NoAccessor = Inheriting with { GetterContract = null, SetterContract = null };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Inheriting.IsValid, Is.True);
        Assert.That(GetterOnly.IsValid, Is.True);
        Assert.That(SetterOnly.IsValid, Is.True);
        Assert.That(WithGetterContract.IsValid, Is.True);
        Assert.That(WithSetterContract.IsValid, Is.True);
        Assert.That(WithNoThrow.IsValid, Is.True);
        Assert.That(WithInvalidGetter.IsValid, Is.False);
        Assert.That(WithInvalidSetter.IsValid, Is.False);
        Assert.That(NoAccessor.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidEmptyInheritDoc()
    {
        PropertyContract Inheriting = Sample.CreateInheritingPropertyContract() with { InheritDoc = FullMemberName.Empty };
        PropertyContract WithGetterContract = Inheriting with { GetterContract = Sample.CreateMemberContract() };
        PropertyContract WithSetterContract = Inheriting with { SetterContract = Sample.CreateMemberContract() };
        PropertyContract WithInvalidGetter = Inheriting with { GetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Inheriting.IsValid, Is.True);
        Assert.That(WithGetterContract.IsValid, Is.True);
        Assert.That(WithSetterContract.IsValid, Is.True);
        Assert.That(WithInvalidGetter.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidInheritDocMethod()
    {
        PropertyContract Instance = Sample.CreateInheritingPropertyContract() with { InheritDoc = Sample.CreateFullMemberName(Sample.MethodSignature) };

        Assert.That(Instance.IsValid, Is.True);
    }

    [TestCase("Count", 0, ExpectedResult = true)]
    [TestCase("Count", 3, ExpectedResult = true)]
    [TestCase("Item(`0)", 1, ExpectedResult = true)]
    [TestCase("Item(`0)", 0, ExpectedResult = false)]
    [TestCase("Item(`1)", 1, ExpectedResult = false)]
    [TestCase("not valid", 1, ExpectedResult = false)]
    public bool TestIsValidForDeclaringType(string signature, int declaringTypeGenericParameterCount)
        => Sample.CreatePropertyContract(signature).IsValidForDeclaringType(declaringTypeGenericParameterCount);

    [Test]
    public void TestIsValidForDeclaringTypeOtherChecks()
    {
        const int Count = 1;
        PropertyContract Valid = Sample.CreatePropertyContract(Sample.DeclaringTypeParameterIndexerSignature);
        PropertyContract InvalidGetter = Valid with { GetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };
        PropertyContract InvalidSetter = Valid with { SetterContract = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow } };
        PropertyContract InvalidInheritDoc = Valid with { InheritDoc = Sample.CreateFullMemberName(Sample.Invalid), GetterContract = MemberContract.Empty, SetterContract = MemberContract.Empty };
        PropertyContract NoAccessor = Valid with { GetterContract = null, SetterContract = null };
        PropertyContract InheritingWithContract = Valid with { InheritDoc = Sample.CreateFullMemberName() };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Valid.IsValidForDeclaringType(Count), Is.True);
        Assert.That(InvalidGetter.IsValidForDeclaringType(Count), Is.False);
        Assert.That(InvalidSetter.IsValidForDeclaringType(Count), Is.False);
        Assert.That(InvalidInheritDoc.IsValidForDeclaringType(Count), Is.False);
        Assert.That(NoAccessor.IsValidForDeclaringType(Count), Is.False);
        Assert.That(InheritingWithContract.IsValidForDeclaringType(Count), Is.True);
    }

    [Test]
    public void TestIsValidForDeclaringTypeNegativeCount()
    {
        PropertyContract Valid = Sample.CreatePropertyContract();
        PropertyContract Invalid = Valid with { GetterContract = null, SetterContract = null };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => Valid.IsValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => Invalid.IsValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
