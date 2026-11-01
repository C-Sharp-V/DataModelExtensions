namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class FullTypeNameTest
{
    [TestCase("System", "Int32", ExpectedResult = "System.Int32")]
    [TestCase("System.Text", "StringBuilder", ExpectedResult = "System.Text.StringBuilder")]
    [TestCase("System.Collections.Generic", "List`1", ExpectedResult = "System.Collections.Generic.List`1")]
    [TestCase("System.Collections.Generic", "Dictionary`2", ExpectedResult = "System.Collections.Generic.Dictionary`2")]
    [TestCase("class", "event", ExpectedResult = "class.event")]
    [TestCase("A", "B", ExpectedResult = "A.B")]
    [TestCase("Ns", "Outer`1.Inner`1", ExpectedResult = "Ns.Outer`1.Inner`1")]
    [TestCase("Ns.NonGenericOuter", "Outer`1.Plain", ExpectedResult = "Ns.NonGenericOuter.Outer`1.Plain")]
    public string TestTo(string @namespace, string typeName)
        => StringFormatHelper.ToFullTypeName(new FullTypeName(@namespace, typeName));

    [TestCase("not valid", "Int32")]
    [TestCase("System.", "Int32")]
    [TestCase(".System", "Int32")]
    [TestCase("System.List`1", "Int32")]
    [TestCase("System", "not valid")]
    [TestCase("System", "System.Int32")]
    [TestCase("System", "List`0")]
    [TestCase("System", "List`01")]
    [TestCase("System", "List`")]
    [TestCase("not valid", "not valid")]
    [TestCase("Ns", "Outer.Inner`1")]
    [TestCase("Ns", "Outer`1.Inner`0")]
    public void TestToInvalid(string @namespace, string typeName)
    {
        FullTypeName Instance = new(@namespace, typeName);

        Assert.That(() => StringFormatHelper.ToFullTypeName(Instance),
                    Throws.ArgumentException.With.Message.EqualTo("The full type name is not valid. (Parameter 'fullTypeName')"));
    }

    [Test]
    public void TestToEmptyMembers()
    {
        FullTypeName EmptyNamespace = new(string.Empty, Sample.TypeName);
        FullTypeName EmptyTypeName = new(Sample.Namespace, string.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToFullTypeName(EmptyNamespace), Throws.ArgumentException.With.Message.EqualTo("The full type name is not valid. (Parameter 'fullTypeName')"));
        Assert.That(() => StringFormatHelper.ToFullTypeName(EmptyTypeName), Throws.ArgumentException.With.Message.EqualTo("The full type name is not valid. (Parameter 'fullTypeName')"));
    }

    [Test]
    public void TestToNull()
    {
        FullTypeName NullFullTypeName = Sample.CreateNull<FullTypeName>();

        Assert.That(() => StringFormatHelper.ToFullTypeName(NullFullTypeName),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("fullTypeName"));
    }

    [TestCase("System.Int32", "System", "Int32")]
    [TestCase("System.Text.StringBuilder", "System.Text", "StringBuilder")]
    [TestCase("System.Collections.Generic.List`1", "System.Collections.Generic", "List`1")]
    [TestCase("System.Collections.Generic.Dictionary`2", "System.Collections.Generic", "Dictionary`2")]
    [TestCase("class.event", "class", "event")]
    [TestCase("A.B", "A", "B")]
    [TestCase("A.B.C", "A.B", "C")]
    [TestCase("System.List`1.Int32", "System", "List`1.Int32")]
    [TestCase("Ns.Outer`1.Inner`1", "Ns", "Outer`1.Inner`1")]
    [TestCase("Ns.Outer`1.Inner`1.Deepest", "Ns", "Outer`1.Inner`1.Deepest")]
    [TestCase("Ns.NonGenericOuter.Nested", "Ns.NonGenericOuter", "Nested")]
    [TestCase("Ns.NonGenericOuter.Outer`1.Plain", "Ns.NonGenericOuter", "Outer`1.Plain")]
    [TestCase("Ns.Plain.Inner`1", "Ns.Plain", "Inner`1")]
    public void TestTryParse(string fullTypeNameText, string @namespace, string typeName)
    {
        bool IsValid = StringFormatHelper.TryParseFullTypeName(fullTypeNameText, out FullTypeName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Result.Namespace, Is.EqualTo(@namespace));
        Assert.That(Result.TypeName, Is.EqualTo(typeName));
    }

    [Test]
    public void TestTryParseSpecificationExample()
    {
        const string Namespace = "System.Collections.Generic";
        const string TypeName = "List`1";
        const string FullTypeNameText = $"{Namespace}.{TypeName}";

        bool IsValid = StringFormatHelper.TryParseFullTypeName(FullTypeNameText, out FullTypeName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Result.Namespace, Is.EqualTo(Namespace));
        Assert.That(Result.TypeName, Is.EqualTo(TypeName));
    }

    [TestCase("Int32")]
    [TestCase("List`1")]
    [TestCase(".")]
    [TestCase(".Int32")]
    [TestCase("System.")]
    [TestCase("System..Int32")]
    [TestCase("not valid.Int32")]
    [TestCase("System.not valid")]
    [TestCase(" System.Int32")]
    [TestCase("System.Int32 ")]
    [TestCase("System.Int32`0")]
    [TestCase("System.List`01")]
    [TestCase("System.List`")]
    [TestCase("System.List`1`1")]
    [TestCase("System.List{System.Int32}")]
    [TestCase("Outer`1.Inner")]
    [TestCase("Ns.Outer`1.")]
    [TestCase("Ns.Outer`1..Inner")]
    [TestCase("Ns.Outer`1.Inner`0")]
    [TestCase("Ns.Outer`2147483647.Inner`1")]
    [TestCase("System.Object.#ctor")]
    [TestCase("System.Int32.Parse(System.String)")]
    public void TestTryParseInvalid(string fullTypeNameText)
    {
        bool IsValid = StringFormatHelper.TryParseFullTypeName(fullTypeNameText, out FullTypeName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Result.Namespace, Is.Empty);
        Assert.That(Result.TypeName, Is.Empty);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseFullTypeName(string.Empty, out FullTypeName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Result.Namespace, Is.Empty);
        Assert.That(Result.TypeName, Is.Empty);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullFullTypeNameText = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseFullTypeName(NullFullTypeNameText, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("fullTypeNameText"));
    }

    [TestCase("System.Int32")]
    [TestCase("System.Collections.Generic.List`1")]
    [TestCase("class.event")]
    [TestCase("Int32")]
    [TestCase("System.")]
    [TestCase("System.Int32`0")]
    [TestCase("System.List`1.Int32")]
    [TestCase("not valid.Int32")]
    [TestCase("Ns.Outer`1.Inner`1")]
    [TestCase("Outer`1.Inner")]
    public void TestTryParseMatchesDeclaringTypeSignature(string fullTypeNameText)
    {
        bool IsValid = StringFormatHelper.TryParseFullTypeName(fullTypeNameText, out _);
        bool IsValidSignature = StringFormatHelper.TryParseDeclaringTypeSignature(fullTypeNameText, out _);

        Assert.That(IsValid, Is.EqualTo(IsValidSignature));
    }

    [TestCase("System.Int32")]
    [TestCase("System.Text.StringBuilder")]
    [TestCase("System.Collections.Generic.List`1")]
    [TestCase("System.Collections.Generic.Dictionary`2")]
    [TestCase("Ns.Outer`1.Inner`1.Deepest")]
    [TestCase("Ns.NonGenericOuter.Outer`1.Plain")]
    public void TestParseThenBuild(string fullTypeNameText)
    {
        bool IsValid = StringFormatHelper.TryParseFullTypeName(fullTypeNameText, out FullTypeName Parsed);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToFullTypeName(Parsed);

        Assert.That(Result, Is.EqualTo(fullTypeNameText));
    }

    [TestCase("System", "Int32")]
    [TestCase("System.Text", "StringBuilder")]
    [TestCase("System.Collections.Generic", "List`1")]
    [TestCase("System.Collections.Generic", "Dictionary`2")]
    [TestCase("Ns", "Outer`1.Inner`1")]
    [TestCase("Ns.NonGenericOuter", "Outer`1.Plain")]
    public void TestBuildThenParse(string @namespace, string typeName)
    {
        FullTypeName Instance = new(@namespace, typeName);
        string FullTypeNameText = StringFormatHelper.ToFullTypeName(Instance);

        bool IsValid = StringFormatHelper.TryParseFullTypeName(FullTypeNameText, out FullTypeName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Result.Namespace, Is.EqualTo(@namespace));
        Assert.That(Result.TypeName, Is.EqualTo(typeName));
    }
}
