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
        MethodContract Instance = Sample.CreateInheritingMethodContract() with { InheritDoc = new FullMethodName(@namespace, typeName, signature) };

        return Instance.IsInheritDocValid;
    }

    [Test]
    public void TestIsInheritDocValidEmpty()
    {
        MethodContract Instance = Sample.CreateInheritingMethodContract() with { InheritDoc = FullMethodName.Empty };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(FullMethodName.Empty.IsValid, Is.False);
        Assert.That(Instance.IsInheritDocValid, Is.True);
    }

    [Test]
    public void TestIsInheritDocValidEmptyFromJson()
    {
        const string EmptyObject = "{}";

        FullMethodName? Deserialized = JsonSerializer.Deserialize(EmptyObject, DataModelJsonContext.Default.FullMethodName);

        Assert.That(Deserialized, Is.Not.Null);

        MethodContract Instance = Sample.CreateInheritingMethodContract() with { InheritDoc = Deserialized };

        Assert.That(Instance.IsInheritDocValid, Is.True);
    }

    [Test]
    public void TestIsInheritDocValidPartlyEmpty()
    {
        MethodContract Inheriting = Sample.CreateInheritingMethodContract();
        MethodContract EmptyNamespace = Inheriting with { InheritDoc = new FullMethodName(string.Empty, Sample.TypeName, Sample.MethodSignature) };
        MethodContract EmptyTypeName = Inheriting with { InheritDoc = new FullMethodName(Sample.Namespace, string.Empty, Sample.MethodSignature) };
        MethodContract EmptySignature = Inheriting with { InheritDoc = new FullMethodName(Sample.Namespace, Sample.TypeName, string.Empty) };
        MethodContract OnlySignature = Inheriting with { InheritDoc = new FullMethodName(string.Empty, string.Empty, Sample.MethodSignature) };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(EmptyNamespace.IsInheritDocValid, Is.False);
        Assert.That(EmptyTypeName.IsInheritDocValid, Is.False);
        Assert.That(EmptySignature.IsInheritDocValid, Is.False);
        Assert.That(OnlySignature.IsInheritDocValid, Is.False);
    }

    [Test]
    public void TestIsPreconditionsValid()
    {
        MethodContract Empty = Sample.CreateMethodContract() with { Preconditions = [] };
        MethodContract Valid = Sample.CreateMethodContract() with { Preconditions = [Sample.CreatePrecondition(), Sample.CreatePrecondition("index >= 0")] };
        MethodContract EmptyCondition = Sample.CreateMethodContract() with { Preconditions = [Sample.CreatePrecondition(), Sample.CreatePrecondition(string.Empty)] };
        Precondition InvalidExceptionPrecondition = Sample.CreatePrecondition() with { Exception = Sample.CreateFullTypeName(Sample.Invalid) };
        MethodContract InvalidException = Sample.CreateMethodContract() with { Preconditions = [InvalidExceptionPrecondition, Sample.CreatePrecondition()] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsPreconditionsValid, Is.True);
        Assert.That(Valid.IsPreconditionsValid, Is.True);
        Assert.That(EmptyCondition.IsPreconditionsValid, Is.False);
        Assert.That(InvalidException.IsPreconditionsValid, Is.False);
    }

    [Test]
    public void TestIsPostconditionsValid()
    {
        MethodContract Empty = Sample.CreateMethodContract() with { Postconditions = [] };
        MethodContract Valid = Sample.CreateMethodContract() with { Postconditions = [Sample.CreatePostcondition(), Sample.CreatePostcondition("result < 10")] };
        MethodContract EmptyCondition = Sample.CreateMethodContract() with { Postconditions = [Sample.CreatePostcondition(), Sample.CreatePostcondition(string.Empty)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsPostconditionsValid, Is.True);
        Assert.That(Valid.IsPostconditionsValid, Is.True);
        Assert.That(EmptyCondition.IsPostconditionsValid, Is.False);
    }

    [Test]
    public void TestIsExceptionsValid()
    {
        MethodContract Empty = Sample.CreateMethodContract() with { Exceptions = [] };
        MethodContract Valid = Sample.CreateMethodContract() with { Exceptions = [Sample.CreateFullTypeName(), Sample.CreateFullTypeName("FormatException")] };
        MethodContract Invalid = Sample.CreateMethodContract() with { Exceptions = [Sample.CreateFullTypeName(), Sample.CreateFullTypeName(Sample.Invalid)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsExceptionsValid, Is.True);
        Assert.That(Valid.IsExceptionsValid, Is.True);
        Assert.That(Invalid.IsExceptionsValid, Is.False);
    }

    [Test]
    public void TestIsValid()
        => Assert.That(Sample.CreateMethodContract().IsValid, Is.True);

    [Test]
    public void TestIsValidEmptyCollections()
    {
        MethodContract Instance = new(Sample.MethodSignature, InheritDoc: null, [], [], [], NoThrow: false);

        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidWithoutDeclaringType()
    {
        MethodContract Instance = Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature);

        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidDuplicates()
    {
        MethodContract Instance = Sample.CreateMethodContract() with
        {
            Preconditions = [Sample.CreatePrecondition(), Sample.CreatePrecondition()],
            Postconditions = [Sample.CreatePostcondition(), Sample.CreatePostcondition()],
            Exceptions = [Sample.CreateFullTypeName(), Sample.CreateFullTypeName()],
        };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsPreconditionsValid, Is.True);
        Assert.That(Instance.IsPostconditionsValid, Is.True);
        Assert.That(Instance.IsExceptionsValid, Is.True);
        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidInvalidMember()
    {
        MethodContract InvalidSignature = Sample.CreateMethodContract(Sample.Invalid);
        MethodContract InvalidPrecondition = Sample.CreateMethodContract() with { Preconditions = [Sample.CreatePrecondition(string.Empty)] };
        MethodContract InvalidPostcondition = Sample.CreateMethodContract() with { Postconditions = [Sample.CreatePostcondition(string.Empty)] };
        MethodContract InvalidException = Sample.CreateMethodContract() with { Exceptions = [Sample.CreateFullTypeName(Sample.Invalid)] };
        MethodContract InvalidInheritDoc = Sample.CreateInheritingMethodContract() with { InheritDoc = Sample.CreateFullMethodName(Sample.Invalid) };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidSignature.IsValid, Is.False);
        Assert.That(InvalidPrecondition.IsValid, Is.False);
        Assert.That(InvalidPostcondition.IsValid, Is.False);
        Assert.That(InvalidException.IsValid, Is.False);
        Assert.That(InvalidInheritDoc.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidNoThrow()
    {
        MethodContract WithExceptions = Sample.CreateMethodContract() with { NoThrow = true };
        MethodContract WithoutExceptions = Sample.CreateMethodContract() with { NoThrow = true, Exceptions = [] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithExceptions.IsExceptionsValid, Is.True);
        Assert.That(WithExceptions.IsValid, Is.False);
        Assert.That(WithoutExceptions.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidInheritDoc()
    {
        MethodContract Inheriting = Sample.CreateInheritingMethodContract();
        MethodContract WithPreconditions = Inheriting with { Preconditions = [Sample.CreatePrecondition()] };
        MethodContract WithPostconditions = Inheriting with { Postconditions = [Sample.CreatePostcondition()] };
        MethodContract WithExceptions = Inheriting with { Exceptions = [Sample.CreateFullTypeName()] };
        MethodContract WithNoThrow = Inheriting with { NoThrow = true };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Inheriting.IsValid, Is.True);
        Assert.That(WithPreconditions.IsPreconditionsValid, Is.True);
        Assert.That(WithPreconditions.IsValid, Is.False);
        Assert.That(WithPostconditions.IsPostconditionsValid, Is.True);
        Assert.That(WithPostconditions.IsValid, Is.False);
        Assert.That(WithExceptions.IsExceptionsValid, Is.True);
        Assert.That(WithExceptions.IsValid, Is.False);
        Assert.That(WithNoThrow.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidEmptyInheritDoc()
    {
        MethodContract Inheriting = Sample.CreateInheritingMethodContract() with { InheritDoc = FullMethodName.Empty };
        MethodContract WithPreconditions = Inheriting with { Preconditions = [Sample.CreatePrecondition()] };
        MethodContract WithPostconditions = Inheriting with { Postconditions = [Sample.CreatePostcondition()] };
        MethodContract WithExceptions = Inheriting with { Exceptions = [Sample.CreateFullTypeName()] };
        MethodContract WithNoThrow = Inheriting with { NoThrow = true };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Inheriting.IsValid, Is.True);
        Assert.That(WithPreconditions.IsValid, Is.False);
        Assert.That(WithPostconditions.IsValid, Is.False);
        Assert.That(WithExceptions.IsValid, Is.False);
        Assert.That(WithNoThrow.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidExceptionAlsoInPreconditions()
    {
        FullTypeName SharedException = Sample.CreateFullTypeName();
        Precondition PreconditionWithException = Sample.CreatePrecondition() with { Exception = SharedException };
        MethodContract Instance = Sample.CreateMethodContract() with { Preconditions = [PreconditionWithException], Exceptions = [SharedException] };

        Assert.That(Instance.IsValid, Is.True);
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
        MethodContract InvalidPrecondition = Valid with { Preconditions = [Sample.CreatePrecondition(string.Empty)] };
        MethodContract InvalidPostcondition = Valid with { Postconditions = [Sample.CreatePostcondition(string.Empty)] };
        MethodContract InvalidException = Valid with { Exceptions = [Sample.CreateFullTypeName(Sample.Invalid)] };
        MethodContract Inconsistent = Valid with { NoThrow = true };
        MethodContract InheritingInconsistent = Valid with { InheritDoc = Sample.CreateFullMethodName() };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Valid.IsValidForDeclaringType(Count), Is.True);
        Assert.That(InvalidPrecondition.IsValidForDeclaringType(Count), Is.False);
        Assert.That(InvalidPostcondition.IsValidForDeclaringType(Count), Is.False);
        Assert.That(InvalidException.IsValidForDeclaringType(Count), Is.False);
        Assert.That(Inconsistent.IsValidForDeclaringType(Count), Is.False);
        Assert.That(InheritingInconsistent.IsValidForDeclaringType(Count), Is.False);
    }

    [Test]
    public void TestIsValidForDeclaringTypeNegativeCount()
    {
        MethodContract Valid = Sample.CreateMethodContract();
        MethodContract Invalid = Valid with { Preconditions = [Sample.CreatePrecondition(string.Empty)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => Valid.IsValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => Invalid.IsValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
