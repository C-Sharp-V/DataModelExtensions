namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class InvariantExtensionTest
{
    [Test]
    public void TestIsConditionEmpty()
    {
        Invariant Empty = Sample.CreateInvariant(string.Empty);
        Invariant NotEmpty = Sample.CreateInvariant();
        Invariant WhiteSpace = Sample.CreateInvariant(" ");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsConditionEmpty, Is.True);
        Assert.That(NotEmpty.IsConditionEmpty, Is.False);
        Assert.That(WhiteSpace.IsConditionEmpty, Is.False);
    }

    [TestCase(ConditionSource.Manual, ExpectedResult = true)]
    [TestCase(ConditionSource.Declared, ExpectedResult = true)]
    [TestCase(ConditionSource.Inferred, ExpectedResult = true)]
    [TestCase((ConditionSource)3, ExpectedResult = false)]
    [TestCase((ConditionSource)(-1), ExpectedResult = false)]
    [TestCase((ConditionSource)int.MaxValue, ExpectedResult = false)]
    public bool TestIsSourceValid(ConditionSource source)
    {
        Invariant Instance = Sample.CreateInvariant() with { Source = source };

        return Instance.IsSourceValid;
    }

    [TestCase(ConditionSource.Manual, ExpectedResult = true)]
    [TestCase(ConditionSource.Declared, ExpectedResult = true)]
    [TestCase(ConditionSource.Inferred, ExpectedResult = true)]
    [TestCase((ConditionSource)3, ExpectedResult = false)]
    [TestCase((ConditionSource)(-1), ExpectedResult = false)]
    public bool TestIsValidSource(ConditionSource source)
    {
        Invariant Instance = Sample.CreateInvariant() with { Source = source };

        return Instance.IsValid;
    }

    [Test]
    public void TestIsValid()
        => Assert.That(Sample.CreateInvariant().IsValid, Is.True);

    [Test]
    public void TestIsValidEmptyDescription()
    {
        Invariant Instance = Sample.CreateInvariant() with { Description = string.Empty };

        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidEmptyCondition()
        => Assert.That(Sample.CreateInvariant(string.Empty).IsValid, Is.False);

    [Test]
    public void TestIsValidEmpty()
        => Assert.That(Invariant.Empty.IsValid, Is.False);
}
