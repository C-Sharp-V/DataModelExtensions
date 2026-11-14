namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class MemberContractExtensionTest
{
    [Test]
    public void TestIsPreconditionsValid()
    {
        MemberContract Empty = Sample.CreateMemberContract() with { Preconditions = [] };
        MemberContract Valid = Sample.CreateMemberContract() with { Preconditions = [Sample.CreatePrecondition(), Sample.CreatePrecondition("index >= 0")] };
        MemberContract EmptyCondition = Sample.CreateMemberContract() with { Preconditions = [Sample.CreatePrecondition(), Sample.CreatePrecondition(string.Empty)] };
        Precondition InvalidExceptionPrecondition = Sample.CreatePrecondition() with { Exception = Sample.CreateFullTypeName(Sample.Invalid) };
        MemberContract InvalidException = Sample.CreateMemberContract() with { Preconditions = [InvalidExceptionPrecondition, Sample.CreatePrecondition()] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsPreconditionsValid, Is.True);
        Assert.That(Valid.IsPreconditionsValid, Is.True);
        Assert.That(EmptyCondition.IsPreconditionsValid, Is.False);
        Assert.That(InvalidException.IsPreconditionsValid, Is.False);
    }

    [Test]
    public void TestIsPostconditionsValid()
    {
        MemberContract Empty = Sample.CreateMemberContract() with { Postconditions = [] };
        MemberContract Valid = Sample.CreateMemberContract() with { Postconditions = [Sample.CreatePostcondition(), Sample.CreatePostcondition("result < 10")] };
        MemberContract EmptyCondition = Sample.CreateMemberContract() with { Postconditions = [Sample.CreatePostcondition(), Sample.CreatePostcondition(string.Empty)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsPostconditionsValid, Is.True);
        Assert.That(Valid.IsPostconditionsValid, Is.True);
        Assert.That(EmptyCondition.IsPostconditionsValid, Is.False);
    }

    [Test]
    public void TestIsExceptionsValid()
    {
        MemberContract Empty = Sample.CreateMemberContract() with { Exceptions = [] };
        MemberContract Valid = Sample.CreateMemberContract() with { Exceptions = [Sample.CreateFullTypeName(), Sample.CreateFullTypeName("FormatException")] };
        MemberContract Invalid = Sample.CreateMemberContract() with { Exceptions = [Sample.CreateFullTypeName(), Sample.CreateFullTypeName(Sample.Invalid)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsExceptionsValid, Is.True);
        Assert.That(Valid.IsExceptionsValid, Is.True);
        Assert.That(Invalid.IsExceptionsValid, Is.False);
    }

    [Test]
    public void TestIsValid()
        => Assert.That(Sample.CreateMemberContract().IsValid, Is.True);

    [Test]
    public void TestIsValidEmpty()
    {
        MemberContract Instance = new([], [], [], ThrowBehavior.Unspecified);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsValid, Is.True);
        Assert.That(MemberContract.Empty.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidDuplicates()
    {
        MemberContract Instance = Sample.CreateMemberContract() with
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
        MemberContract InvalidPrecondition = Sample.CreateMemberContract() with { Preconditions = [Sample.CreatePrecondition(string.Empty)] };
        MemberContract InvalidPostcondition = Sample.CreateMemberContract() with { Postconditions = [Sample.CreatePostcondition(string.Empty)] };
        MemberContract InvalidException = Sample.CreateMemberContract() with { Exceptions = [Sample.CreateFullTypeName(Sample.Invalid)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidPrecondition.IsValid, Is.False);
        Assert.That(InvalidPostcondition.IsValid, Is.False);
        Assert.That(InvalidException.IsValid, Is.False);
    }

    [TestCase(ThrowBehavior.Unspecified, ExpectedResult = true)]
    [TestCase(ThrowBehavior.NoThrow, ExpectedResult = true)]
    [TestCase(ThrowBehavior.MayThrow, ExpectedResult = true)]
    [TestCase((ThrowBehavior)3, ExpectedResult = false)]
    [TestCase((ThrowBehavior)(-1), ExpectedResult = false)]
    [TestCase((ThrowBehavior)int.MaxValue, ExpectedResult = false)]
    public bool TestIsThrowBehaviorValid(ThrowBehavior throwBehavior)
    {
        MemberContract Instance = MemberContract.Empty with { ThrowBehavior = throwBehavior };

        return Instance.IsThrowBehaviorValid;
    }

    [TestCase(ThrowBehavior.Unspecified, ExpectedResult = true)]
    [TestCase(ThrowBehavior.NoThrow, ExpectedResult = true)]
    [TestCase(ThrowBehavior.MayThrow, ExpectedResult = true)]
    [TestCase((ThrowBehavior)3, ExpectedResult = false)]
    [TestCase((ThrowBehavior)(-1), ExpectedResult = false)]
    public bool TestIsValidThrowBehavior(ThrowBehavior throwBehavior)
    {
        MemberContract Instance = Sample.CreateMemberContract() with { ThrowBehavior = throwBehavior, Exceptions = [] };

        return Instance.IsValid;
    }

    [TestCase(ThrowBehavior.Unspecified, ExpectedResult = true)]
    [TestCase(ThrowBehavior.NoThrow, ExpectedResult = false)]
    [TestCase(ThrowBehavior.MayThrow, ExpectedResult = true)]
    public bool TestIsValidThrowBehaviorWithExceptions(ThrowBehavior throwBehavior)
    {
        MemberContract Instance = Sample.CreateMemberContract() with { ThrowBehavior = throwBehavior };

        Assert.That(Instance.IsExceptionsValid, Is.True);

        return Instance.IsValid;
    }

    [Test]
    public void TestIsValidWithInheritedContract()
    {
        MemberContract Local = Sample.CreateMemberContract();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Local.IsValidWithInheritedContract(Sample.CreateMemberContract()), Is.True);
        Assert.That(Local.IsValidWithInheritedContract(MemberContract.Empty), Is.True);
        Assert.That(MemberContract.Empty.IsValidWithInheritedContract(Local), Is.True);
        Assert.That(MemberContract.Empty.IsValidWithInheritedContract(MemberContract.Empty), Is.True);
    }

    [Test]
    public void TestIsValidWithInheritedContractInvalidLocal()
    {
        MemberContract InvalidLocal = Sample.CreateMemberContract() with { ThrowBehavior = ThrowBehavior.NoThrow };

        Assert.That(InvalidLocal.IsValidWithInheritedContract(MemberContract.Empty), Is.False);
    }

    // Local throw behavior, local exceptions, inherited throw behavior, inherited exceptions.
    [TestCase(ThrowBehavior.Unspecified, false, ThrowBehavior.NoThrow, false, ExpectedResult = true)]
    [TestCase(ThrowBehavior.Unspecified, true, ThrowBehavior.NoThrow, false, ExpectedResult = false)]
    [TestCase(ThrowBehavior.MayThrow, true, ThrowBehavior.NoThrow, false, ExpectedResult = true)]
    [TestCase(ThrowBehavior.NoThrow, false, ThrowBehavior.Unspecified, true, ExpectedResult = true)]
    [TestCase(ThrowBehavior.NoThrow, false, ThrowBehavior.MayThrow, true, ExpectedResult = true)]
    [TestCase(ThrowBehavior.NoThrow, false, ThrowBehavior.NoThrow, false, ExpectedResult = true)]
    [TestCase(ThrowBehavior.Unspecified, false, ThrowBehavior.Unspecified, true, ExpectedResult = true)]
    [TestCase(ThrowBehavior.MayThrow, false, ThrowBehavior.NoThrow, true, ExpectedResult = true)]
    public bool TestIsValidWithInheritedContractThrowBehavior(ThrowBehavior localThrowBehavior, bool hasLocalExceptions, ThrowBehavior inheritedThrowBehavior, bool hasInheritedExceptions)
    {
        MemberContract Local = MemberContract.Empty with { ThrowBehavior = localThrowBehavior, Exceptions = hasLocalExceptions ? [Sample.CreateFullTypeName()] : [] };
        MemberContract Inherited = MemberContract.Empty with { ThrowBehavior = inheritedThrowBehavior, Exceptions = hasInheritedExceptions ? [Sample.CreateFullTypeName()] : [] };

        return Local.IsValidWithInheritedContract(Inherited);
    }

    [Test]
    public void TestIsValidWithInheritedContractInvalidInheritedThrowBehavior()
    {
        MemberContract Inherited = MemberContract.Empty with { ThrowBehavior = (ThrowBehavior)3 };
        MemberContract Unspecified = MemberContract.Empty;
        MemberContract MayThrow = MemberContract.Empty with { ThrowBehavior = ThrowBehavior.MayThrow };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Unspecified.IsValidWithInheritedContract(Inherited), Is.False);
        Assert.That(MayThrow.IsValidWithInheritedContract(Inherited), Is.True);
    }

    [Test]
    public void TestIsValidWithInheritedContractInvalidInheritedPrecondition()
    {
        MemberContract Inherited = MemberContract.Empty with { Preconditions = [Sample.CreatePrecondition(string.Empty)] };
        MemberContract WithoutPreconditions = Sample.CreateMemberContract() with { Preconditions = [] };
        MemberContract WithPreconditions = Sample.CreateMemberContract();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithoutPreconditions.IsValidWithInheritedContract(Inherited), Is.False);
        Assert.That(WithPreconditions.IsValidWithInheritedContract(Inherited), Is.True);
    }

    [Test]
    public void TestIsValidWithInheritedContractInvalidInheritedMember()
    {
        MemberContract InvalidPostcondition = MemberContract.Empty with { Postconditions = [Sample.CreatePostcondition(string.Empty)] };
        MemberContract InvalidException = MemberContract.Empty with { Exceptions = [Sample.CreateFullTypeName(Sample.Invalid)] };
        MemberContract Local = Sample.CreateMemberContract();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Local.IsValidWithInheritedContract(InvalidPostcondition), Is.False);
        Assert.That(Local.IsValidWithInheritedContract(InvalidException), Is.False);
    }

    [Test]
    public void TestIsValidWithInheritedContractInvalidInheritedExceptionRemoved()
    {
        MemberContract Inherited = MemberContract.Empty with { Exceptions = [Sample.CreateFullTypeName(Sample.Invalid)] };
        MemberContract NoThrow = MemberContract.Empty with { ThrowBehavior = ThrowBehavior.NoThrow };
        MemberContract MayThrow = MemberContract.Empty with { ThrowBehavior = ThrowBehavior.MayThrow };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(NoThrow.IsValidWithInheritedContract(Inherited), Is.True);
        Assert.That(MayThrow.IsValidWithInheritedContract(Inherited), Is.False);
    }

    [Test]
    public void TestIsValidWithInheritedContractRemovedPreconditions()
    {
        MemberContract Inherited = Sample.CreateMemberContract();
        MemberContract Local = MemberContract.Empty with { Preconditions = [Sample.CreatePrecondition("true") with { Exception = Sample.CreateFullTypeName() }] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Local.IsValid, Is.True);
        Assert.That(Local.IsValidWithInheritedContract(Inherited), Is.True);
    }

    [Test]
    public void TestIsValidWithInheritedContractNull()
    {
        MemberContract NullContract = Sample.CreateNull<MemberContract>();

        Assert.That(() => MemberContract.Empty.IsValidWithInheritedContract(NullContract), Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("inheritedContract"));
    }

    [Test]
    public void TestIsValidExceptionAlsoInPreconditions()
    {
        FullTypeName SharedException = Sample.CreateFullTypeName();
        Precondition PreconditionWithException = Sample.CreatePrecondition() with { Exception = SharedException };
        MemberContract Instance = Sample.CreateMemberContract() with { Preconditions = [PreconditionWithException], Exceptions = [SharedException] };

        Assert.That(Instance.IsValid, Is.True);
    }
}
