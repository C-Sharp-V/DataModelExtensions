namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using NUnit.Framework;

[TestFixture]
internal class PropertySignatureTest
{
    private const string StringType = "System.String";
    private const string IntType = "System.Int32";
    private const string DeclaringTypeParameter = "`0";
    private const string MethodTypeParameter = "``0";
    private const string StringArrayType = "System.String[]";
    private const string Indexer = "Item";

    [Test]
    public void TestToProperty()
    {
        const string Identifier = "Count";

        string Result = StringFormatHelper.ToPropertySignature(Identifier, [], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(Identifier));
    }

    [Test]
    public void TestToIndexer()
    {
        string Result = StringFormatHelper.ToPropertySignature(Indexer, [IntType], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("Item(System.Int32)"));
    }

    [Test]
    public void TestToIndexerSeveralParameters()
    {
        string Result = StringFormatHelper.ToPropertySignature(Indexer, [DeclaringTypeParameter, StringArrayType], declaringTypeGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo("Item(`0,System.String[])"));
    }

    [Test]
    public void TestToIndexerByReference()
    {
        string Result = StringFormatHelper.ToPropertySignature(Indexer, [$"{IntType}@"], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("Item(System.Int32@)"));
    }

    [TestCase("System#Collections#ICollection#Count", new string[] { }, ExpectedResult = "System#Collections#ICollection#Count")]
    [TestCase("System#Collections#IList#Item", new[] { IntType }, ExpectedResult = "System#Collections#IList#Item(System.Int32)")]
    [TestCase("op_Implicit", new string[] { }, ExpectedResult = "op_Implicit")]
    [TestCase("Chars", new[] { IntType }, ExpectedResult = "Chars(System.Int32)")]
    public string TestToOtherIdentifiers(string identifier, string[] parameters)
        => StringFormatHelper.ToPropertySignature(identifier, parameters, declaringTypeGenericParameterCount: 0);

    [Test]
    public void TestToFromTuple()
    {
        string Result = StringFormatHelper.ToPropertySignature((Indexer, [IntType, StringType]), declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("Item(System.Int32,System.String)"));
    }

    [Test]
    public void TestToFromTupleDefaultParameters()
    {
        const string Identifier = "Count";

        string Result = StringFormatHelper.ToPropertySignature((Identifier, default), declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(Identifier));
    }

    [TestCase("1x")]
    [TestCase("not valid")]
    [TestCase("#ctor")]
    [TestCase("#cctor")]
    [TestCase("Count``1")]
    [TestCase("Count~System.Int32")]
    [TestCase("Item(System.Int32)")]
    [TestCase("IList#Item")]
    [TestCase("")]
    public void TestToInvalidIdentifier(string identifier)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToPropertySignature(identifier, [], declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'identifier')"));
        Assert.That(StringFormatHelper.IsValidPropertySignature(identifier, [], declaringTypeGenericParameterCount: 0), Is.False);
    }

    [TestCase(DeclaringTypeParameter, 0)]
    [TestCase(MethodTypeParameter, 1)]
    [TestCase("not valid", 1)]
    [TestCase("System.String[33]", 0)]
    [TestCase("", 0)]
    public void TestToInvalidParameter(string parameter, int declaringTypeGenericParameterCount)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToPropertySignature(Indexer, [StringType, parameter], declaringTypeGenericParameterCount),
                    Throws.ArgumentException.With.Message.EqualTo($"'System.String,{parameter}' contains an invalid parameter. (Parameter 'parameters')"));
        Assert.That(StringFormatHelper.IsValidPropertySignature(Indexer, [StringType, parameter], declaringTypeGenericParameterCount), Is.False);
    }

    [Test]
    public void TestToNullParameter()
    {
        string NullString = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToPropertySignature(Indexer, [StringType, NullString], declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'parameters')"));
        Assert.That(StringFormatHelper.IsValidPropertySignature(Indexer, [StringType, NullString], declaringTypeGenericParameterCount: 0), Is.False);
    }

    [Test]
    public void TestToNullIdentifier()
    {
        string NullString = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToPropertySignature(NullString, [], declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToPropertySignature((NullString, []), declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.IsValidPropertySignature(NullString, [], declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToPropertySignature(NullString, [], Sample.NegativeCount),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.IsValidPropertySignature(NullString, [], Sample.NegativeCount),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [Test]
    public void TestToNegativeDeclaringTypeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToPropertySignature(Indexer, [IntType], Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
        Assert.That(() => StringFormatHelper.IsValidPropertySignature(Indexer, [IntType], Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
        Assert.That(() => StringFormatHelper.TryParsePropertySignature(Indexer, Sample.NegativeCount, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
    }

    // Without parameters, or with an invalid identifier, nothing else reads the count: only the argument check can throw.
    [TestCase("Count")]
    [TestCase("not valid")]
    public void TestNegativeDeclaringTypeCountNotReadElsewhere(string identifier)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToPropertySignature(identifier, [], Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
        Assert.That(() => StringFormatHelper.IsValidPropertySignature(identifier, [], Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
        Assert.That(() => StringFormatHelper.TryParsePropertySignature(identifier, Sample.NegativeCount, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
    }

    [Test]
    public void TestIsValidPropertySignature()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidPropertySignature("Count", [], declaringTypeGenericParameterCount: 0), Is.True);
        Assert.That(StringFormatHelper.IsValidPropertySignature(Indexer, [DeclaringTypeParameter], declaringTypeGenericParameterCount: 1), Is.True);
        Assert.That(StringFormatHelper.IsValidPropertySignature("Count", default, declaringTypeGenericParameterCount: 0), Is.True);
        Assert.That(StringFormatHelper.IsValidPropertySignature("Count", default(ImmutableArray<string>).AsSpan(), declaringTypeGenericParameterCount: 0), Is.True);
    }

    [Test]
    public void TestIsValidNonNullPropertySignature()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidNonNullPropertySignature("Count", [], declaringTypeGenericParameterCount: 0), Is.True);
        Assert.That(StringFormatHelper.IsValidNonNullPropertySignature(Indexer, [DeclaringTypeParameter], declaringTypeGenericParameterCount: 1), Is.True);
        Assert.That(StringFormatHelper.IsValidNonNullPropertySignature("not valid", [], declaringTypeGenericParameterCount: 0), Is.False);
        Assert.That(StringFormatHelper.IsValidNonNullPropertySignature(Indexer, [DeclaringTypeParameter], declaringTypeGenericParameterCount: 0), Is.False);
    }

    [Test]
    public void TestIsValidNonNullPropertySignatureNullIdentifier()
    {
        string NullString = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidNonNullPropertySignature(NullString, [], declaringTypeGenericParameterCount: 0), Is.False);
        Assert.That(StringFormatHelper.IsValidNonNullPropertySignature(NullString, [], Sample.NegativeCount), Is.False);
    }

    // With a valid identifier and no parameters, only the check of the count makes the result false.
    [Test]
    public void TestIsValidNonNullPropertySignatureNegativeDeclaringTypeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidNonNullPropertySignature("Count", [], Sample.NegativeCount), Is.False);
        Assert.That(StringFormatHelper.IsValidNonNullPropertySignature(Indexer, [IntType], Sample.NegativeCount), Is.False);
    }

    [TestCase("Count", 0, "Count", new string[] { })]
    [TestCase("Item(System.Int32)", 0, "Item", new[] { IntType })]
    [TestCase("Item(`0,System.String[])", 1, "Item", new[] { DeclaringTypeParameter, StringArrayType })]
    [TestCase("Item(System.Collections.Generic.Dictionary{System.Int32,`0},System.Int32[0:,0:])", 1, "Item", new[] { "System.Collections.Generic.Dictionary{System.Int32,`0}", "System.Int32[0:,0:]" })]
    [TestCase("Item(System.Int32@)", 0, "Item", new[] { "System.Int32@" })]
    [TestCase("Chars(System.Int32)", 0, "Chars", new[] { IntType })]
    [TestCase("op_Implicit", 0, "op_Implicit", new string[] { })]
    [TestCase("System#Collections#ICollection#Count", 0, "System#Collections#ICollection#Count", new string[] { })]
    [TestCase("System#Collections#IList#Item(System.Int32)", 0, "System#Collections#IList#Item", new[] { IntType })]
    [TestCase("System#Collections#Generic#IDictionary{System#Int32,T}#Item(System.Int32)", 0, "System#Collections#Generic#IDictionary{System#Int32,T}#Item", new[] { IntType })]
    public void TestTryParse(string propertySignature, int declaringTypeGenericParameterCount, string identifier, string[] parameters)
    {
        bool IsValid = StringFormatHelper.TryParsePropertySignature(propertySignature, declaringTypeGenericParameterCount, out (string Identifier, ImmutableArray<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
        Assert.That(Parts.Parameters, Is.EqualTo(parameters));
    }

    [TestCase("Item(`0)", 1, ExpectedResult = true)]
    [TestCase("Item(`0)", 0, ExpectedResult = false)]
    [TestCase("Item(`1)", 1, ExpectedResult = false)]
    [TestCase("Item(`1)", 2, ExpectedResult = true)]
    [TestCase("Item(``0)", 1, ExpectedResult = false)]
    [TestCase("Item(System.Collections.Generic.List{``0})", 1, ExpectedResult = false)]
    [TestCase("Count", 0, ExpectedResult = true)]
    public bool TestTryParseTypeParameters(string propertySignature, int declaringTypeGenericParameterCount)
        => StringFormatHelper.TryParsePropertySignature(propertySignature, declaringTypeGenericParameterCount, out _);

    [TestCase("Item()")]
    [TestCase("Item(")]
    [TestCase("Item(System.Int32")]
    [TestCase("Item(System.Int32)x")]
    [TestCase("Item(System.Int32,)")]
    [TestCase("Item(String)")]
    [TestCase("(System.Int32)")]
    [TestCase("Count``1")]
    [TestCase("Item``1(``0)")]
    [TestCase("Count~System.Int32")]
    [TestCase("op_Implicit(Ns.Money)~System.Decimal")]
    [TestCase("#ctor")]
    [TestCase("#ctor(System.Int32)")]
    [TestCase("#cctor")]
    [TestCase("IList#Item(System.Int32)")]
    [TestCase("System#Collections#IList#")]
    [TestCase("1x")]
    [TestCase("not valid")]
    [TestCase(" Count")]
    [TestCase("Count ")]
    [TestCase("Ns.Type.Count")]
    public void TestTryParseInvalid(string propertySignature)
    {
        bool IsValid = StringFormatHelper.TryParsePropertySignature(propertySignature, declaringTypeGenericParameterCount: 0, out (string Identifier, ImmutableArray<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.Parameters, Is.Empty);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParsePropertySignature(string.Empty, declaringTypeGenericParameterCount: 0, out (string Identifier, ImmutableArray<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.Parameters, Is.Empty);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullPropertySignature = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParsePropertySignature(NullPropertySignature, declaringTypeGenericParameterCount: 0, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("propertySignature"));
    }

    [TestCase("Count", 0)]
    [TestCase("Item(System.Int32)", 0)]
    [TestCase("Item(`0,System.String[])", 1)]
    [TestCase("op_Implicit", 0)]
    [TestCase("System#Collections#IList#Item(System.Int32)", 0)]
    public void TestParseThenBuild(string propertySignature, int declaringTypeGenericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParsePropertySignature(propertySignature, declaringTypeGenericParameterCount, out (string Identifier, ImmutableArray<string> Parameters) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToPropertySignature(Parts, declaringTypeGenericParameterCount);

        Assert.That(Result, Is.EqualTo(propertySignature));
    }

    [Test]
    public void TestBuildThenParse()
    {
        string[] Parameters = [DeclaringTypeParameter, StringArrayType];

        string PropertySignature = StringFormatHelper.ToPropertySignature(Indexer, Parameters, declaringTypeGenericParameterCount: 1);
        bool IsValid = StringFormatHelper.TryParsePropertySignature(PropertySignature, declaringTypeGenericParameterCount: 1, out (string Identifier, ImmutableArray<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(Indexer));
        Assert.That(Parts.Parameters, Is.EqualTo(Parameters));
    }

    [TestCase("Count", 0, ExpectedResult = true)]
    [TestCase("Item(System.Int32)", 0, ExpectedResult = true)]
    [TestCase("Item(`0)", 1, ExpectedResult = true)]
    [TestCase("System#Collections#IList#Item(System.Int32)", 0, ExpectedResult = true)]
    [TestCase("op_Implicit", 0, ExpectedResult = false)]
    public bool TestPropertySignatureIsMethodSignature(string propertySignature, int declaringTypeGenericParameterCount)
    {
        Assert.That(StringFormatHelper.TryParsePropertySignature(propertySignature, declaringTypeGenericParameterCount, out _), Is.True);

        return StringFormatHelper.TryParseMethodSignature(propertySignature, declaringTypeGenericParameterCount, out _);
    }
}
