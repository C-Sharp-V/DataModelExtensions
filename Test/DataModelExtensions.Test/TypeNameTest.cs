namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using NUnit.Framework;

[TestFixture]
internal class TypeNameTest
{
    [TestCase(new[] { "Int32" }, new[] { 0 }, ExpectedResult = "Int32")]
    [TestCase(new[] { "List" }, new[] { 1 }, ExpectedResult = "List`1")]
    [TestCase(new[] { "Dictionary" }, new[] { 2 }, ExpectedResult = "Dictionary`2")]
    [TestCase(new[] { "Tuple" }, new[] { 12 }, ExpectedResult = "Tuple`12")]
    [TestCase(new[] { "class" }, new[] { 0 }, ExpectedResult = "class")]
    [TestCase(new[] { "Outer", "Inner" }, new[] { 1, 1 }, ExpectedResult = "Outer`1.Inner`1")]
    [TestCase(new[] { "Outer", "Plain" }, new[] { 2, 0 }, ExpectedResult = "Outer`2.Plain")]
    [TestCase(new[] { "Outer", "Inner", "Deepest" }, new[] { 1, 1, 0 }, ExpectedResult = "Outer`1.Inner`1.Deepest")]
    [TestCase(new[] { "Outer", "Plain", "Inner" }, new[] { 1, 0, 3 }, ExpectedResult = "Outer`1.Plain.Inner`3")]
    public string TestTo(string[] identifiers, int[] genericParameterCounts)
        => StringFormatHelper.ToTypeName(Sample.CreateSegments(identifiers, genericParameterCounts));

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a b")]
    [TestCase("@class")]
    [TestCase("List`1")]
    [TestCase("#ctor")]
    public void TestToInvalidIdentifier(string identifier)
        => Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment(identifier, 1)]),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'segments')"));

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("List`1")]
    public void TestToInvalidIdentifierInNestedSegment(string identifier)
        => Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment("Outer", 1), new TypeSegment(identifier, 0)]),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'segments')"));

    [Test]
    public void TestToEmptyIdentifier()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment(string.Empty, 0)]),
                    Throws.ArgumentException.With.Message.EqualTo("'' is not a valid identifier. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment("Outer", 1), new TypeSegment(string.Empty, 0)]),
                    Throws.ArgumentException.With.Message.EqualTo("'' is not a valid identifier. (Parameter 'segments')"));
    }

    [Test]
    public void TestToNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment(NullIdentifier, 0)]),
                    Throws.ArgumentException.With.Message.EqualTo("The identifier of a type segment is null. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment("Outer", 1), new TypeSegment(NullIdentifier, 0)]),
                    Throws.ArgumentException.With.Message.EqualTo("The identifier of a type segment is null. (Parameter 'segments')"));
    }

    [Test]
    public void TestToEmptySegments()
        => Assert.That(() => StringFormatHelper.ToTypeName([]),
                       Throws.ArgumentException.With.Message.EqualTo("A type name contains at least one type segment. (Parameter 'segments')"));

    [Test]
    public void TestToDefaultSegments()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToTypeName(default),
                    Throws.ArgumentException.With.Message.EqualTo("A type name contains at least one type segment. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToTypeName(default(ImmutableArray<TypeSegment>).AsSpan()),
                    Throws.ArgumentException.With.Message.EqualTo("A type name contains at least one type segment. (Parameter 'segments')"));
    }

    [Test]
    public void TestToSeparateArguments()
        => Assert.That(StringFormatHelper.ToTypeName(new TypeSegment("Outer", 1), new TypeSegment("Inner", 1)), Is.EqualTo("Outer`1.Inner`1"));

    [Test]
    public void TestToNullSegment()
    {
        TypeSegment NullSegment = Sample.CreateNull<TypeSegment>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToTypeName([NullSegment]),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment("Outer", 1), NullSegment]),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'segments')"));
    }

    [Test]
    public void TestToNegativeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment("List", Sample.NegativeCount)]),
                    Throws.ArgumentException.With.Message.EqualTo("The number of type parameters of a type segment is negative. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment("Outer", 1), new TypeSegment("List", Sample.NegativeCount)]),
                    Throws.ArgumentException.With.Message.EqualTo("The number of type parameters of a type segment is negative. (Parameter 'segments')"));
    }

    [TestCase(new[] { "Outer", "Inner" }, new[] { 0, 1 })]
    [TestCase(new[] { "Outer", "Inner" }, new[] { 0, 0 })]
    [TestCase(new[] { "Outer", "Inner", "Deepest" }, new[] { 0, 1, 1 })]
    public void TestToNonGenericFirstSegment(string[] identifiers, int[] genericParameterCounts)
        => Assert.That(() => StringFormatHelper.ToTypeName(Sample.CreateSegments(identifiers, genericParameterCounts)),
                       Throws.ArgumentException.With.Message.EqualTo("A type name with several type segments starts with a type segment that declares type parameters. (Parameter 'segments')"));

    [Test]
    public void TestToTotalCountOverflow()
        => Assert.That(() => StringFormatHelper.ToTypeName([new TypeSegment("Outer", int.MaxValue), new TypeSegment("Inner", 1)]),
                       Throws.ArgumentException.With.Message.EqualTo("The total number of type parameters exceeds int.MaxValue. (Parameter 'segments')"));

    [Test]
    public void TestToTotalCountMaximum()
        => Assert.That(StringFormatHelper.ToTypeName([new TypeSegment("Outer", 1), new TypeSegment("Inner", int.MaxValue - 1)]),
                       Is.EqualTo("Outer`1.Inner`2147483646"));

    [TestCase("Int32", new[] { "Int32" }, new[] { 0 }, 0)]
    [TestCase("List`1", new[] { "List" }, new[] { 1 }, 1)]
    [TestCase("Dictionary`2", new[] { "Dictionary" }, new[] { 2 }, 2)]
    [TestCase("Tuple`10", new[] { "Tuple" }, new[] { 10 }, 10)]
    [TestCase("Tuple`2147483647", new[] { "Tuple" }, new[] { int.MaxValue }, int.MaxValue)]
    [TestCase("class", new[] { "class" }, new[] { 0 }, 0)]
    [TestCase("Outer`1.Inner`1", new[] { "Outer", "Inner" }, new[] { 1, 1 }, 2)]
    [TestCase("Outer`2.Plain", new[] { "Outer", "Plain" }, new[] { 2, 0 }, 2)]
    [TestCase("Outer`1.Inner`1.Deepest", new[] { "Outer", "Inner", "Deepest" }, new[] { 1, 1, 0 }, 2)]
    [TestCase("Outer`1.Plain.Inner`3", new[] { "Outer", "Plain", "Inner" }, new[] { 1, 0, 3 }, 4)]
    [TestCase("Outer`1.Inner`2147483646", new[] { "Outer", "Inner" }, new[] { 1, int.MaxValue - 1 }, int.MaxValue)]
    public void TestTryParse(string typeName, string[] identifiers, int[] genericParameterCounts, int totalGenericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseTypeName(typeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSegments(identifiers, genericParameterCounts)));
        Assert.That(Parts.GenericParameterCount, Is.EqualTo(totalGenericParameterCount));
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
    [TestCase("Outer.Inner`1")]
    [TestCase("Outer.Inner")]
    [TestCase("Outer`1.")]
    [TestCase(".Inner`1")]
    [TestCase("Outer`1..Inner")]
    [TestCase("Outer`1.Inner`0")]
    [TestCase("Outer`1.Inner`01")]
    [TestCase("Outer`1.1Inner")]
    [TestCase("Outer`1.Inner`1 ")]
    [TestCase("Outer`1 .Inner")]
    [TestCase("Outer`1.Inner{System.Int32}")]
    [TestCase("Outer`1.#ctor")]
    [TestCase("Outer`2147483647.Inner`1")]
    [TestCase("Outer`1.Inner`2147483647")]
    public void TestTryParseInvalid(string typeName)
    {
        bool IsValid = StringFormatHelper.TryParseTypeName(typeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Segments, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseTypeName(string.Empty, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Segments, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullTypeName = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseTypeName(NullTypeName, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("typeName"));
    }

    [Test]
    public void TestTryParseDigitOutsideZeroToNine()
    {
        const char ArabicIndicDigitOne = (char)0x0661;
        string TypeName = $"List`{ArabicIndicDigitOne}";

        bool IsValid = StringFormatHelper.TryParseTypeName(TypeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Segments, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [TestCase("Int32")]
    [TestCase("List`1")]
    [TestCase("Dictionary`2")]
    [TestCase("Tuple`2147483647")]
    [TestCase("Outer`1.Inner`1")]
    [TestCase("Outer`1.Inner`1.Deepest")]
    [TestCase("Outer`1.Plain.Inner`3")]
    public void TestParseThenBuild(string typeName)
    {
        bool IsValid = StringFormatHelper.TryParseTypeName(typeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToTypeName(Parts.Segments.AsSpan());

        Assert.That(Result, Is.EqualTo(typeName));
    }

    [TestCase(new[] { "Int32" }, new[] { 0 })]
    [TestCase(new[] { "List" }, new[] { 1 })]
    [TestCase(new[] { "Dictionary" }, new[] { 2 })]
    [TestCase(new[] { "Outer", "Inner" }, new[] { 1, 1 })]
    [TestCase(new[] { "Outer", "Inner", "Deepest" }, new[] { 1, 1, 0 })]
    public void TestBuildThenParse(string[] identifiers, int[] genericParameterCounts)
    {
        TypeSegment[] Segments = Sample.CreateSegments(identifiers, genericParameterCounts);
        string TypeName = StringFormatHelper.ToTypeName(Segments);

        bool IsValid = StringFormatHelper.TryParseTypeName(TypeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Segments, Is.EqualTo(Segments));
    }

    [TestCase(new[] { "Int32" }, new[] { 0 })]
    [TestCase(new[] { "Tuple" }, new[] { 12 })]
    [TestCase(new[] { "Outer", "Inner" }, new[] { 1, 1 })]
    [TestCase(new[] { "Outer", "Plain" }, new[] { 2, 0 })]
    [TestCase(new[] { "Outer", "Inner" }, new[] { 1, int.MaxValue - 1 })]
    public void TestAreValidTypeSegments(string[] identifiers, int[] genericParameterCounts)
        => Assert.That(StringFormatHelper.AreValidTypeSegments(Sample.CreateSegments(identifiers, genericParameterCounts)), Is.True);

    [TestCase(new[] { "1x" }, new[] { 1 })]
    [TestCase(new[] { "#ctor" }, new[] { 0 })]
    [TestCase(new[] { "Outer", "a.b" }, new[] { 1, 0 })]
    [TestCase(new[] { "List" }, new[] { Sample.NegativeCount })]
    [TestCase(new[] { "Outer", "List" }, new[] { 1, Sample.NegativeCount })]
    [TestCase(new[] { "Outer", "Inner" }, new[] { 0, 1 })]
    [TestCase(new[] { "Outer", "Inner", "Deepest" }, new[] { 0, 1, 1 })]
    [TestCase(new[] { "Outer", "Inner" }, new[] { int.MaxValue, 1 })]
    public void TestAreValidTypeSegmentsInvalid(string[] identifiers, int[] genericParameterCounts)
        => Assert.That(StringFormatHelper.AreValidTypeSegments(Sample.CreateSegments(identifiers, genericParameterCounts)), Is.False);

    [Test]
    public void TestAreValidTypeSegmentsEmpty()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.AreValidTypeSegments([]), Is.False);
        Assert.That(StringFormatHelper.AreValidTypeSegments(default), Is.False);
        Assert.That(StringFormatHelper.AreValidTypeSegments(default(ImmutableArray<TypeSegment>).AsSpan()), Is.False);
    }

    [Test]
    public void TestAreValidTypeSegmentsEmptyIdentifier()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.AreValidTypeSegments([new TypeSegment(string.Empty, 0)]), Is.False);
        Assert.That(StringFormatHelper.AreValidTypeSegments([new TypeSegment("Outer", 1), new TypeSegment(string.Empty, 0)]), Is.False);
    }

    [Test]
    public void TestAreValidTypeSegmentsNull()
    {
        TypeSegment NullSegment = Sample.CreateNull<TypeSegment>();
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.AreValidTypeSegments([NullSegment]), Is.False);
        Assert.That(StringFormatHelper.AreValidTypeSegments([new TypeSegment("Outer", 1), NullSegment]), Is.False);
        Assert.That(StringFormatHelper.AreValidTypeSegments([new TypeSegment(NullIdentifier, 0)]), Is.False);
        Assert.That(StringFormatHelper.AreValidTypeSegments([new TypeSegment("Outer", 1), new TypeSegment(NullIdentifier, 0)]), Is.False);
    }
}
