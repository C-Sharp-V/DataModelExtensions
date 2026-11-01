namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using NUnit.Framework;

[TestFixture]
internal class DeclaringTypeSignatureTest
{
    [TestCase("System", new[] { "Int32" }, new[] { 0 }, ExpectedResult = "System.Int32")]
    [TestCase("System.Text", new[] { "StringBuilder" }, new[] { 0 }, ExpectedResult = "System.Text.StringBuilder")]
    [TestCase("System.Collections.Generic", new[] { "List" }, new[] { 1 }, ExpectedResult = "System.Collections.Generic.List`1")]
    [TestCase("System.Collections.Generic", new[] { "Dictionary" }, new[] { 2 }, ExpectedResult = "System.Collections.Generic.Dictionary`2")]
    [TestCase("Ns", new[] { "Outer", "Inner" }, new[] { 1, 1 }, ExpectedResult = "Ns.Outer`1.Inner`1")]
    [TestCase("Ns", new[] { "Outer", "Inner", "Deepest" }, new[] { 1, 1, 0 }, ExpectedResult = "Ns.Outer`1.Inner`1.Deepest")]
    [TestCase("Ns.NonGenericOuter", new[] { "Nested" }, new[] { 0 }, ExpectedResult = "Ns.NonGenericOuter.Nested")]
    [TestCase("Ns.NonGenericOuter", new[] { "Outer", "Plain" }, new[] { 1, 0 }, ExpectedResult = "Ns.NonGenericOuter.Outer`1.Plain")]
    public string TestTo(string namespaceQualifiedName, string[] identifiers, int[] genericParameterCounts)
        => StringFormatHelper.ToDeclaringTypeSignature(namespaceQualifiedName, Sample.CreateSegments(identifiers, genericParameterCounts));

    [TestCase("not valid")]
    [TestCase("System.")]
    [TestCase(".System")]
    [TestCase("System.List`1")]
    public void TestToInvalidNamespace(string namespaceQualifiedName)
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(namespaceQualifiedName, [new TypeSegment("Int32", 0)]),
                       Throws.ArgumentException.With.Message.EqualTo($"'{namespaceQualifiedName}' is not a valid namespace qualified name. (Parameter 'namespaceQualifiedName')"));

    [Test]
    public void TestToNullNamespace()
    {
        string NullNamespace = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(NullNamespace, [new TypeSegment("Int32", 0)]),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
    }

    [Test]
    public void TestToDefaultSegments()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, default),
                    Throws.ArgumentException.With.Message.EqualTo("A type name contains at least one type segment. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, default(ImmutableArray<TypeSegment>).AsSpan()),
                    Throws.ArgumentException.With.Message.EqualTo("A type name contains at least one type segment. (Parameter 'segments')"));
    }

    [Test]
    public void TestToSeparateArguments()
        => Assert.That(StringFormatHelper.ToDeclaringTypeSignature("Ns", new TypeSegment("Outer", 1), new TypeSegment("Inner", 1)), Is.EqualTo("Ns.Outer`1.Inner`1"));

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a b")]
    [TestCase("@class")]
    [TestCase("List`1")]
    [TestCase("#ctor")]
    public void TestToInvalidIdentifier(string identifier)
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, [new TypeSegment(identifier, 0)]),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'segments')"));

    [Test]
    public void TestToEmptyNamespace()
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(string.Empty, [new TypeSegment("Int32", 0)]),
                       Throws.ArgumentException.With.Message.EqualTo("'' is not a valid namespace qualified name. (Parameter 'namespaceQualifiedName')"));

    [Test]
    public void TestToEmptyIdentifier()
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, [new TypeSegment(string.Empty, 0)]),
                       Throws.ArgumentException.With.Message.EqualTo("'' is not a valid identifier. (Parameter 'segments')"));

    [Test]
    public void TestToEmptySegments()
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, []),
                       Throws.ArgumentException.With.Message.EqualTo("A type name contains at least one type segment. (Parameter 'segments')"));

    [Test]
    public void TestToNegativeCount()
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, [new TypeSegment("Int32", Sample.NegativeCount)]),
                       Throws.ArgumentException.With.Message.EqualTo("The number of type parameters of a type segment is negative. (Parameter 'segments')"));

    [Test]
    public void TestToNonGenericFirstSegment()
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, [new TypeSegment("Outer", 0), new TypeSegment("Inner", 1)]),
                       Throws.ArgumentException.With.Message.EqualTo("A type name with several type segments starts with a type segment that declares type parameters. (Parameter 'segments')"));

    [TestCase("System.Int32", "System", new[] { "Int32" }, new[] { 0 }, 0)]
    [TestCase("System.Text.StringBuilder", "System.Text", new[] { "StringBuilder" }, new[] { 0 }, 0)]
    [TestCase("System.Collections.Generic.List`1", "System.Collections.Generic", new[] { "List" }, new[] { 1 }, 1)]
    [TestCase("System.Collections.Generic.Dictionary`2", "System.Collections.Generic", new[] { "Dictionary" }, new[] { 2 }, 2)]
    [TestCase("System.Tuple`2147483647", "System", new[] { "Tuple" }, new[] { int.MaxValue }, int.MaxValue)]
    [TestCase("Ns.Outer`1.Inner`1", "Ns", new[] { "Outer", "Inner" }, new[] { 1, 1 }, 2)]
    [TestCase("Ns.Outer`1.Inner`1.Deepest", "Ns", new[] { "Outer", "Inner", "Deepest" }, new[] { 1, 1, 0 }, 2)]
    [TestCase("Ns.NonGenericOuter.Nested", "Ns.NonGenericOuter", new[] { "Nested" }, new[] { 0 }, 0)]
    [TestCase("Ns.NonGenericOuter.Outer`1.Plain", "Ns.NonGenericOuter", new[] { "Outer", "Plain" }, new[] { 1, 0 }, 1)]
    [TestCase("Ns.Plain.Inner`1", "Ns.Plain", new[] { "Inner" }, new[] { 1 }, 1)]
    [TestCase("Ns.Outer`2.Plain.Inner`3", "Ns", new[] { "Outer", "Plain", "Inner" }, new[] { 2, 0, 3 }, 5)]
    public void TestTryParse(string declaringTypeSignature, string namespaceQualifiedName, string[] identifiers, int[] genericParameterCounts, int totalGenericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(declaringTypeSignature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(namespaceQualifiedName));
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSegments(identifiers, genericParameterCounts)));
        Assert.That(Parts.GenericParameterCount, Is.EqualTo(totalGenericParameterCount));
    }

    [TestCase("Int32")]
    [TestCase("List`1")]
    [TestCase("Outer`1.Inner`1")]
    [TestCase("System.")]
    [TestCase(".Int32")]
    [TestCase("System..Int32")]
    [TestCase("System.Int32`0")]
    [TestCase("System.List`01")]
    [TestCase("System.List`")]
    [TestCase("System.List`x")]
    [TestCase("System.List`-1")]
    [TestCase("System.List`+1")]
    [TestCase("System.List`2147483648")]
    [TestCase("System.List`1`1")]
    [TestCase("System.List``1")]
    [TestCase("System`1.List")]
    [TestCase("System .Int32")]
    [TestCase("System. Int32")]
    [TestCase("System.Int32 ")]
    [TestCase(" System.Int32")]
    [TestCase("System.1Int")]
    [TestCase("System.@class")]
    [TestCase("System.List{System.Int32}")]
    [TestCase("System.Parse(System.String)")]
    [TestCase("System.#ctor")]
    [TestCase("Ns.Outer`1.")]
    [TestCase("Ns.Outer`1..Inner")]
    [TestCase("Ns.Outer`1.Inner`0")]
    [TestCase("Ns.Outer`1.1Inner")]
    [TestCase("Ns.Outer`2147483647.Inner`1")]
    public void TestTryParseInvalid(string declaringTypeSignature)
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(declaringTypeSignature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(string.Empty, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [Test]
    public void TestTryParseNullDeclaringTypeSignature()
    {
        string NullDeclaringTypeSignature = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseDeclaringTypeSignature(NullDeclaringTypeSignature, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("declaringTypeSignature"));
    }

    [TestCase("System.Int32")]
    [TestCase("System.Text.StringBuilder")]
    [TestCase("System.Collections.Generic.List`1")]
    [TestCase("System.Collections.Generic.Dictionary`2")]
    [TestCase("Ns.Outer`1.Inner`1")]
    [TestCase("Ns.Outer`1.Inner`1.Deepest")]
    [TestCase("Ns.NonGenericOuter.Outer`1.Plain")]
    public void TestParseThenBuild(string declaringTypeSignature)
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(declaringTypeSignature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToDeclaringTypeSignature(Parts.NamespaceQualifiedName, Parts.Segments.AsSpan());

        Assert.That(Result, Is.EqualTo(declaringTypeSignature));
    }

    [TestCase("System", new[] { "Int32" }, new[] { 0 })]
    [TestCase("System.Collections.Generic", new[] { "List" }, new[] { 1 })]
    [TestCase("Ns", new[] { "Outer", "Inner" }, new[] { 1, 1 })]
    [TestCase("Ns.NonGenericOuter", new[] { "Nested" }, new[] { 0 })]
    public void TestBuildThenParse(string namespaceQualifiedName, string[] identifiers, int[] genericParameterCounts)
    {
        TypeSegment[] Segments = Sample.CreateSegments(identifiers, genericParameterCounts);
        string DeclaringTypeSignature = StringFormatHelper.ToDeclaringTypeSignature(namespaceQualifiedName, Segments);

        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(DeclaringTypeSignature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(namespaceQualifiedName));
        Assert.That(Parts.Segments, Is.EqualTo(Segments));
    }
}
