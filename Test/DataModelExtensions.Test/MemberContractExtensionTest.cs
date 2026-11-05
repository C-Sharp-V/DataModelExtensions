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
        MemberContract Instance = new([], [], [], NoThrow: false);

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

    [Test]
    public void TestIsValidNoThrow()
    {
        MemberContract WithExceptions = Sample.CreateMemberContract() with { NoThrow = true };
        MemberContract WithoutExceptions = Sample.CreateMemberContract() with { NoThrow = true, Exceptions = [] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithExceptions.IsExceptionsValid, Is.True);
        Assert.That(WithExceptions.IsValid, Is.False);
        Assert.That(WithoutExceptions.IsValid, Is.True);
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
