namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using NUnit.Framework;

[TestFixture]
internal class MethodSignatureTest
{
    private const string Constructor = "#ctor";
    private const string StaticConstructor = "#cctor";
    private const string MoneyType = "Ns.Money";
    private const string DecimalType = "System.Decimal";
    private const string StringType = "System.String";
    private const string IntType = "System.Int32";
    private const string DeclaringTypeParameter = "`0";
    private const string MethodTypeParameter = "``0";
    private const string ConverterType = "System.Converter{`0,``0}";
    private const string RowType = "System.Int32[]";
    private const string GridParameter = "System.Double[0:,0:]@";
    private const string FillSignature = $"Fill({RowType},{GridParameter})";

    [Test]
    public void TestToNoParameter()
    {
        const string Identifier = "Clone";

        string Result = StringFormatHelper.ToMethodSignature(Identifier, methodGenericParameterCount: 0, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(Identifier));
    }

    [Test]
    public void TestToOneParameter()
    {
        string Result = StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 0, [StringType], returnType: string.Empty, declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("Parse(System.String)"));
    }

    [Test]
    public void TestToSeveralParameters()
    {
        string Result = StringFormatHelper.ToMethodSignature("Insert", methodGenericParameterCount: 0, [IntType, DeclaringTypeParameter], returnType: string.Empty, declaringTypeGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo("Insert(System.Int32,`0)"));
    }

    [Test]
    public void TestToGenericMethodNoParameter()
    {
        string Result = StringFormatHelper.ToMethodSignature("Create", methodGenericParameterCount: 2, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("Create``2"));
    }

    [Test]
    public void TestToGenericMethod()
    {
        string Result = StringFormatHelper.ToMethodSignature("ConvertAll", methodGenericParameterCount: 1, [ConverterType], returnType: string.Empty, declaringTypeGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo("ConvertAll``1(System.Converter{`0,``0})"));
    }

    [Test]
    public void TestToConstructorNoParameter()
    {
        string Result = StringFormatHelper.ToMethodSignature(Constructor, methodGenericParameterCount: 0, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(Constructor));
    }

    [Test]
    public void TestToConstructor()
    {
        string Result = StringFormatHelper.ToMethodSignature(Constructor, methodGenericParameterCount: 0, [IntType], returnType: string.Empty, declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("#ctor(System.Int32)"));
    }

    [Test]
    public void TestToFromTuple()
    {
        string Result = StringFormatHelper.ToMethodSignature(("ConvertAll", 1, [ConverterType], string.Empty), declaringTypeGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo("ConvertAll``1(System.Converter{`0,``0})"));
    }

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a b")]
    [TestCase("@class")]
    [TestCase("M``1")]
    [TestCase("M(")]
    [TestCase("#Cctor")]
    [TestCase("op_Implicit~System.Int32")]
    [TestCase("#Ctor")]
    public void TestToInvalidIdentifier(string identifier)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount: 0, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'identifier')"));
        Assert.That(() => StringFormatHelper.ToMethodSignature((identifier, 0, [], string.Empty), declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'identifier')"));
    }

    [Test]
    public void TestToEmptyIdentifier()
        => Assert.That(() => StringFormatHelper.ToMethodSignature(string.Empty, methodGenericParameterCount: 0, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("'' is not a valid identifier. (Parameter 'identifier')"));

    [Test]
    public void TestToNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature(NullIdentifier, methodGenericParameterCount: 0, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToMethodSignature((NullIdentifier, 0, [], string.Empty), declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [Test]
    public void TestToNullIdentifierCheckedFirst()
    {
        string NullIdentifier = Sample.CreateNull<string>();
        string NullReturnType = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature(NullIdentifier, methodGenericParameterCount: 0, [], NullReturnType, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToMethodSignature(NullIdentifier, methodGenericParameterCount: -1, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [Test]
    public void TestToNegativeMethodCount()
        => Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", Sample.NegativeCount, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [Test]
    public void TestToNegativeDeclaringTypeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 0, [], returnType: string.Empty, Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.ToMethodSignature(("Parse", 0, [], string.Empty), Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void TestToDefaultParameters()
    {
        const string Identifier = "Clone";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.ToMethodSignature(Identifier, methodGenericParameterCount: 0, default, returnType: string.Empty, declaringTypeGenericParameterCount: 0), Is.EqualTo(Identifier));
        Assert.That(StringFormatHelper.ToMethodSignature(Identifier, methodGenericParameterCount: 0, default(ImmutableArray<string>).AsSpan(), returnType: string.Empty, declaringTypeGenericParameterCount: 0), Is.EqualTo(Identifier));
    }

    [Test]
    public void TestToFromTupleDefaultParameters()
    {
        const string Identifier = "Clone";

        Assert.That(StringFormatHelper.ToMethodSignature((Identifier, 0, default(ImmutableArray<string>), string.Empty), declaringTypeGenericParameterCount: 0), Is.EqualTo(Identifier));
    }

    [Test]
    public void TestToNullParameter()
    {
        string NullString = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 0, [StringType, NullString], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'parameters')"));
        Assert.That(() => StringFormatHelper.ToMethodSignature(("Parse", 0, [StringType, NullString], string.Empty), declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo("The collection contains a null element. (Parameter 'parameters')"));
    }

    [Test]
    public void TestToGenericConstructor()
        => Assert.That(() => StringFormatHelper.ToMethodSignature(Constructor, methodGenericParameterCount: 1, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("A constructor has no type parameters. (Parameter 'methodGenericParameterCount')"));

    [TestCase("`0", 1, 0)]
    [TestCase("``0", 0, 1)]
    [TestCase("System.Collections.Generic.List{`0}", 1, 0)]
    [TestCase("System.Collections.Generic.List{``0}", 0, 1)]
    public void TestToInvalidParameter(string parameter, int methodGenericParameterCount, int declaringTypeGenericParameterCount)
        => Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount, [StringType, parameter], returnType: string.Empty, declaringTypeGenericParameterCount),
                       Throws.ArgumentException.With.Message.EqualTo($"'System.String,{parameter}' contains an invalid parameter. (Parameter 'parameters')"));

    [TestCase("not valid")]
    [TestCase("String")]
    [TestCase("System.String{}")]
    [TestCase("`1")]
    [TestCase("System.String@@")]
    [TestCase("System.String@[]")]
    [TestCase("System.String[0:]")]
    [TestCase("System.String[33]")]
    [TestCase("``1")]
    public void TestToInvalidParameter(string parameter)
        => Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 1, [StringType, parameter], returnType: string.Empty, declaringTypeGenericParameterCount: 1),
                       Throws.ArgumentException.With.Message.EqualTo($"'System.String,{parameter}' contains an invalid parameter. (Parameter 'parameters')"));

    [Test]
    public void TestTryParseNoParameter()
    {
        const string Identifier = "Clone";

        bool IsValid = StringFormatHelper.TryParseMethodSignature(Identifier,
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(Identifier));
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.Empty);
    }

    [Test]
    public void TestTryParseOneParameter()
    {
        string[] Expected = [StringType];

        bool IsValid = StringFormatHelper.TryParseMethodSignature("Parse(System.String)",
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo("Parse"));
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.EqualTo(Expected));
    }

    [Test]
    public void TestTryParseSeveralParameters()
    {
        string[] Expected = [IntType, DeclaringTypeParameter];

        bool IsValid = StringFormatHelper.TryParseMethodSignature("Insert(System.Int32,`0)",
                                                                  declaringTypeGenericParameterCount: 1,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo("Insert"));
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.EqualTo(Expected));
    }

    [Test]
    public void TestTryParseGenericMethodNoParameter()
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature("Create``2",
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo("Create"));
        Assert.That(Parts.MethodGenericParameterCount, Is.EqualTo(2));
        Assert.That(Parts.Parameters, Is.Empty);
    }

    [Test]
    public void TestTryParseGenericMethod()
    {
        string[] Expected = [ConverterType, MethodTypeParameter];

        bool IsValid = StringFormatHelper.TryParseMethodSignature("ConvertAll``1(System.Converter{`0,``0},``0)",
                                                                  declaringTypeGenericParameterCount: 1,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo("ConvertAll"));
        Assert.That(Parts.MethodGenericParameterCount, Is.EqualTo(1));
        Assert.That(Parts.Parameters, Is.EqualTo(Expected));
    }

    [Test]
    public void TestTryParseConstructorNoParameter()
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature(Constructor,
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(Constructor));
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.Empty);
    }

    [Test]
    public void TestTryParseConstructor()
    {
        string[] Expected = [IntType];

        bool IsValid = StringFormatHelper.TryParseMethodSignature("#ctor(System.Int32)",
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(Constructor));
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.EqualTo(Expected));
    }

    [TestCase("Add(`0)", 1, ExpectedResult = true)]
    [TestCase("Add(`0)", 2, ExpectedResult = true)]
    [TestCase("Add(`0)", int.MaxValue, ExpectedResult = true)]
    [TestCase("Add(`0)", 0, ExpectedResult = false)]
    [TestCase("Add(`1)", 1, ExpectedResult = false)]
    [TestCase("Add(System.Collections.Generic.List{`0})", 1, ExpectedResult = true)]
    [TestCase("Add(System.Collections.Generic.List{`0})", 0, ExpectedResult = false)]
    [TestCase("Convert``1(``0)", 0, ExpectedResult = true)]
    [TestCase("Convert``1(``1)", 0, ExpectedResult = false)]
    [TestCase("Convert(``0)", 0, ExpectedResult = false)]
    [TestCase("Convert``10(``9)", 0, ExpectedResult = true)]
    [TestCase("Convert``2147483647(``2147483646)", 0, ExpectedResult = true)]
    [TestCase("Convert``1(System.Collections.Generic.List{``1})", 0, ExpectedResult = false)]
    public bool TestTryParseTypeParameters(string methodSignature, int declaringTypeGenericParameterCount)
        => StringFormatHelper.TryParseMethodSignature(methodSignature, declaringTypeGenericParameterCount, out _);

    [TestCase("Clone()")]
    [TestCase("#ctor()")]
    [TestCase("#ctor``1")]
    [TestCase("#ctor``1(System.Int32)")]
    [TestCase("#cctor``1")]
    [TestCase("#cctor()")]
    [TestCase("#cctor(System.Int32)")]
    [TestCase("#Cctor")]
    [TestCase("op_Implicit(Ns.Money)")]
    [TestCase("op_Explicit(Ns.Money)")]
    [TestCase("op_CheckedExplicit(Ns.Money)")]
    [TestCase("op_Implicit(Ns.Money)~")]
    [TestCase("op_Implicit(Ns.Money)~System.Int32@")]
    [TestCase("op_Implicit(Ns.Money)~not valid")]
    [TestCase("op_Implicit(Ns.Money)~System.Int32~System.Int32")]
    [TestCase("op_Implicit(Ns.Money)~``0")]
    [TestCase("op_Implicit(Ns.Money)~ System.Int32")]
    [TestCase("op_Implicit~System.Int32(Ns.Money)")]
    [TestCase("op_implicit(Ns.Money)~System.Int32")]
    [TestCase("op_Addition(Ns.Money,Ns.Money)~Ns.Money")]
    [TestCase("Parse(System.String)~System.Int32")]
    [TestCase("#ctor(System.Int32)~System.Int32")]
    [TestCase("System#IDisposable#Dispose~System.Int32")]
    [TestCase("Ns#IConv{T}#op_Implicit(`0)~System.Int32")]
    [TestCase("System#IDisposable#")]
    [TestCase("#Dispose")]
    [TestCase("IDisposable#Dispose")]
    [TestCase("System#IDisposable#1Dispose")]
    [TestCase("System#IDisposable#Dispose#")]
    [TestCase("System.IDisposable#Dispose")]
    [TestCase("System#IEquatable{}#Equals(System.Object)")]
    [TestCase("System#IEquatable{`0}#Equals(`0)")]
    [TestCase("System#IEquatable{System#Int32[0:]}#Equals(System.Int32[])")]
    [TestCase("System#IDisposable[]#Dispose")]
    [TestCase("#Ctor")]
    [TestCase("ctor#")]
    [TestCase("Parse(System.String")]
    [TestCase("Parse System.String)")]
    [TestCase("Parse(System.String))")]
    [TestCase("Parse((System.String)")]
    [TestCase("Parse(System.String)x")]
    [TestCase("Parse(System.String)(System.String)")]
    [TestCase("Parse(,)")]
    [TestCase("Parse(System.String,)")]
    [TestCase("Parse(,System.String)")]
    [TestCase("Parse( System.String)")]
    [TestCase("Parse(System.String, System.Int32)")]
    [TestCase("Parse (System.String)")]
    [TestCase(" Parse(System.String)")]
    [TestCase("Parse(System.String) ")]
    [TestCase("Parse(not valid)")]
    [TestCase("Parse(String)")]
    [TestCase("Parse{System.String}")]
    [TestCase("M``0")]
    [TestCase("M``01")]
    [TestCase("M``")]
    [TestCase("M`1")]
    [TestCase("M```1")]
    [TestCase("M``1``1")]
    [TestCase("M``x")]
    [TestCase("M``-1")]
    [TestCase("M``+1")]
    [TestCase("M``2147483648")]
    [TestCase("M(System.String)``1")]
    [TestCase("``1")]
    [TestCase("(System.String)")]
    [TestCase("1M")]
    [TestCase("@M")]
    [TestCase("Parse(System.String@@)")]
    [TestCase("Parse(System.String@*)")]
    [TestCase("Parse(System.String[0:])")]
    [TestCase("Parse(System.String[,])")]
    [TestCase("Parse(System.String[0:,0:)")]
    [TestCase("Parse(System.String[0:,0:]],System.Int32)")]
    [TestCase("Parse(System.String[0:,0:],)")]
    [TestCase("Parse(System.Collections.Generic.List{System.String@})")]
    [TestCase("Parse(@)")]
    [TestCase("Parse(*)")]
    [TestCase("Parse([])")]
    [TestCase("System.M")]
    public void TestTryParseInvalid(string methodSignature)
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature(methodSignature,
                                                                  declaringTypeGenericParameterCount: 5,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.Empty);
        Assert.That(Parts.ReturnType, Is.Empty);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature(string.Empty,
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.Empty);
        Assert.That(Parts.ReturnType, Is.Empty);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullMethodSignature = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseMethodSignature(NullMethodSignature, 0, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("methodSignature"));
    }

    [TestCase("Parse(System.String)")]
    [TestCase("not valid")]
    public void TestTryParseNegativeDeclaringTypeCount(string methodSignature)
        => Assert.That(() => StringFormatHelper.TryParseMethodSignature(methodSignature, Sample.NegativeCount, out _), Throws.TypeOf<ArgumentOutOfRangeException>());

    [TestCase("Clone", 0)]
    [TestCase("Parse(System.String)", 0)]
    [TestCase("Insert(System.Int32,`0)", 1)]
    [TestCase("Create``2", 0)]
    [TestCase("ConvertAll``1(System.Converter{`0,``0},``0)", 1)]
    [TestCase("#ctor", 0)]
    [TestCase("#ctor(System.Int32)", 0)]
    [TestCase("TryParse(System.String,System.Int32@)", 0)]
    [TestCase("Fill(System.Int32[],System.Double[0:,0:]@)", 0)]
    [TestCase("Copy(System.Byte*,System.Int32[0:,0:][])", 0)]
    [TestCase("Swap``1(``0@,``0@)", 0)]
    [TestCase("Add(System.Collections.Generic.List{`0[]}*[])", 1)]
    public void TestParseThenBuild(string methodSignature, int declaringTypeGenericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature(methodSignature,
                                                                  declaringTypeGenericParameterCount,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToMethodSignature(Parts, declaringTypeGenericParameterCount);

        Assert.That(Result, Is.EqualTo(methodSignature));
    }

    [Test]
    public void TestBuildThenParse()
    {
        const string Identifier = "ConvertAll";
        const int MethodCount = 1;
        const int DeclaringTypeCount = 1;
        string[] Parameters = [ConverterType, MethodTypeParameter];
        string MethodSignature = StringFormatHelper.ToMethodSignature(Identifier, MethodCount, Parameters, returnType: string.Empty, DeclaringTypeCount);

        bool IsValid = StringFormatHelper.TryParseMethodSignature(MethodSignature,
                                                                  DeclaringTypeCount,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(Identifier));
        Assert.That(Parts.MethodGenericParameterCount, Is.EqualTo(MethodCount));
        Assert.That(Parts.Parameters, Is.EqualTo(Parameters));
    }

    [Test]
    public void TestToSuffixedParameters()
    {
        string Result = StringFormatHelper.ToMethodSignature("Fill", methodGenericParameterCount: 0, [RowType, GridParameter], returnType: string.Empty, declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(FillSignature));
    }

    [Test]
    public void TestTryParseSuffixedParameters()
    {
        string[] Expected = [RowType, GridParameter];

        bool IsValid = StringFormatHelper.TryParseMethodSignature(FillSignature,
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo("Fill"));
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.EqualTo(Expected));
    }

    [TestCase("Add(`0[])", 1, ExpectedResult = true)]
    [TestCase("Add(`0[])", 0, ExpectedResult = false)]
    [TestCase("Add(`0*@)", 1, ExpectedResult = true)]
    [TestCase("Add(`0*@)", 0, ExpectedResult = false)]
    [TestCase("Convert``1(``0[0:,0:])", 0, ExpectedResult = true)]
    [TestCase("Convert``1(``1[0:,0:])", 0, ExpectedResult = false)]
    public bool TestTryParseSuffixedTypeParameters(string methodSignature, int declaringTypeGenericParameterCount)
        => StringFormatHelper.TryParseMethodSignature(methodSignature, declaringTypeGenericParameterCount, out _);

    [Test]
    public void TestToStaticConstructor()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.ToMethodSignature(StaticConstructor, methodGenericParameterCount: 0, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                    Is.EqualTo(StaticConstructor));
        Assert.That(StringFormatHelper.ToMethodSignature((StaticConstructor, 0, [], string.Empty), declaringTypeGenericParameterCount: 0),
                    Is.EqualTo(StaticConstructor));
    }

    [Test]
    public void TestToGenericStaticConstructor()
        => Assert.That(() => StringFormatHelper.ToMethodSignature(StaticConstructor, methodGenericParameterCount: 1, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("A static constructor has no type parameters. (Parameter 'methodGenericParameterCount')"));

    [Test]
    public void TestToStaticConstructorWithParameters()
        => Assert.That(() => StringFormatHelper.ToMethodSignature(StaticConstructor, methodGenericParameterCount: 0, [IntType], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("A static constructor has no parameters. (Parameter 'parameters')"));

    [TestCase("op_Implicit", "Ns.Money", "System.Decimal", 0, ExpectedResult = "op_Implicit(Ns.Money)~System.Decimal")]
    [TestCase("op_Explicit", "System.Decimal", "Ns.Money", 0, ExpectedResult = "op_Explicit(System.Decimal)~Ns.Money")]
    [TestCase("op_CheckedExplicit", "Ns.Money", "System.Int32", 0, ExpectedResult = "op_CheckedExplicit(Ns.Money)~System.Int32")]
    [TestCase("op_Explicit", "System.Int32", "`0", 1, ExpectedResult = "op_Explicit(System.Int32)~`0")]
    [TestCase("op_Implicit", "`0", "System.Collections.Generic.List{`0}[]", 1, ExpectedResult = "op_Implicit(`0)~System.Collections.Generic.List{`0}[]")]
    public string TestToConversionOperator(string identifier, string parameter, string returnType, int declaringTypeGenericParameterCount)
        => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount: 0, [parameter], returnType, declaringTypeGenericParameterCount);

    [Test]
    public void TestToConversionOperatorFromTuple()
        => Assert.That(StringFormatHelper.ToMethodSignature(("op_Implicit", 0, [MoneyType], DecimalType), declaringTypeGenericParameterCount: 0),
                       Is.EqualTo("op_Implicit(Ns.Money)~System.Decimal"));

    [TestCase("op_Implicit")]
    [TestCase("op_Explicit")]
    [TestCase("op_CheckedExplicit")]
    public void TestToConversionOperatorWithoutReturnType(string identifier)
        => Assert.That(() => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount: 0, [MoneyType], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("A conversion operator has a return type. (Parameter 'returnType')"));

    [TestCase("not valid")]
    [TestCase("Decimal")]
    [TestCase("System.Decimal@")]
    [TestCase("System.String{}")]
    [TestCase("`0")]
    [TestCase("``0")]
    [TestCase("System.String[33]")]
    public void TestToConversionOperatorInvalidReturnType(string returnType)
        => Assert.That(() => StringFormatHelper.ToMethodSignature("op_Implicit", methodGenericParameterCount: 0, [MoneyType], returnType, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{returnType}' is not a valid parameter type, or is nested too deeply. (Parameter 'returnType')"));

    [TestCase("Parse")]
    [TestCase("op_Addition")]
    [TestCase("op_implicit")]
    [TestCase(Constructor)]
    [TestCase("System#IDisposable#Dispose")]
    [TestCase("Ns#IConv{T}#op_Implicit")]
    public void TestToReturnTypeForOtherMethod(string identifier)
        => Assert.That(() => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount: 0, [MoneyType], DecimalType, declaringTypeGenericParameterCount: 1),
                       Throws.ArgumentException.With.Message.EqualTo("Only a conversion operator has a return type. (Parameter 'returnType')"));

    [Test]
    public void TestToNullReturnType()
    {
        string NullReturnType = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature("op_Implicit", methodGenericParameterCount: 0, [MoneyType], NullReturnType, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("returnType"));
        Assert.That(() => StringFormatHelper.ToMethodSignature(("op_Implicit", 0, [MoneyType], NullReturnType), declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("returnType"));
    }

    [TestCase("System#IDisposable#Dispose", 0, new string[] { }, 0, ExpectedResult = "System#IDisposable#Dispose")]
    [TestCase("Ns#IGen#G", 1, new[] { "``0" }, 0, ExpectedResult = "Ns#IGen#G``1(``0)")]
    [TestCase("System#Collections#Generic#IComparer{System#Int32?}#Compare",
              0,
              new[] { "System.Nullable{System.Int32}", "System.Nullable{System.Int32}" },
              1,
              ExpectedResult = "System#Collections#Generic#IComparer{System#Int32?}#Compare(System.Nullable{System.Int32},System.Nullable{System.Int32})")]
    [TestCase("System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals",
              0,
              new[] { "System.Collections.Generic.List{`0}[0:,0:]" },
              1,
              ExpectedResult = "System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals(System.Collections.Generic.List{`0}[0:,0:])")]
    [TestCase("Ns#Host{System#String}#IInner{T}#Run", 0, new[] { "`0" }, 1, ExpectedResult = "Ns#Host{System#String}#IInner{T}#Run(`0)")]
    [TestCase("Ns#IConv{T}#op_Implicit", 0, new[] { "`0" }, 1, ExpectedResult = "Ns#IConv{T}#op_Implicit(`0)")]
    public string TestToExplicitImplementation(string identifier, int methodGenericParameterCount, string[] parameters, int declaringTypeGenericParameterCount)
        => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount, parameters, returnType: string.Empty, declaringTypeGenericParameterCount);

    [TestCase("IDisposable#Dispose")]
    [TestCase("System#IDisposable#")]
    [TestCase("#Dispose")]
    [TestCase("System#IEquatable{}#Equals")]
    [TestCase("System#IEquatable{`0}#Equals")]
    [TestCase("System#IDisposable[]#Dispose")]
    [TestCase("System#IDisposable?#Dispose")]
    [TestCase("System.IDisposable#Dispose")]
    [TestCase("System#IDisposable#1Dispose")]
    [TestCase("T#Dispose")]
    public void TestToInvalidExplicitImplementation(string identifier)
        => Assert.That(() => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount: 0, [], returnType: string.Empty, declaringTypeGenericParameterCount: 1),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'identifier')"));

    [TestCase("op_Implicit(Ns.Money)~System.Decimal", 0, "op_Implicit", MoneyType, DecimalType)]
    [TestCase("op_Explicit(System.Decimal)~Ns.Money", 0, "op_Explicit", DecimalType, MoneyType)]
    [TestCase("op_CheckedExplicit(Ns.Money)~System.Int32", 0, "op_CheckedExplicit", MoneyType, IntType)]
    [TestCase("op_Explicit(System.Int32)~`0", 1, "op_Explicit", IntType, DeclaringTypeParameter)]
    [TestCase("op_Implicit(`0)~System.Collections.Generic.List{`0}[]", 1, "op_Implicit", DeclaringTypeParameter, "System.Collections.Generic.List{`0}[]")]
    public void TestTryParseConversionOperator(string methodSignature,
                                               int declaringTypeGenericParameterCount,
                                               string identifier,
                                               string parameter,
                                               string returnType)
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature(methodSignature,
                                                                  declaringTypeGenericParameterCount,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.EqualTo(Sample.CreateList(parameter)));
        Assert.That(Parts.ReturnType, Is.EqualTo(returnType));
    }

    [TestCase(StaticConstructor, 0, StaticConstructor, 0, new string[] { })]
    [TestCase("Run``1(`0,`1,``0)", 2, "Run", 1, new[] { "`0", "`1", "``0" })]
    [TestCase("System#IDisposable#Dispose", 0, "System#IDisposable#Dispose", 0, new string[] { })]
    [TestCase("Ns#IGen#G``1(``0)", 0, "Ns#IGen#G", 1, new[] { "``0" })]
    [TestCase("System#Collections#Generic#IComparer{System#Int32?}#Compare(System.Nullable{System.Int32},System.Nullable{System.Int32})",
              1,
              "System#Collections#Generic#IComparer{System#Int32?}#Compare",
              0,
              new[] { "System.Nullable{System.Int32}", "System.Nullable{System.Int32}" })]
    [TestCase("System#Collections#Generic#IComparer{System#Collections#Generic#KeyValuePair{System#Int32,T}}#Compare(System.Collections.Generic.KeyValuePair{System.Int32,`0},System.Collections.Generic.KeyValuePair{System.Int32,`0})",
              1,
              "System#Collections#Generic#IComparer{System#Collections#Generic#KeyValuePair{System#Int32,T}}#Compare",
              0,
              new[] { "System.Collections.Generic.KeyValuePair{System.Int32,`0}", "System.Collections.Generic.KeyValuePair{System.Int32,`0}" })]
    [TestCase("System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals(System.Collections.Generic.List{`0}[0:,0:])",
              1,
              "System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals",
              0,
              new[] { "System.Collections.Generic.List{`0}[0:,0:]" })]
    [TestCase("Ns#Host{System#String}#IInner{T}#Run(`0)", 1, "Ns#Host{System#String}#IInner{T}#Run", 0, new[] { "`0" })]
    [TestCase("Ns#IConv{T}#op_Implicit(`0)", 1, "Ns#IConv{T}#op_Implicit", 0, new[] { "`0" })]
    public void TestTryParseNewForms(string methodSignature,
                                     int declaringTypeGenericParameterCount,
                                     string identifier,
                                     int methodGenericParameterCount,
                                     string[] parameters)
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature(methodSignature,
                                                                  declaringTypeGenericParameterCount,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
        Assert.That(Parts.MethodGenericParameterCount, Is.EqualTo(methodGenericParameterCount));
        Assert.That(Parts.Parameters, Is.EqualTo(parameters));
        Assert.That(Parts.ReturnType, Is.Empty);
    }

    [TestCase("Run``1(`0,`1,``0)", 2, ExpectedResult = true)]
    [TestCase("Run``1(`0,`1,``0)", 1, ExpectedResult = false)]
    [TestCase("op_Explicit(System.Int32)~`0", 1, ExpectedResult = true)]
    [TestCase("op_Explicit(System.Int32)~`0", 0, ExpectedResult = false)]
    [TestCase("op_Explicit(System.Int32)~`1", 1, ExpectedResult = false)]
    [TestCase("Ns#IConv{T}#op_Implicit(`0)", 0, ExpectedResult = false)]
    public bool TestTryParseNewFormsTypeParameters(string methodSignature, int declaringTypeGenericParameterCount)
        => StringFormatHelper.TryParseMethodSignature(methodSignature, declaringTypeGenericParameterCount, out _);

    [TestCase(StaticConstructor, 0)]
    [TestCase("op_Implicit(Ns.Money)~System.Decimal", 0)]
    [TestCase("op_Explicit(System.Decimal)~Ns.Money", 0)]
    [TestCase("op_CheckedExplicit(Ns.Money)~System.Int32", 0)]
    [TestCase("op_Implicit(`0)~System.Collections.Generic.List{`0}[]", 1)]
    [TestCase("Run``1(`0,`1,``0)", 2)]
    [TestCase("System#IDisposable#Dispose", 0)]
    [TestCase("Ns#IGen#G``1(``0)", 0)]
    [TestCase("System#Collections#Generic#IComparer{System#Int32?}#Compare(System.Nullable{System.Int32},System.Nullable{System.Int32})", 1)]
    [TestCase("System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals(System.Collections.Generic.List{`0}[0:,0:])", 1)]
    [TestCase("Ns#Host{System#String}#IInner{T}#Run(`0)", 1)]
    public void TestParseThenBuildNewForms(string methodSignature, int declaringTypeGenericParameterCount)
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature(methodSignature,
                                                                  declaringTypeGenericParameterCount,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToMethodSignature(Parts, declaringTypeGenericParameterCount);

        Assert.That(Result, Is.EqualTo(methodSignature));
    }

    [Test]
    public void TestBuildThenParseConversionOperator()
    {
        const string Identifier = "op_Implicit";

        string MethodSignature = StringFormatHelper.ToMethodSignature(Identifier, methodGenericParameterCount: 0, [MoneyType], DecimalType, declaringTypeGenericParameterCount: 0);

        bool IsValid = StringFormatHelper.TryParseMethodSignature(MethodSignature,
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(Identifier));
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.EqualTo(Sample.CreateList(MoneyType)));
        Assert.That(Parts.ReturnType, Is.EqualTo(DecimalType));
    }

    [TestCase("Clone", 0, new string[] { }, "", 0)]
    [TestCase("Insert", 0, new[] { IntType, DeclaringTypeParameter }, "", 1)]
    [TestCase("ConvertAll", 1, new[] { ConverterType }, "", 1)]
    [TestCase(Constructor, 0, new[] { IntType }, "", 0)]
    [TestCase(StaticConstructor, 0, new string[] { }, "", 0)]
    [TestCase("Fill", 0, new[] { RowType, GridParameter }, "", 0)]
    [TestCase("op_Implicit", 0, new[] { MoneyType }, DecimalType, 0)]
    [TestCase("System#IDisposable#Dispose", 0, new string[] { }, "", 0)]
    public void TestIsValidMethodSignature(string identifier, int methodGenericParameterCount, string[] parameters, string returnType, int declaringTypeGenericParameterCount)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidMethodSignature(identifier, methodGenericParameterCount, parameters, returnType, declaringTypeGenericParameterCount), Is.True);
        Assert.That(() => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount, parameters, returnType, declaringTypeGenericParameterCount), Throws.Nothing);
    }

    [TestCase("1x", 0, new string[] { }, "", 0, "'1x' is not a valid identifier. (Parameter 'identifier')")]
    [TestCase("M``1", 0, new string[] { }, "", 0, "'M``1' is not a valid identifier. (Parameter 'identifier')")]
    [TestCase("#Ctor", 0, new string[] { }, "", 0, "'#Ctor' is not a valid identifier. (Parameter 'identifier')")]
    [TestCase("", 0, new string[] { }, "", 0, "'' is not a valid identifier. (Parameter 'identifier')")]
    [TestCase("IDisposable#Dispose", 0, new string[] { }, "", 1, "'IDisposable#Dispose' is not a valid identifier. (Parameter 'identifier')")]
    [TestCase(Constructor, 1, new string[] { }, "", 0, "A constructor has no type parameters. (Parameter 'methodGenericParameterCount')")]
    [TestCase(StaticConstructor, 1, new string[] { }, "", 0, "A static constructor has no type parameters. (Parameter 'methodGenericParameterCount')")]
    [TestCase(StaticConstructor, 0, new[] { IntType }, "", 0, "A static constructor has no parameters. (Parameter 'parameters')")]
    [TestCase("Parse", 0, new[] { StringType, "`0" }, "", 0, "'System.String,`0' contains an invalid parameter. (Parameter 'parameters')")]
    [TestCase("Parse", 1, new[] { StringType, "not valid" }, "", 1, "'System.String,not valid' contains an invalid parameter. (Parameter 'parameters')")]
    [TestCase("Parse", 1, new[] { StringType, "System.String[33]" }, "", 1, "'System.String,System.String[33]' contains an invalid parameter. (Parameter 'parameters')")]
    [TestCase("op_Implicit", 0, new[] { MoneyType }, "", 0, "A conversion operator has a return type. (Parameter 'returnType')")]
    [TestCase("op_Implicit", 0, new[] { MoneyType }, "System.Decimal@", 0, "'System.Decimal@' is not a valid parameter type, or is nested too deeply. (Parameter 'returnType')")]
    [TestCase("op_Implicit", 0, new[] { MoneyType }, "`0", 0, "'`0' is not a valid parameter type, or is nested too deeply. (Parameter 'returnType')")]
    [TestCase("Parse", 0, new[] { MoneyType }, DecimalType, 1, "Only a conversion operator has a return type. (Parameter 'returnType')")]
    public void TestIsValidMethodSignatureInvalid(string identifier,
                                                  int methodGenericParameterCount,
                                                  string[] parameters,
                                                  string returnType,
                                                  int declaringTypeGenericParameterCount,
                                                  string expectedMessage)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidMethodSignature(identifier, methodGenericParameterCount, parameters, returnType, declaringTypeGenericParameterCount), Is.False);
        Assert.That(() => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount, parameters, returnType, declaringTypeGenericParameterCount), Throws.ArgumentException.With.Message.EqualTo(expectedMessage));
    }

    [Test]
    public void TestIsValidMethodSignatureNullParameter()
    {
        string NullString = Sample.CreateNull<string>();

        Assert.That(StringFormatHelper.IsValidMethodSignature("Parse", methodGenericParameterCount: 0, [StringType, NullString], returnType: string.Empty, declaringTypeGenericParameterCount: 0), Is.False);
    }

    [Test]
    public void TestIsValidMethodSignatureDefaultParameters()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidMethodSignature("Clone", methodGenericParameterCount: 0, default, returnType: string.Empty, declaringTypeGenericParameterCount: 0), Is.True);
        Assert.That(StringFormatHelper.IsValidMethodSignature("Clone", methodGenericParameterCount: 0, default(ImmutableArray<string>).AsSpan(), returnType: string.Empty, declaringTypeGenericParameterCount: 0), Is.True);
    }

    [Test]
    public void TestIsValidMethodSignatureNullArguments()
    {
        string NullString = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.IsValidMethodSignature(NullString, methodGenericParameterCount: 0, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.IsValidMethodSignature("Parse", methodGenericParameterCount: 0, [], NullString, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("returnType"));
    }

    [Test]
    public void TestIsValidMethodSignatureNullIdentifierCheckedFirst()
    {
        string NullIdentifier = Sample.CreateNull<string>();
        string NullReturnType = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.IsValidMethodSignature(NullIdentifier, methodGenericParameterCount: 0, [], NullReturnType, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.IsValidMethodSignature(NullIdentifier, Sample.NegativeCount, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.IsValidMethodSignature(NullIdentifier, methodGenericParameterCount: 0, [], returnType: string.Empty, Sample.NegativeCount),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [Test]
    public void TestIsValidMethodSignatureNegativeCounts()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.IsValidMethodSignature("Parse", Sample.NegativeCount, [], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("methodGenericParameterCount"));
        Assert.That(() => StringFormatHelper.IsValidMethodSignature("Parse", methodGenericParameterCount: 0, [], returnType: string.Empty, Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("declaringTypeGenericParameterCount"));
    }
}
