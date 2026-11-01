namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using System.Globalization;
using NUnit.Framework;

[TestFixture]
internal class IdentifierHelperTest
{
    [TestCase("Foo", ExpectedResult = true)]
    [TestCase("foo", ExpectedResult = true)]
    [TestCase("_foo", ExpectedResult = true)]
    [TestCase("__foo", ExpectedResult = true)]
    [TestCase("_", ExpectedResult = true)]
    [TestCase("foo1", ExpectedResult = true)]
    [TestCase("foo_bar", ExpectedResult = true)]
    [TestCase("_foo_bar", ExpectedResult = true)]
    [TestCase("class", ExpectedResult = true)]
    [TestCase("int", ExpectedResult = true)]
    [TestCase("1foo", ExpectedResult = false)]
    [TestCase("@class", ExpectedResult = false)]
    [TestCase("a.b", ExpectedResult = false)]
    [TestCase("a b", ExpectedResult = false)]
    [TestCase("a-b", ExpectedResult = false)]
    [TestCase(" Foo", ExpectedResult = false)]
    [TestCase("_ Foo", ExpectedResult = false)]
    [TestCase("Foo ", ExpectedResult = false)]
    [TestCase("Foo`1", ExpectedResult = false)]
    [TestCase("#ctor", ExpectedResult = false)]
    public bool TestIsValidIdentifier(string identifier)
        => IdentifierHelper.IsValidIdentifier(identifier);

    [Test]
    public void TestEmpty()
        => Assert.That(IdentifierHelper.IsValidIdentifier(string.Empty), Is.False);

    [Test]
    public void TestNull()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        Assert.That(() => IdentifierHelper.IsValidIdentifier(NullIdentifier),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [TestCase(0x00C9, UnicodeCategory.UppercaseLetter)]
    [TestCase(0x00E9, UnicodeCategory.LowercaseLetter)]
    [TestCase(0x01C5, UnicodeCategory.TitlecaseLetter)]
    [TestCase(0x02B0, UnicodeCategory.ModifierLetter)]
    [TestCase(0x05D0, UnicodeCategory.OtherLetter)]
    [TestCase(0x2160, UnicodeCategory.LetterNumber)]
    public void TestStartCharacter(int code, UnicodeCategory category)
    {
        char Character = (char)code;
        string AsFirst = $"{Character}a";
        string AsOther = $"a{Character}";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(char.GetUnicodeCategory(Character), Is.EqualTo(category));
        Assert.That(IdentifierHelper.IsValidIdentifier(AsFirst), Is.True);
        Assert.That(IdentifierHelper.IsValidIdentifier(AsOther), Is.True);
    }

    [TestCase(0x0031, UnicodeCategory.DecimalDigitNumber)]
    [TestCase(0x0661, UnicodeCategory.DecimalDigitNumber)]
    [TestCase(0x203F, UnicodeCategory.ConnectorPunctuation)]
    [TestCase(0x0301, UnicodeCategory.NonSpacingMark)]
    [TestCase(0x0903, UnicodeCategory.SpacingCombiningMark)]
    [TestCase(0x00AD, UnicodeCategory.Format)]
    public void TestPartCharacter(int code, UnicodeCategory category)
    {
        char Character = (char)code;
        string AsFirst = $"{Character}a";
        string AsOther = $"a{Character}";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(char.GetUnicodeCategory(Character), Is.EqualTo(category));
        Assert.That(IdentifierHelper.IsValidIdentifier(AsFirst), Is.False);
        Assert.That(IdentifierHelper.IsValidIdentifier(AsOther), Is.True);
    }

    [TestCase(0x0024, UnicodeCategory.CurrencySymbol)]
    [TestCase(0x00B2, UnicodeCategory.OtherNumber)]
    [TestCase(0x2010, UnicodeCategory.DashPunctuation)]
    [TestCase(0x00A0, UnicodeCategory.SpaceSeparator)]
    [TestCase(0x005C, UnicodeCategory.OtherPunctuation)]
    [TestCase(0xD835, UnicodeCategory.Surrogate)]
    public void TestOtherCharacter(int code, UnicodeCategory category)
    {
        char Character = (char)code;
        string AsFirst = $"{Character}a";
        string AsOther = $"a{Character}";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(char.GetUnicodeCategory(Character), Is.EqualTo(category));
        Assert.That(IdentifierHelper.IsValidIdentifier(AsFirst), Is.False);
        Assert.That(IdentifierHelper.IsValidIdentifier(AsOther), Is.False);
    }

    [Test]
    public void TestUnicodeEscapeSequence()
    {
        const char Backslash = (char)0x005C;
        string Identifier = $"{Backslash}u0041bc";

        Assert.That(IdentifierHelper.IsValidIdentifier(Identifier), Is.False);
    }

    [Test]
    public void TestCharacterOutsideBasicMultilingualPlane()
    {
        const int MathematicalBoldCapitalA = 0x1D400;
        string Identifier = char.ConvertFromUtf32(MathematicalBoldCapitalA);

        Assert.That(IdentifierHelper.IsValidIdentifier(Identifier), Is.False);
    }

    [TestCase("System", "Text")]
    [TestCase("Collections", "Generic")]
    [TestCase("class", "event")]
    public void TestAreValidIdentifiers(string first, string second)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IdentifierHelper.AreValidIdentifiers([first]), Is.True);
        Assert.That(IdentifierHelper.AreValidIdentifiers([first, second]), Is.True);
    }

    [TestCase("System", "1x")]
    [TestCase("System", "a.b")]
    [TestCase("System", "a b")]
    [TestCase("System", "@class")]
    [TestCase("System", "List`1")]
    [TestCase("1x", "System")]
    public void TestAreValidIdentifiersInvalid(string first, string second)
        => Assert.That(IdentifierHelper.AreValidIdentifiers([first, second]), Is.False);

    [Test]
    public void TestAreValidIdentifiersEmptyIdentifier()
        => Assert.That(IdentifierHelper.AreValidIdentifiers(["System", string.Empty]), Is.False);

    [Test]
    public void TestAreValidIdentifiersNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IdentifierHelper.AreValidIdentifiers(["System", NullIdentifier]), Is.False);
        Assert.That(IdentifierHelper.AreValidIdentifiers([NullIdentifier]), Is.False);
    }

    [Test]
    public void TestAreValidIdentifiersEmpty()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IdentifierHelper.AreValidIdentifiers([]), Is.True);
        Assert.That(IdentifierHelper.AreValidIdentifiers(default), Is.True);
        Assert.That(IdentifierHelper.AreValidIdentifiers(default(ImmutableArray<string>).AsSpan()), Is.True);
    }
}
