namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class PreconditionExtensionTest
{
    [Test]
    public void TestIsConditionEmpty()
    {
        Precondition Empty = Sample.CreatePrecondition(string.Empty);
        Precondition NotEmpty = Sample.CreatePrecondition();
        Precondition WhiteSpace = Sample.CreatePrecondition(" ");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsConditionEmpty, Is.True);
        Assert.That(NotEmpty.IsConditionEmpty, Is.False);
        Assert.That(WhiteSpace.IsConditionEmpty, Is.False);
    }

    [TestCase("System", "ArgumentNullException", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", "KeyNotFoundException", ExpectedResult = true)]
    [TestCase("not valid", "ArgumentNullException", ExpectedResult = false)]
    [TestCase("System", "not valid", ExpectedResult = false)]
    public bool TestIsExceptionValid(string @namespace, string typeName)
    {
        Precondition Instance = Sample.CreatePrecondition() with { Exception = new FullTypeName(@namespace, typeName) };

        return Instance.IsExceptionValid;
    }

    [TestCase(ConditionSource.Manual, ExpectedResult = true)]
    [TestCase(ConditionSource.Declared, ExpectedResult = true)]
    [TestCase(ConditionSource.Inferred, ExpectedResult = true)]
    [TestCase((ConditionSource)3, ExpectedResult = false)]
    [TestCase((ConditionSource)(-1), ExpectedResult = false)]
    [TestCase((ConditionSource)int.MaxValue, ExpectedResult = false)]
    public bool TestIsSourceValid(ConditionSource source)
    {
        Precondition Instance = Sample.CreatePrecondition() with { Source = source };

        return Instance.IsSourceValid;
    }

    [TestCase(ConditionSource.Manual, ExpectedResult = true)]
    [TestCase(ConditionSource.Declared, ExpectedResult = true)]
    [TestCase(ConditionSource.Inferred, ExpectedResult = true)]
    [TestCase((ConditionSource)3, ExpectedResult = false)]
    [TestCase((ConditionSource)(-1), ExpectedResult = false)]
    public bool TestIsValidSource(ConditionSource source)
    {
        Precondition Instance = Sample.CreatePrecondition() with { Source = source };

        return Instance.IsValid;
    }

    [Test]
    public void TestIsValid()
        => Assert.That(Sample.CreatePrecondition().IsValid, Is.True);

    [Test]
    public void TestIsValidEmptyDescription()
    {
        Precondition Instance = Sample.CreatePrecondition() with { Description = string.Empty };

        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidEmptyCondition()
    {
        Precondition Instance = Sample.CreatePrecondition(string.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsExceptionValid, Is.True);
        Assert.That(Instance.IsValid, Is.False);
    }

    [Test]
    public void TestIsValidInvalidException()
    {
        Precondition Instance = Sample.CreatePrecondition() with { Exception = Sample.CreateFullTypeName(Sample.Invalid) };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsConditionEmpty, Is.False);
        Assert.That(Instance.IsExceptionValid, Is.False);
        Assert.That(Instance.IsValid, Is.False);
    }
}
