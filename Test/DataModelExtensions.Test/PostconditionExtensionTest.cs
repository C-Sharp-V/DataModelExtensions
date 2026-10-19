namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class PostconditionExtensionTest
{
    [Test]
    public void TestIsConditionEmpty()
    {
        Postcondition Empty = Sample.CreatePostcondition(string.Empty);
        Postcondition NotEmpty = Sample.CreatePostcondition();
        Postcondition WhiteSpace = Sample.CreatePostcondition(" ");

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
        Postcondition Instance = Sample.CreatePostcondition() with { Source = source };

        return Instance.IsSourceValid;
    }

    [TestCase(ConditionSource.Manual, ExpectedResult = true)]
    [TestCase(ConditionSource.Declared, ExpectedResult = true)]
    [TestCase(ConditionSource.Inferred, ExpectedResult = true)]
    [TestCase((ConditionSource)3, ExpectedResult = false)]
    [TestCase((ConditionSource)(-1), ExpectedResult = false)]
    public bool TestIsValidSource(ConditionSource source)
    {
        Postcondition Instance = Sample.CreatePostcondition() with { Source = source };

        return Instance.IsValid;
    }

    [Test]
    public void TestIsValid()
        => Assert.That(Sample.CreatePostcondition().IsValid, Is.True);

    [Test]
    public void TestIsValidEmptyDescription()
    {
        Postcondition Instance = Sample.CreatePostcondition() with { Description = string.Empty };

        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidEmptyCondition()
        => Assert.That(Sample.CreatePostcondition(string.Empty).IsValid, Is.False);
}
