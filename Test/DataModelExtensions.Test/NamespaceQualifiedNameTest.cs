namespace CSharpV.Models.Test;

using System;
using System.Collections.Generic;
using NUnit.Framework;

[TestFixture]
internal class NamespaceQualifiedNameTest
{
    [Test]
    public void TestToSingleIdentifier()
    {
        const string Identifier = "System";

        string Result = StringFormatHelper.ToNamespaceQualifiedName([Identifier]);

        Assert.That(Result, Is.EqualTo(Identifier));
    }

    [Test]
    public void TestToSeveralIdentifiers()
    {
        string Result = StringFormatHelper.ToNamespaceQualifiedName(["System", "Collections", "Generic"]);

        Assert.That(Result, Is.EqualTo("System.Collections.Generic"));
    }

    [Test]
    public void TestToKeywords()
    {
        string Result = StringFormatHelper.ToNamespaceQualifiedName(["class", "event"]);

        Assert.That(Result, Is.EqualTo("class.event"));
    }

    [Test]
    public void TestToEmptyCollection()
        => Assert.That(() => StringFormatHelper.ToNamespaceQualifiedName([]),
                       Throws.ArgumentException.With.Message.EqualTo("A namespace qualified name contains at least one identifier. (Parameter 'parts')"));

    [Test]
    public void TestToNullCollection()
    {
        IEnumerable<string> NullCollection = Sample.CreateNull<IEnumerable<string>>();

        Assert.That(() => StringFormatHelper.ToNamespaceQualifiedName(NullCollection),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parts"));
    }

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a b")]
    [TestCase("@class")]
    [TestCase("List`1")]
    public void TestToInvalidIdentifier(string identifier)
        => Assert.That(() => StringFormatHelper.ToNamespaceQualifiedName(["System", identifier]), Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToEmptyIdentifier()
        => Assert.That(() => StringFormatHelper.ToNamespaceQualifiedName(["System", string.Empty]), Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.ToNamespaceQualifiedName(["System", NullIdentifier]),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'parts')"));
    }

    [Test]
    public void TestTryParseSingleIdentifier()
    {
        const string Identifier = "System";
        string[] Expected = [Identifier];

        bool IsValid = StringFormatHelper.TryParseNamespaceQualifiedName(Identifier, out IEnumerable<string> Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts, Is.EqualTo(Expected));
    }

    [Test]
    public void TestTryParseSeveralIdentifiers()
    {
        string[] Expected = ["System", "Collections", "Generic"];

        bool IsValid = StringFormatHelper.TryParseNamespaceQualifiedName("System.Collections.Generic", out IEnumerable<string> Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts, Is.EqualTo(Expected));
    }

    [TestCase(".")]
    [TestCase("System.")]
    [TestCase(".System")]
    [TestCase("System..Text")]
    [TestCase("System Text")]
    [TestCase(" System")]
    [TestCase("System ")]
    [TestCase("System. Text")]
    [TestCase("System.1Text")]
    [TestCase("global::System")]
    [TestCase("System.Text`1")]
    [TestCase("@System")]
    [TestCase("System.@class")]
    [TestCase("System.Parse(System.String)")]
    public void TestTryParseInvalid(string namespaceQualifiedName)
    {
        bool IsValid = StringFormatHelper.TryParseNamespaceQualifiedName(namespaceQualifiedName, out IEnumerable<string> Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts, Is.Empty);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseNamespaceQualifiedName(string.Empty, out IEnumerable<string> Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts, Is.Empty);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullNamespaceQualifiedName = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseNamespaceQualifiedName(NullNamespaceQualifiedName, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
    }

    [TestCase("System")]
    [TestCase("System.Collections.Generic")]
    [TestCase("class.event")]
    [TestCase("_a1._b2")]
    public void TestParseThenBuild(string namespaceQualifiedName)
    {
        bool IsValid = StringFormatHelper.TryParseNamespaceQualifiedName(namespaceQualifiedName, out IEnumerable<string> Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToNamespaceQualifiedName(Parts);

        Assert.That(Result, Is.EqualTo(namespaceQualifiedName));
    }

    [Test]
    public void TestBuildThenParse()
    {
        string[] Identifiers = ["System", "Collections", "Generic"];
        string NamespaceQualifiedName = StringFormatHelper.ToNamespaceQualifiedName(Identifiers);

        bool IsValid = StringFormatHelper.TryParseNamespaceQualifiedName(NamespaceQualifiedName, out IEnumerable<string> Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts, Is.EqualTo(Identifiers));
    }
}
