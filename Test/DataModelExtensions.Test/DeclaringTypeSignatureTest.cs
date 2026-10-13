namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class DeclaringTypeSignatureTest
{
    [TestCase("System", "Int32", 0, ExpectedResult = "System.Int32")]
    [TestCase("System.Text", "StringBuilder", 0, ExpectedResult = "System.Text.StringBuilder")]
    [TestCase("System.Collections.Generic", "List", 1, ExpectedResult = "System.Collections.Generic.List`1")]
    [TestCase("System.Collections.Generic", "Dictionary", 2, ExpectedResult = "System.Collections.Generic.Dictionary`2")]
    public string TestTo(string namespaceQualifiedName, string identifier, int genericParameterCount)
        => StringFormatHelper.ToDeclaringTypeSignature(namespaceQualifiedName, identifier, genericParameterCount);

    [TestCase("System", "Int32", 0, ExpectedResult = "System.Int32")]
    [TestCase("System.Collections.Generic", "List", 1, ExpectedResult = "System.Collections.Generic.List`1")]
    public string TestToFromTuple(string namespaceQualifiedName, string identifier, int genericParameterCount)
        => StringFormatHelper.ToDeclaringTypeSignature((namespaceQualifiedName, identifier, genericParameterCount));

    [TestCase("not valid")]
    [TestCase("System.")]
    [TestCase(".System")]
    [TestCase("System.List`1")]
    public void TestToInvalidNamespace(string namespaceQualifiedName)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(namespaceQualifiedName, "Int32", genericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{namespaceQualifiedName}' is not a valid namespace qualified name. (Parameter 'namespaceQualifiedName')"));
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature((namespaceQualifiedName, "Int32", 0)),
                    Throws.ArgumentException.With.Message.EqualTo($"'{namespaceQualifiedName}' is not a valid namespace qualified name. (Parameter 'namespaceQualifiedName')"));
    }

    [Test]
    public void TestToEmptyNamespace()
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(string.Empty, "Int32", genericParameterCount: 0), Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToNullNamespace()
    {
        string NullNamespace = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(NullNamespace, "Int32", genericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature((NullNamespace, "Int32", 0)),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
    }

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a b")]
    [TestCase("@class")]
    [TestCase("List`1")]
    [TestCase("#ctor")]
    public void TestToInvalidIdentifier(string identifier)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, identifier, genericParameterCount: 0), Throws.TypeOf<ArgumentException>());
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature((Sample.Namespace, identifier, 0)), Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void TestToEmptyIdentifier()
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, string.Empty, genericParameterCount: 0), Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, NullIdentifier, genericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature((Sample.Namespace, NullIdentifier, 0)),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [Test]
    public void TestToNegativeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature(Sample.Namespace, "Int32", Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.ToDeclaringTypeSignature((Sample.Namespace, "Int32", Sample.NegativeCount)), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("System.Int32", "System", "Int32", 0)]
    [TestCase("System.Text.StringBuilder", "System.Text", "StringBuilder", 0)]
    [TestCase("System.Collections.Generic.List`1", "System.Collections.Generic", "List", 1)]
    [TestCase("System.Collections.Generic.Dictionary`2", "System.Collections.Generic", "Dictionary", 2)]
    [TestCase("System.Tuple`2147483647", "System", "Tuple", int.MaxValue)]
    public void TestTryParse(string declaringTypeSignature, string namespaceQualifiedName, string identifier, int genericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(declaringTypeSignature, out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(namespaceQualifiedName));
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
        Assert.That(Parts.GenericParameterCount, Is.EqualTo(genericParameterCount));
    }

    [TestCase("Int32")]
    [TestCase("List`1")]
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
    public void TestTryParseInvalid(string declaringTypeSignature)
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(declaringTypeSignature, out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [TestCase("Int32")]
    public void TestTryParseInvalid2(string declaringTypeSignature)
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(declaringTypeSignature, out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.GenericParameterCount, Is.Zero);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(string.Empty, out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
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
    public void TestParseThenBuild(string declaringTypeSignature)
    {
        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(declaringTypeSignature, out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToDeclaringTypeSignature(Parts);

        Assert.That(Result, Is.EqualTo(declaringTypeSignature));
    }

    [TestCase("System", "Int32", 0)]
    [TestCase("System.Collections.Generic", "List", 1)]
    public void TestBuildThenParse(string namespaceQualifiedName, string identifier, int genericParameterCount)
    {
        string DeclaringTypeSignature = StringFormatHelper.ToDeclaringTypeSignature(namespaceQualifiedName, identifier, genericParameterCount);

        bool IsValid = StringFormatHelper.TryParseDeclaringTypeSignature(DeclaringTypeSignature, out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(namespaceQualifiedName));
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
        Assert.That(Parts.GenericParameterCount, Is.EqualTo(genericParameterCount));
    }
}
