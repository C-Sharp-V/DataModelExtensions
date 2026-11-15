namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using NUnit.Framework;

[TestFixture]
internal class ParameterTypeTest
{
    private const string GenericNamespace = "System.Collections.Generic";
    private const string DeclaringTypeParameter = "`0";
    private const string MethodTypeParameter = "``0";
    private const string GenericType = "System.Collections.Generic.Dictionary{`0,``0}";
    private const string NestedGenericType = "System.Collections.Generic.List{`0}";
    private const string KeyCollectionType = "System.Collections.Generic.Dictionary{`0,System.String}.KeyCollection";

    [Test]
    public void TestMaxNestingDepthDefault()
        => Assert.That(StringFormatHelper.MaxNestingDepth, Is.EqualTo(64));

    [TestCase(0, 1, ExpectedResult = "`0")]
    [TestCase(1, 2, ExpectedResult = "`1")]
    [TestCase(9, 10, ExpectedResult = "`9")]
    [TestCase(10, 11, ExpectedResult = "`10")]
    [TestCase(0, int.MaxValue, ExpectedResult = "`0")]
    public string TestToDeclaringTypeParameterType(int typeParameterIndex, int declaringTypeGenericParameterCount)
        => StringFormatHelper.ToDeclaringTypeParameterType(typeParameterIndex, declaringTypeGenericParameterCount);

    [TestCase(-1, 1)]
    [TestCase(1, 1)]
    [TestCase(2, 1)]
    [TestCase(0, 0)]
    [TestCase(0, -1)]
    public void TestToDeclaringTypeParameterTypeOutOfRange(int typeParameterIndex, int declaringTypeGenericParameterCount)
        => Assert.That(() => StringFormatHelper.ToDeclaringTypeParameterType(typeParameterIndex, declaringTypeGenericParameterCount),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [TestCase(0, 1, ExpectedResult = "``0")]
    [TestCase(1, 2, ExpectedResult = "``1")]
    [TestCase(9, 10, ExpectedResult = "``9")]
    [TestCase(10, 11, ExpectedResult = "``10")]
    [TestCase(0, int.MaxValue, ExpectedResult = "``0")]
    public string TestToMethodParameterType(int typeParameterIndex, int methodGenericParameterCount)
        => StringFormatHelper.ToMethodParameterType(typeParameterIndex, methodGenericParameterCount);

    [TestCase(-1, 1)]
    [TestCase(1, 1)]
    [TestCase(2, 1)]
    [TestCase(0, 0)]
    [TestCase(0, -1)]
    public void TestToMethodParameterTypeOutOfRange(int typeParameterIndex, int methodGenericParameterCount)
        => Assert.That(() => StringFormatHelper.ToMethodParameterType(typeParameterIndex, methodGenericParameterCount),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [Test]
    public void TestToNamedType()
    {
        string Result = StringFormatHelper.ToParameterType("System", [new ParameterTypeSegment("String", [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.String"));
    }

    [Test]
    public void TestToGenericType()
    {
        string Result = StringFormatHelper.ToParameterType(GenericNamespace,
                                                           [new ParameterTypeSegment("Dictionary", ["System.String", "System.Int32"])],
                                                           declaringTypeGenericParameterCount: 0,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.Collections.Generic.Dictionary{System.String,System.Int32}"));
    }

    [Test]
    public void TestToGenericTypeWithTypeParameters()
    {
        string Result = StringFormatHelper.ToParameterType(GenericNamespace,
                                                           [new ParameterTypeSegment("Dictionary", [DeclaringTypeParameter, MethodTypeParameter])],
                                                           declaringTypeGenericParameterCount: 1,
                                                           methodGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo(GenericType));
    }

    [Test]
    public void TestToNestedGenericType()
    {
        string Result = StringFormatHelper.ToParameterType(GenericNamespace,
                                                           [new ParameterTypeSegment("List", [NestedGenericType])],
                                                           declaringTypeGenericParameterCount: 1,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.Collections.Generic.List{System.Collections.Generic.List{`0}}"));
    }

    [TestCase("not valid")]
    [TestCase("System.")]
    [TestCase(".System")]
    [TestCase("System.List`1")]
    public void TestToInvalidNamespace(string namespaceQualifiedName)
        => Assert.That(() => StringFormatHelper.ToParameterType(namespaceQualifiedName, [new ParameterTypeSegment("String", [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{namespaceQualifiedName}' is not a valid namespace qualified name. (Parameter 'namespaceQualifiedName')"));

    [Test]
    public void TestToEmptyNamespace()
        => Assert.That(() => StringFormatHelper.ToParameterType(string.Empty, [new ParameterTypeSegment("String", [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("'' is not a valid namespace qualified name. (Parameter 'namespaceQualifiedName')"));

    [Test]
    public void TestToNullNamespace()
    {
        string NullNamespace = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameterType(NullNamespace, [new ParameterTypeSegment("String", [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
        Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 0, NullNamespace, [new ParameterTypeSegment("String", [])])),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
    }

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a b")]
    [TestCase("@class")]
    [TestCase("List`1")]
    [TestCase("List{System.Int32}")]
    [TestCase("#ctor")]
    public void TestToInvalidIdentifier(string identifier)
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, [new ParameterTypeSegment(identifier, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'segments')"));

    [Test]
    public void TestToEmptyIdentifier()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, [new ParameterTypeSegment(string.Empty, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("'' is not a valid identifier. (Parameter 'segments')"));

    [Test]
    public void TestToNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, [new ParameterTypeSegment(NullIdentifier, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("The identifier of a type segment is null. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 0, Sample.Namespace, [new ParameterTypeSegment(NullIdentifier, [])])),
                    Throws.ArgumentException.With.Message.EqualTo("The identifier of a type segment is null. (Parameter 'segments')"));
    }

    [Test]
    public void TestToDefaultSegments()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, default, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("A parameter type contains at least one type segment. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 0, Sample.Namespace, default(ImmutableArray<ParameterTypeSegment>))),
                    Throws.ArgumentException.With.Message.EqualTo("A parameter type contains at least one type segment. (Parameter 'segments')"));
    }

    [Test]
    public void TestToEmptySegments()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, [], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("A parameter type contains at least one type segment. (Parameter 'segments')"));

    [Test]
    public void TestToNullSegment()
    {
        ParameterTypeSegment NullSegment = Sample.CreateNull<ParameterTypeSegment>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, [NullSegment], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToParameterType(GenericNamespace, [new ParameterTypeSegment("Dictionary", ["System.Int32", "System.String"]), NullSegment], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'segments')"));
    }

    [Test]
    public void TestToNegativeDeclaringTypeCount()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, [new ParameterTypeSegment("String", [])], Sample.NegativeCount, methodGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [Test]
    public void TestToNegativeMethodCount()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, [new ParameterTypeSegment("String", [])], declaringTypeGenericParameterCount: 0, Sample.NegativeCount),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [Test]
    public void TestToDefaultTypeArguments()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.ToParameterType(Sample.Namespace, [new ParameterTypeSegment("String", default)], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Is.EqualTo("System.String"));
        Assert.That(StringFormatHelper.ToParameterType((-1, 0, 0, Sample.Namespace, [new ParameterTypeSegment("String", default)])),
                    Is.EqualTo("System.String"));
    }

    [Test]
    public void TestToNullTypeArgument()
    {
        string NullString = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.ToParameterType(GenericNamespace,
                                                             [new ParameterTypeSegment("Dictionary", ["System.String", NullString])],
                                                             declaringTypeGenericParameterCount: 0,
                                                             methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'segments')"));
    }

    [TestCase("not valid", 1, 1)]
    [TestCase("String", 1, 1)]
    [TestCase("System.String{}", 1, 1)]
    [TestCase("`0", 0, 1)]
    [TestCase("`1", 1, 1)]
    [TestCase("``0", 1, 0)]
    [TestCase("``1", 1, 1)]
    [TestCase("System.Collections.Generic.List{`0}", 0, 1)]
    [TestCase("System.Collections.Generic.List{``0}", 1, 0)]
    public void TestToInvalidTypeArgument(string typeArgument, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => Assert.That(() => StringFormatHelper.ToParameterType(GenericNamespace,
                                                                [new ParameterTypeSegment("Dictionary", ["System.String", typeArgument])],
                                                                declaringTypeGenericParameterCount,
                                                                methodGenericParameterCount),
                       Throws.ArgumentException.With.Message.EqualTo($"'System.String,{typeArgument}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [TestCase(0, 1, ExpectedResult = "`0")]
    [TestCase(2, 3, ExpectedResult = "`2")]
    public string TestToFromTupleDeclaringTypeParameter(int typeParameterIndex, int declaringTypeGenericParameterCount)
        => StringFormatHelper.ToParameterType((typeParameterIndex, declaringTypeGenericParameterCount, 0, string.Empty, []));

    [TestCase(0, 1, ExpectedResult = "``0")]
    [TestCase(2, 3, ExpectedResult = "``2")]
    public string TestToFromTupleMethodTypeParameter(int typeParameterIndex, int methodGenericParameterCount)
        => StringFormatHelper.ToParameterType((typeParameterIndex, 0, methodGenericParameterCount, string.Empty, []));

    [Test]
    public void TestToFromTupleTypeParameterIgnoresNamedTypeParts()
    {
        string Result = StringFormatHelper.ToParameterType((0, 1, 0, Sample.Invalid, [new ParameterTypeSegment(Sample.Invalid, [Sample.Invalid])]));

        Assert.That(Result, Is.EqualTo(DeclaringTypeParameter));
    }

    [Test]
    public void TestToFromTupleNoCount()
        => Assert.That(() => StringFormatHelper.ToParameterType((0, 0, 0, string.Empty, [])),
                       Throws.ArgumentException.With.Message.EqualTo("A type parameter index requires exactly one of the two numbers of type parameters to be greater than zero. (Parameter 'parts')"));

    [Test]
    public void TestToFromTupleBothCounts()
        => Assert.That(() => StringFormatHelper.ToParameterType((0, 1, 1, string.Empty, [])),
                       Throws.ArgumentException.With.Message.EqualTo("A type parameter index requires exactly one of the two numbers of type parameters to be greater than zero. (Parameter 'parts')"));

    [TestCase(1, 1, 0)]
    [TestCase(1, 0, 1)]
    public void TestToFromTupleIndexOutOfRange(int typeParameterIndex, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => Assert.That(() => StringFormatHelper.ToParameterType((typeParameterIndex,
                                                                 declaringTypeGenericParameterCount,
                                                                 methodGenericParameterCount, string.Empty, [])),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [TestCase(-1)]
    [TestCase(-2)]
    [TestCase(int.MinValue)]
    public void TestToFromTupleNamedType(int typeParameterIndex)
    {
        string Result = StringFormatHelper.ToParameterType((typeParameterIndex, 0, 0, "System", [new ParameterTypeSegment("String", [])]));

        Assert.That(Result, Is.EqualTo("System.String"));
    }

    [Test]
    public void TestToFromTupleGenericType()
    {
        string Result = StringFormatHelper.ToParameterType((-1, 1, 1, GenericNamespace, [new ParameterTypeSegment("Dictionary", [DeclaringTypeParameter, MethodTypeParameter])]));

        Assert.That(Result, Is.EqualTo(GenericType));
    }

    [Test]
    public void TestToFromTupleInvalidTypeArgument()
        => Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 1, GenericNamespace, [new ParameterTypeSegment("Dictionary", [DeclaringTypeParameter, MethodTypeParameter])])),
                       Throws.ArgumentException.With.Message.EqualTo("'`0,``0' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [Test]
    public void TestTryParseNull()
    {
        string NullParameterType = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseParameterType(NullParameterType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
    }

    [Test]
    public void TestTryParseNullCheckedFirst()
    {
        string NullParameterType = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.TryParseParameterType(NullParameterType, Sample.NegativeCount, methodGenericParameterCount: 0, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
        Assert.That(() => StringFormatHelper.TryParseParameterType(NullParameterType, declaringTypeGenericParameterCount: 0, Sample.NegativeCount, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
    }

    [TestCase("System.String", "System", "String")]
    [TestCase("System.Text.StringBuilder", "System.Text", "StringBuilder")]
    [TestCase("class.event", "class", "event")]
    public void TestTryParseNamedType(string parameterType, string namespaceQualifiedName, string identifier)
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(namespaceQualifiedName));
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSingleSegment(identifier, [])));
    }

    [Test]
    public void TestTryParseGenericType()
    {
        string[] Expected = [DeclaringTypeParameter, MethodTypeParameter];

        bool IsValid = StringFormatHelper.TryParseParameterType(GenericType,
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 1,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(GenericNamespace));
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSingleSegment("Dictionary", Expected)));
    }

    [Test]
    public void TestTryParseNestedGenericType()
    {
        const string First = "System.Collections.Generic.Dictionary{System.String,`0}";
        const string Second = "System.Collections.Generic.List{System.Collections.Generic.List{``1}}";
        const string ParameterType = $"System.Tuple{{{First},{Second}}}";
        string[] Expected = [First, Second];

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 2,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo("System"));
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSingleSegment("Tuple", Expected)));
    }

    [TestCase("`0", 1, 0)]
    [TestCase("`1", 2, 1)]
    [TestCase("`10", 11, 10)]
    [TestCase("`2147483646", int.MaxValue, 2147483646)]
    public void TestTryParseDeclaringTypeParameter(string parameterType, int declaringTypeGenericParameterCount, int typeParameterIndex)
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                declaringTypeGenericParameterCount,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(typeParameterIndex));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
    }

    [TestCase("``0", 1, 0)]
    [TestCase("``1", 2, 1)]
    [TestCase("``10", 11, 10)]
    [TestCase("``2147483646", int.MaxValue, 2147483646)]
    public void TestTryParseMethodTypeParameter(string parameterType, int methodGenericParameterCount, int typeParameterIndex)
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(typeParameterIndex));
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
    }

    [TestCase("`0", 0, 0)]
    [TestCase("`0", 0, 1)]
    [TestCase("`1", 1, 2)]
    [TestCase("``0", 0, 0)]
    [TestCase("``0", 1, 0)]
    [TestCase("``1", 2, 1)]
    [TestCase("System.Collections.Generic.List{`0}", 0, 1)]
    [TestCase("System.Collections.Generic.List{``0}", 1, 0)]
    [TestCase("System.Collections.Generic.List{System.Collections.Generic.List{`1}}", 1, 0)]
    [TestCase("String", 5, 5)]
    [TestCase("System.", 5, 5)]
    [TestCase(".String", 5, 5)]
    [TestCase("System..String", 5, 5)]
    [TestCase("System.String{}", 5, 5)]
    [TestCase("System.List{System.Int32", 5, 5)]
    [TestCase("System.List{System.Int32}}", 5, 5)]
    [TestCase("System.List{{System.Int32}", 5, 5)]
    [TestCase("System.List{,}", 5, 5)]
    [TestCase("System.List{System.Int32,}", 5, 5)]
    [TestCase("System.List{,System.Int32}", 5, 5)]
    [TestCase("System.List}System.Int32{", 5, 5)]
    [TestCase("System.List{System.Int32}x", 5, 5)]
    [TestCase("System.List{System.Int32}{System.Int32}", 5, 5)]
    [TestCase("System.List{not valid}", 5, 5)]
    [TestCase("System.List{ System.Int32}", 5, 5)]
    [TestCase("System.List{System.Int32, System.Int32}", 5, 5)]
    [TestCase("System.List`1", 5, 5)]
    [TestCase("System.List`1{System.Int32}", 5, 5)]
    [TestCase("System.String ", 5, 5)]
    [TestCase(" System.String", 5, 5)]
    [TestCase("System.1String", 5, 5)]
    [TestCase("System.@class", 5, 5)]
    [TestCase("System.#ctor", 5, 5)]
    [TestCase("#ctor", 5, 5)]
    [TestCase("`", 5, 5)]
    [TestCase("``", 5, 5)]
    [TestCase("`00", 5, 5)]
    [TestCase("`01", 5, 5)]
    [TestCase("``01", 5, 5)]
    [TestCase("`-1", 5, 5)]
    [TestCase("`+1", 5, 5)]
    [TestCase("`x", 5, 5)]
    [TestCase("` 1", 5, 5)]
    [TestCase("`1 ", 5, 5)]
    [TestCase("```0", 5, 5)]
    [TestCase("`0`0", 5, 5)]
    [TestCase("`0{System.Int32}", 5, 5)]
    [TestCase("`2147483648", int.MaxValue, 5)]
    [TestCase("``2147483648", 5, int.MaxValue)]
    [TestCase("`10000000000", int.MaxValue, 5)]
    [TestCase("``10000000000", 5, int.MaxValue)]
    [TestCase("`99999999999999999999", int.MaxValue, 5)]
    public void TestTryParseInvalid(string parameterType, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                declaringTypeGenericParameterCount,
                                                                methodGenericParameterCount,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.Zero);
        Assert.That(Parts.MethodTypeParameterIndex, Is.Zero);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
    }

    [TestCase("System.Int32[]")]
    [TestCase("System.Int32[0:,0:]")]
    [TestCase("System.Int32*")]
    [TestCase("System.Int32@")]
    [TestCase("`0[]")]
    [TestCase("``0*")]
    [TestCase("System.Collections.Generic.List{System.Int32}[]")]
    public void TestTryParseSuffixed(string parameterType)
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 1,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.Zero);
        Assert.That(Parts.MethodTypeParameterIndex, Is.Zero);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
    }

    [Test]
    public void TestTryParseSuffixedTypeArguments()
    {
        const string First = "System.Int32[0:,0:]";
        const string Second = "``0*[]";
        const string ParameterType = $"System.Collections.Generic.Dictionary{{{First},{Second}}}";
        string[] Expected = [First, Second];

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 1,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(GenericNamespace));
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSingleSegment("Dictionary", Expected)));
    }

    [TestCase("System.Collections.Generic.List{System.Int32[0:]}")]
    [TestCase("System.Collections.Generic.List{System.Int32@}")]
    [TestCase("System.Collections.Generic.List{``1[]}")]
    [TestCase("System.Collections.Generic.List{`0*}")]
    [TestCase("System.Collections.Generic.Dictionary{System.Int32[0:,0:}")]
    [TestCase("System.Collections.Generic.Dictionary{System.Int32[0:,0:]],System.Int32}")]
    public void TestTryParseInvalidSuffixedTypeArgument(string parameterType)
        => Assert.That(StringFormatHelper.TryParseParameterType(parameterType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 1, out _), Is.False);

    [Test]
    public void TestToSuffixedTypeArguments()
    {
        string Result = StringFormatHelper.ToParameterType(GenericNamespace,
                                                           [new ParameterTypeSegment("Dictionary", ["System.Int32[0:,0:]", "`0*[]"])],
                                                           declaringTypeGenericParameterCount: 1,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.Collections.Generic.Dictionary{System.Int32[0:,0:],`0*[]}"));
    }

    [TestCase("System.Int32@")]
    [TestCase("System.Int32[0:]")]
    [TestCase("``0[]")]
    public void TestToInvalidSuffixedTypeArgument(string typeArgument)
        => Assert.That(() => StringFormatHelper.ToParameterType(GenericNamespace, [new ParameterTypeSegment("List", [typeArgument])], declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{typeArgument}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(string.Empty,
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 1,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.Zero);
        Assert.That(Parts.MethodTypeParameterIndex, Is.Zero);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
    }

    [TestCase("System.String")]
    [TestCase("`0")]
    [TestCase("not valid")]
    public void TestTryParseNegativeCount(string parameterType)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.TryParseParameterType(parameterType, Sample.NegativeCount, methodGenericParameterCount: 1, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.TryParseParameterType(parameterType, declaringTypeGenericParameterCount: 1, Sample.NegativeCount, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void TestBuildThenParseDeclaringTypeParameter()
    {
        const int Index = 2;
        const int Count = 3;
        string ParameterType = StringFormatHelper.ToParameterType((Index, Count, 0, string.Empty, []));

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                Count,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(Index));
        Assert.That(Parts.MethodTypeParameterIndex, Is.LessThan(0));
    }

    [Test]
    public void TestBuildThenParseMethodTypeParameter()
    {
        const int Index = 2;
        const int Count = 3;
        string ParameterType = StringFormatHelper.ToParameterType((Index, 0, Count, string.Empty, []));

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                declaringTypeGenericParameterCount: 0,
                                                                Count,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.LessThan(0));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(Index));
    }

    [Test]
    public void TestBuildThenParseNamedType()
    {
        const string Identifier = "Dictionary";
        const int DeclaringTypeCount = 1;
        const int MethodCount = 1;
        ImmutableArray<string> TypeArguments = [DeclaringTypeParameter, MethodTypeParameter];
        string ParameterType = StringFormatHelper.ToParameterType((-1, DeclaringTypeCount, MethodCount, GenericNamespace, [new ParameterTypeSegment(Identifier, TypeArguments)]));

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                DeclaringTypeCount,
                                                                MethodCount,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.LessThan(0));
        Assert.That(Parts.MethodTypeParameterIndex, Is.LessThan(0));
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(GenericNamespace));
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSingleSegment(Identifier, TypeArguments.AsSpan())));
    }

    [TestCase("System.String")]
    [TestCase("System.Collections.Generic.Dictionary{`0,``0}")]
    [TestCase("System.Collections.Generic.List{System.Collections.Generic.List{`2}}")]
    public void TestParseThenBuildNamedType(string parameterType)
    {
        const int DeclaringTypeCount = 3;
        const int MethodCount = 4;

        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                DeclaringTypeCount,
                                                                MethodCount,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToParameterType((-1, DeclaringTypeCount, MethodCount, Parts.NamespaceQualifiedName, Parts.Segments));

        Assert.That(Result, Is.EqualTo(parameterType));
    }

    [TestCase("`0")]
    [TestCase("`2")]
    public void TestParseThenBuildDeclaringTypeParameter(string parameterType)
    {
        const int DeclaringTypeCount = 3;
        const int MethodCount = 4;

        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                DeclaringTypeCount,
                                                                MethodCount,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToParameterType((Parts.DeclaringTypeParameterIndex, DeclaringTypeCount, 0, string.Empty, []));

        Assert.That(Result, Is.EqualTo(parameterType));
    }

    [TestCase("``0")]
    [TestCase("``3")]
    public void TestParseThenBuildMethodTypeParameter(string parameterType)
    {
        const int DeclaringTypeCount = 3;
        const int MethodCount = 4;

        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                DeclaringTypeCount,
                                                                MethodCount,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToParameterType((Parts.MethodTypeParameterIndex, 0, MethodCount, string.Empty, []));

        Assert.That(Result, Is.EqualTo(parameterType));
    }

    [Test]
    public void TestToNestedType()
    {
        ImmutableArray<ParameterTypeSegment> Segments = [new("Dictionary", [DeclaringTypeParameter, "System.String"]), new("KeyCollection", [])];

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.ToParameterType(GenericNamespace, Segments.AsSpan(), declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0),
                    Is.EqualTo(KeyCollectionType));
        Assert.That(StringFormatHelper.ToParameterType((-1, 1, 0, GenericNamespace, Segments)),
                    Is.EqualTo(KeyCollectionType));
    }

    [Test]
    public void TestToNestedGenericTypes()
    {
        ParameterTypeSegment[] Segments = [new("Outer", ["System.Int32"]), new("Inner", [DeclaringTypeParameter]), new("Deepest", [])];

        string Result = StringFormatHelper.ToParameterType("Ns", Segments, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("Ns.Outer{System.Int32}.Inner{`0}.Deepest"));
    }

    [Test]
    public void TestToNestedTypeNonGenericFirstSegment()
        => Assert.That(() => StringFormatHelper.ToParameterType("Ns", [new ParameterTypeSegment("Outer", []), new ParameterTypeSegment("Inner", ["System.Int32"])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("A parameter type with several type segments starts with a type segment that has type arguments. (Parameter 'segments')"));

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("List{System.Int32}")]
    [TestCase("")]
    public void TestToNestedTypeInvalidIdentifier(string identifier)
        => Assert.That(() => StringFormatHelper.ToParameterType("Ns", [new ParameterTypeSegment("Outer", ["System.Int32"]), new ParameterTypeSegment(identifier, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'segments')"));

    [TestCase("not valid")]
    [TestCase("`0")]
    [TestCase("``0")]
    [TestCase("System.Int32@")]
    public void TestToNestedTypeInvalidTypeArgument(string typeArgument)
        => Assert.That(() => StringFormatHelper.ToParameterType("Ns", [new ParameterTypeSegment("Outer", ["System.Int32"]), new ParameterTypeSegment("Inner", [typeArgument])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{typeArgument}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [Test]
    public void TestToNestedTypeNullTypeArgument()
    {
        string NullString = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.ToParameterType("Ns", [new ParameterTypeSegment("Outer", ["System.Int32"]), new ParameterTypeSegment("Inner", [NullString])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'segments')"));
    }

    [Test]
    public void TestTryParseNestedType()
    {
        ParameterTypeSegment[] Expected = [new("Dictionary", [DeclaringTypeParameter, "System.String"]), new("KeyCollection", [])];

        bool IsValid = StringFormatHelper.TryParseParameterType(KeyCollectionType,
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(GenericNamespace));
        Assert.That(Parts.Segments, Is.EqualTo(Expected));
    }

    [Test]
    public void TestTryParseNestedGenericTypes()
    {
        ParameterTypeSegment[] Expected = [new("Outer", ["System.Int32"]), new("Inner", [DeclaringTypeParameter]), new("Deepest", [])];

        bool IsValid = StringFormatHelper.TryParseParameterType("Ns.Outer{System.Int32}.Inner{`0}.Deepest",
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo("Ns"));
        Assert.That(Parts.Segments, Is.EqualTo(Expected));
    }

    [Test]
    public void TestTryParseNonGenericContainingType()
    {
        bool IsValid = StringFormatHelper.TryParseParameterType("Ns.NonGenericOuter.Nested",
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo("Ns.NonGenericOuter"));
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSingleSegment("Nested", [])));
    }

    [Test]
    public void TestTryParseNestedTypeArgumentWithSegments()
    {
        const string ParameterType = $"System.Collections.Generic.List{{{KeyCollectionType}}}";
        string[] Expected = [KeyCollectionType];

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(GenericNamespace));
        Assert.That(Parts.Segments, Is.EqualTo(Sample.CreateSingleSegment("List", Expected)));
    }

    [TestCase("Outer{System.Int32}.Inner", 0)]
    [TestCase("Ns.Outer{System.Int32}.", 0)]
    [TestCase("Ns.Outer{System.Int32}..Inner", 0)]
    [TestCase("Ns.Outer{System.Int32}.1Inner", 0)]
    [TestCase("Ns.Outer{System.Int32}.Inner{}", 0)]
    [TestCase("Ns.Outer{System.Int32}.Inner{`1}", 1)]
    [TestCase("Ns.Outer{System.Int32}.Inner{System.Int32", 0)]
    [TestCase("Ns.Outer{System.Int32}Inner", 0)]
    [TestCase("Ns.Outer{System.Int32}.Inner`1", 0)]
    [TestCase("Ns.Outer{System.Int32} .Inner", 0)]
    [TestCase("Ns.Outer{System.Int32}.@Inner", 0)]
    public void TestTryParseInvalidNestedType(string parameterType, int declaringTypeGenericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                declaringTypeGenericParameterCount,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
    }

    [TestCase(KeyCollectionType)]
    [TestCase("Ns.Outer{System.Int32}.Inner{`0}.Deepest")]
    [TestCase("Ns.NonGenericOuter.Outer{`0}.Plain")]
    [TestCase("System.Collections.Generic.List{System.Collections.Generic.Dictionary{`0,System.String}.KeyCollection}")]
    public void TestParseThenBuildNestedType(string parameterType)
    {
        const int DeclaringTypeCount = 1;

        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                DeclaringTypeCount,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToParameterType((-1, DeclaringTypeCount, 0, Parts.NamespaceQualifiedName, Parts.Segments));

        Assert.That(Result, Is.EqualTo(parameterType));
    }

    [Test]
    public void TestAreValidParameterTypeSegments()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("String", [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.True);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("Dictionary", [DeclaringTypeParameter, MethodTypeParameter])], declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 1), Is.True);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("List", ["System.Int32[]"])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.True);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("Dictionary", [DeclaringTypeParameter, "System.String"]), new ParameterTypeSegment("KeyCollection", [])], declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0), Is.True);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("String", default)], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.True);
    }

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("@class")]
    [TestCase("List`1")]
    [TestCase("List{System.Int32}")]
    [TestCase("#ctor")]
    public void TestAreValidParameterTypeSegmentsInvalidIdentifier(string identifier)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment(identifier, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("Outer", ["System.Int32"]), new ParameterTypeSegment(identifier, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
    }

    [TestCase("not valid", 1, 1)]
    [TestCase("String", 1, 1)]
    [TestCase("System.String{}", 1, 1)]
    [TestCase("`0", 0, 1)]
    [TestCase("``1", 1, 1)]
    [TestCase("System.Collections.Generic.List{``0}", 1, 0)]
    [TestCase("System.Int32@", 0, 0)]
    [TestCase("System.Int32[0:]", 0, 0)]
    public void TestAreValidParameterTypeSegmentsInvalidTypeArgument(string typeArgument, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("Dictionary", ["System.String", typeArgument])], declaringTypeGenericParameterCount, methodGenericParameterCount), Is.False);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("Outer", ["System.Int32"]), new ParameterTypeSegment("Inner", [typeArgument])], declaringTypeGenericParameterCount, methodGenericParameterCount), Is.False);
    }

    [Test]
    public void TestAreValidParameterTypeSegmentsEmptyIdentifier()
        => Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment(string.Empty, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);

    [Test]
    public void TestAreValidParameterTypeSegmentsNull()
    {
        ParameterTypeSegment NullSegment = Sample.CreateNull<ParameterTypeSegment>();
        string NullString = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([NullSegment], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment(NullString, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("Dictionary", ["System.String", NullString])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
    }

    [Test]
    public void TestAreValidParameterTypeSegmentsNonGenericFirstSegment()
        => Assert.That(StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("Outer", []), new ParameterTypeSegment("Inner", ["System.Int32"])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);

    [Test]
    public void TestAreValidParameterTypeSegmentsEmpty()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments([], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments(default, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
        Assert.That(StringFormatHelper.AreValidParameterTypeSegments(default(ImmutableArray<ParameterTypeSegment>).AsSpan(), declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
    }

    [Test]
    public void TestAreValidParameterTypeSegmentsNegativeCounts()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("String", [])], Sample.NegativeCount, methodGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
        Assert.That(() => StringFormatHelper.AreValidParameterTypeSegments([new ParameterTypeSegment("String", [])], declaringTypeGenericParameterCount: 0, Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("methodGenericParameterCount"));
    }

    [TestCase(0, 1, 0, ExpectedResult = true)]
    [TestCase(0, 0, 1, ExpectedResult = true)]
    [TestCase(1, 1, 0, ExpectedResult = true)]
    [TestCase(0, 1, -1, ExpectedResult = true)]
    [TestCase(0, -1, 1, ExpectedResult = true)]
    [TestCase(0, 0, 0, ExpectedResult = false)]
    [TestCase(0, 1, 1, ExpectedResult = false)]
    [TestCase(0, -1, -1, ExpectedResult = false)]
    public bool TestIsValidParameterTypePartsTypeParameter(int typeParameterIndex, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => StringFormatHelper.IsValidParameterTypeParts((typeParameterIndex, declaringTypeGenericParameterCount, methodGenericParameterCount, Sample.Invalid, [new ParameterTypeSegment(Sample.Invalid, [Sample.Invalid])]));

    [Test]
    public void TestIsValidParameterTypePartsTypeParameterNullNamespace()
    {
        string NullNamespace = Sample.CreateNull<string>();

        Assert.That(StringFormatHelper.IsValidParameterTypeParts((0, 1, 0, NullNamespace, default)), Is.True);
    }

    [Test]
    public void TestIsValidParameterTypePartsNamedType()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((-1, 0, 0, "System", [new ParameterTypeSegment("String", [])])), Is.True);
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((-1, 1, 1, GenericNamespace, [new ParameterTypeSegment("Dictionary", [DeclaringTypeParameter, MethodTypeParameter])])), Is.True);
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((int.MinValue, 0, 0, "System", [new ParameterTypeSegment("String", [])])), Is.True);
    }

    [TestCase("not valid")]
    [TestCase("System.")]
    [TestCase(".System")]
    [TestCase("System.List`1")]
    [TestCase("")]
    public void TestIsValidParameterTypePartsInvalidNamespace(string namespaceQualifiedName)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((-1, 0, 0, namespaceQualifiedName, [new ParameterTypeSegment("String", [])])), Is.False);
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((-1, Sample.NegativeCount, 0, namespaceQualifiedName, [new ParameterTypeSegment("String", [])])), Is.False);
    }

    [Test]
    public void TestIsValidParameterTypePartsInvalidSegments()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((-1, 0, 1, GenericNamespace, [new ParameterTypeSegment("Dictionary", [DeclaringTypeParameter, MethodTypeParameter])])), Is.False);
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((-1, 0, 0, "Ns", [new ParameterTypeSegment("Outer", []), new ParameterTypeSegment("Inner", ["System.Int32"])])), Is.False);
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((-1, 0, 0, Sample.Namespace, [])), Is.False);
        Assert.That(StringFormatHelper.IsValidParameterTypeParts((-1, 0, 0, Sample.Namespace, default)), Is.False);
    }

    [Test]
    public void TestIsValidParameterTypePartsNullNamespace()
    {
        string NullNamespace = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.IsValidParameterTypeParts((-1, 0, 0, NullNamespace, [new ParameterTypeSegment("String", [])])),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
    }

    [Test]
    public void TestIsValidParameterTypePartsNegativeCounts()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.IsValidParameterTypeParts((-1, Sample.NegativeCount, 0, Sample.Namespace, [new ParameterTypeSegment("String", [])])),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
        Assert.That(() => StringFormatHelper.IsValidParameterTypeParts((-1, 0, Sample.NegativeCount, Sample.Namespace, [new ParameterTypeSegment("String", [])])),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("methodGenericParameterCount"));
    }
}
