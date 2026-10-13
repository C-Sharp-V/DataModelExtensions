namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class TypeNameTest
{
    [TestCase("Int32", 0, ExpectedResult = "Int32")]
    [TestCase("List", 1, ExpectedResult = "List`1")]
    [TestCase("Dictionary", 2, ExpectedResult = "Dictionary`2")]
    [TestCase("Tuple", 12, ExpectedResult = "Tuple`12")]
    [TestCase("class", 0, ExpectedResult = "class")]
    public string TestTo(string identifier, int genericParameterCount)
        => StringFormatHelper.ToTypeName(identifier, genericParameterCount);

    [TestCase("Int32", 0, ExpectedResult = "Int32")]
    [TestCase("List", 1, ExpectedResult = "List`1")]
    [TestCase("Dictionary", 2, ExpectedResult = "Dictionary`2")]
    public string TestToFromTuple(string identifier, int genericParameterCount)
        => StringFormatHelper.ToTypeName((identifier, genericParameterCount));

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a b")]
    [TestCase("@class")]
    [TestCase("List`1")]
    [TestCase("#ctor")]
    public void TestToInvalidIdentifier(string identifier)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToTypeName(identifier, genericParameterCount: 1), Throws.TypeOf<ArgumentException>());
        Assert.That(() => StringFormatHelper.ToTypeName((identifier, 1)), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void TestToEmptyIdentifier()
        => Assert.That(() => StringFormatHelper.ToTypeName(string.Empty, genericParameterCount: 0), Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToTypeName(NullIdentifier, genericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToTypeName((NullIdentifier, 0)),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [Test]
    public void TestToNegativeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToTypeName("List", Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.ToTypeName(("List", Sample.NegativeCount)), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("Int32", "Int32", 0)]
    [TestCase("List`1", "List", 1)]
    [TestCase("Dictionary`2", "Dictionary", 2)]
    [TestCase("Tuple`10", "Tuple", 10)]
    [TestCase("Tuple`2147483647", "Tuple", int.MaxValue)]
    [TestCase("class", "class", 0)]
    public void TestTryParse(string typeName, string identifier, int genericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseTypeName(typeName, out (string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
        Assert.That(Parts.GenericParameterCount, Is.EqualTo(genericParameterCount));
    }

    [TestCase("List`0")]
    [TestCase("List`01")]
    [TestCase("List`")]
    [TestCase("`1")]
    [TestCase("List`1`1")]
    [TestCase("List``1")]
    [TestCase("List`x")]
    [TestCase("List`-1")]
    [TestCase("List`+1")]
    [TestCase("List` 1")]
    [TestCase("List`1 ")]
    [TestCase(" List`1")]
    [TestCase("List`2147483648")]
    [TestCase("System.Int32")]
    [TestCase("1List")]
    [TestCase("@List")]
    [TestCase("#ctor")]
    [TestCase("List{System.Int32}")]
    public void TestTryParseInvalid(string typeName)
    {
        bool IsValid = StringFormatHelper.TryParseTypeName(typeName, out (string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseTypeName(string.Empty, out (string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullTypeName = Sample.CreateNull<string>();
        Assert.That(() => StringFormatHelper.TryParseTypeName(NullTypeName, out _), Throws.TypeOf<ArgumentNullException>());
    }

    [Test]
    public void TestTryParseDigitOutsideZeroToNine()
    {
        const char ArabicIndicDigitOne = (char)0x0661;
        string TypeName = $"List`{ArabicIndicDigitOne}";

        bool IsValid = StringFormatHelper.TryParseTypeName(TypeName, out (string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [TestCase("Int32")]
    [TestCase("List`1")]
    [TestCase("Dictionary`2")]
    [TestCase("Tuple`2147483647")]
    public void TestParseThenBuild(string typeName)
    {
        bool IsValid = StringFormatHelper.TryParseTypeName(typeName, out (string Identifier, int GenericParameterCount) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToTypeName(Parts);

        Assert.That(Result, Is.EqualTo(typeName));
    }

    [TestCase("Int32", 0)]
    [TestCase("List", 1)]
    [TestCase("Dictionary", 2)]
    public void TestBuildThenParse(string identifier, int genericParameterCount)
    {
        string TypeName = StringFormatHelper.ToTypeName(identifier, genericParameterCount);

        bool IsValid = StringFormatHelper.TryParseTypeName(TypeName, out (string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
        Assert.That(Parts.GenericParameterCount, Is.EqualTo(genericParameterCount));
    }
}
