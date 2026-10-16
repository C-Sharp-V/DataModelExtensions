namespace CSharpV.Models.Test;

using System;
using System.Collections.Generic;
using NUnit.Framework;

[TestFixture]
internal class ParameterTypeTest
{
    private const string GenericNamespace = "System.Collections.Generic";
    private const string DeclaringTypeParameter = "`0";
    private const string MethodTypeParameter = "``0";
    private const string GenericType = "System.Collections.Generic.Dictionary{`0,``0}";
    private const string NestedGenericType = "System.Collections.Generic.List{`0}";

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
        string Result = StringFormatHelper.ToParameterType("System", "String", [], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.String"));
    }

    [Test]
    public void TestToGenericType()
    {
        string Result = StringFormatHelper.ToParameterType(GenericNamespace,
                                                           "Dictionary",
                                                           ["System.String", "System.Int32"],
                                                           declaringTypeGenericParameterCount: 0,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.Collections.Generic.Dictionary{System.String,System.Int32}"));
    }

    [Test]
    public void TestToGenericTypeWithTypeParameters()
    {
        string Result = StringFormatHelper.ToParameterType(GenericNamespace,
                                                           "Dictionary",
                                                           [DeclaringTypeParameter, MethodTypeParameter],
                                                           declaringTypeGenericParameterCount: 1,
                                                           methodGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo(GenericType));
    }

    [Test]
    public void TestToNestedGenericType()
    {
        string Result = StringFormatHelper.ToParameterType(GenericNamespace,
                                                           "List",
                                                           [NestedGenericType],
                                                           declaringTypeGenericParameterCount: 1,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.Collections.Generic.List{System.Collections.Generic.List{`0}}"));
    }

    [TestCase("not valid")]
    [TestCase("System.")]
    [TestCase(".System")]
    [TestCase("System.List`1")]
    public void TestToInvalidNamespace(string namespaceQualifiedName)
        => Assert.That(() => StringFormatHelper.ToParameterType(namespaceQualifiedName, "String", [], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToEmptyNamespace()
        => Assert.That(() => StringFormatHelper.ToParameterType(string.Empty, "String", [], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToNullNamespace()
    {
        string NullNamespace = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameterType(NullNamespace, "String", [], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
        Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 0, NullNamespace, "String", [])),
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
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, identifier, [], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToEmptyIdentifier()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, string.Empty, [], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, NullIdentifier, [], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 0, Sample.Namespace, NullIdentifier, [])),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [Test]
    public void TestToNegativeDeclaringTypeCount()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, "String", [], Sample.NegativeCount, methodGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [Test]
    public void TestToNegativeMethodCount()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, "String", [], declaringTypeGenericParameterCount: 0, Sample.NegativeCount),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [Test]
    public void TestToNullTypeArguments()
    {
        IEnumerable<string> NullCollection = Sample.CreateNull<IEnumerable<string>>();

        Assert.That(() => StringFormatHelper.ToParameterType(Sample.Namespace, "String", NullCollection, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameters"));
    }

    [Test]
    public void TestToFromTupleNullTypeArguments()
    {
        IEnumerable<string> NullCollection = Sample.CreateNull<IEnumerable<string>>();

        Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 0, Sample.Namespace, "String", NullCollection)),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameters"));
    }

    [Test]
    public void TestToNullTypeArgument()
    {
        string NullString = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.ToParameterType(GenericNamespace,
                                                             "Dictionary",
                                                             ["System.String", NullString],
                                                             declaringTypeGenericParameterCount: 0,
                                                             methodGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentException>());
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
                                                                "Dictionary",
                                                                ["System.String", typeArgument],
                                                                declaringTypeGenericParameterCount,
                                                                methodGenericParameterCount),
                       Throws.TypeOf<ArgumentException>());

    [TestCase(0, 1, ExpectedResult = "`0")]
    [TestCase(2, 3, ExpectedResult = "`2")]
    public string TestToFromTupleDeclaringTypeParameter(int typeParameterIndex, int declaringTypeGenericParameterCount)
        => StringFormatHelper.ToParameterType((typeParameterIndex, declaringTypeGenericParameterCount, 0, string.Empty, string.Empty, []));

    [TestCase(0, 1, ExpectedResult = "``0")]
    [TestCase(2, 3, ExpectedResult = "``2")]
    public string TestToFromTupleMethodTypeParameter(int typeParameterIndex, int methodGenericParameterCount)
        => StringFormatHelper.ToParameterType((typeParameterIndex, 0, methodGenericParameterCount, string.Empty, string.Empty, []));

    [Test]
    public void TestToFromTupleTypeParameterIgnoresNamedTypeParts()
    {
        string Result = StringFormatHelper.ToParameterType((0, 1, 0, Sample.Invalid, Sample.Invalid, [Sample.Invalid]));

        Assert.That(Result, Is.EqualTo(DeclaringTypeParameter));
    }

    [Test]
    public void TestToFromTupleNoCount()
        => Assert.That(() => StringFormatHelper.ToParameterType((0, 0, 0, string.Empty, string.Empty, [])),
                       Throws.ArgumentException.With.Message.EqualTo("A type parameter index requires exactly one of the two numbers of type parameters to be greater than zero. (Parameter 'parts')"));

    [Test]
    public void TestToFromTupleBothCounts()
        => Assert.That(() => StringFormatHelper.ToParameterType((0, 1, 1, string.Empty, string.Empty, [])),
                       Throws.ArgumentException.With.Message.EqualTo("A type parameter index requires exactly one of the two numbers of type parameters to be greater than zero. (Parameter 'parts')"));

    [TestCase(1, 1, 0)]
    [TestCase(1, 0, 1)]
    public void TestToFromTupleIndexOutOfRange(int typeParameterIndex, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => Assert.That(() => StringFormatHelper.ToParameterType((typeParameterIndex,
                                                                 declaringTypeGenericParameterCount,
                                                                 methodGenericParameterCount,
                                                                 string.Empty,
                                                                 string.Empty,
                                                                 [])),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [TestCase(-1)]
    [TestCase(-2)]
    [TestCase(int.MinValue)]
    public void TestToFromTupleNamedType(int typeParameterIndex)
    {
        string Result = StringFormatHelper.ToParameterType((typeParameterIndex, 0, 0, "System", "String", []));

        Assert.That(Result, Is.EqualTo("System.String"));
    }

    [Test]
    public void TestToFromTupleGenericType()
    {
        string Result = StringFormatHelper.ToParameterType((-1, 1, 1, GenericNamespace, "Dictionary", [DeclaringTypeParameter, MethodTypeParameter]));

        Assert.That(Result, Is.EqualTo(GenericType));
    }

    [Test]
    public void TestToFromTupleInvalidTypeArgument()
        => Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 1, GenericNamespace, "Dictionary", [DeclaringTypeParameter, MethodTypeParameter])),
                       Throws.ArgumentException.With.Message.EqualTo("'`0,``0' contains a parameter type that is invalid or nested too deeply. (Parameter 'parameters')"));

    [Test]
    public void TestTryParseNull()
    {
        string NullParameterType = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseParameterType(NullParameterType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _),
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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(namespaceQualifiedName));
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
        Assert.That(Parts.Parameters, Is.Empty);
    }

    [Test]
    public void TestTryParseGenericType()
    {
        string[] Expected = [DeclaringTypeParameter, MethodTypeParameter];

        bool IsValid = StringFormatHelper.TryParseParameterType(GenericType,
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 1,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(GenericNamespace));
        Assert.That(Parts.Identifier, Is.EqualTo("Dictionary"));
        Assert.That(Parts.Parameters, Is.EqualTo(Expected));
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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo("System"));
        Assert.That(Parts.Identifier, Is.EqualTo("Tuple"));
        Assert.That(Parts.Parameters, Is.EqualTo(Expected));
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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(typeParameterIndex));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.Parameters, Is.Empty);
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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.EqualTo(-1));
        Assert.That(Parts.MethodTypeParameterIndex, Is.EqualTo(typeParameterIndex));
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.Parameters, Is.Empty);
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
    public void TestTryParseInvalid(string parameterType, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(parameterType,
                                                                declaringTypeGenericParameterCount,
                                                                methodGenericParameterCount,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.Zero);
        Assert.That(Parts.MethodTypeParameterIndex, Is.Zero);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.Parameters, Is.Empty);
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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.Zero);
        Assert.That(Parts.MethodTypeParameterIndex, Is.Zero);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.Parameters, Is.Empty);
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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(GenericNamespace));
        Assert.That(Parts.Identifier, Is.EqualTo("Dictionary"));
        Assert.That(Parts.Parameters, Is.EqualTo(Expected));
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
                                                           "Dictionary",
                                                           ["System.Int32[0:,0:]", "`0*[]"],
                                                           declaringTypeGenericParameterCount: 1,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.Collections.Generic.Dictionary{System.Int32[0:,0:],`0*[]}"));
    }

    [TestCase("System.Int32@")]
    [TestCase("System.Int32[0:]")]
    [TestCase("``0[]")]
    public void TestToInvalidSuffixedTypeArgument(string typeArgument)
        => Assert.That(() => StringFormatHelper.ToParameterType(GenericNamespace, "List", [typeArgument], declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{typeArgument}' contains a parameter type that is invalid or nested too deeply. (Parameter 'parameters')"));

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(string.Empty,
                                                                declaringTypeGenericParameterCount: 1,
                                                                methodGenericParameterCount: 1,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.Zero);
        Assert.That(Parts.MethodTypeParameterIndex, Is.Zero);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.Parameters, Is.Empty);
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
        string ParameterType = StringFormatHelper.ToParameterType((Index, Count, 0, string.Empty, string.Empty, []));

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                Count,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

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
        string ParameterType = StringFormatHelper.ToParameterType((Index, 0, Count, string.Empty, string.Empty, []));

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                declaringTypeGenericParameterCount: 0,
                                                                Count,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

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
        string[] TypeArguments = [DeclaringTypeParameter, MethodTypeParameter];
        string ParameterType = StringFormatHelper.ToParameterType((-1, DeclaringTypeCount, MethodCount, GenericNamespace, Identifier, TypeArguments));

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType,
                                                                DeclaringTypeCount,
                                                                MethodCount,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.LessThan(0));
        Assert.That(Parts.MethodTypeParameterIndex, Is.LessThan(0));
        Assert.That(Parts.NamespaceQualifiedName, Is.EqualTo(GenericNamespace));
        Assert.That(Parts.Identifier, Is.EqualTo(Identifier));
        Assert.That(Parts.Parameters, Is.EqualTo(TypeArguments));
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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToParameterType((-1, DeclaringTypeCount, MethodCount, Parts.NamespaceQualifiedName, Parts.Identifier, Parts.Parameters));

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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToParameterType((Parts.DeclaringTypeParameterIndex, DeclaringTypeCount, 0, string.Empty, string.Empty, []));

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
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToParameterType((Parts.MethodTypeParameterIndex, 0, MethodCount, string.Empty, string.Empty, []));

        Assert.That(Result, Is.EqualTo(parameterType));
    }
}
