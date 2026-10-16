namespace CSharpV.Models.Test;

using System;
using System.Collections.Generic;
using NUnit.Framework;

[TestFixture]
internal class MethodSignatureTest
{
    private const string Constructor = "#ctor";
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

        string Result = StringFormatHelper.ToMethodSignature(Identifier, methodGenericParameterCount: 0, [], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(Identifier));
    }

    [Test]
    public void TestToOneParameter()
    {
        string Result = StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 0, [StringType], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("Parse(System.String)"));
    }

    [Test]
    public void TestToSeveralParameters()
    {
        string Result = StringFormatHelper.ToMethodSignature("Insert", methodGenericParameterCount: 0, [IntType, DeclaringTypeParameter], declaringTypeGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo("Insert(System.Int32,`0)"));
    }

    [Test]
    public void TestToGenericMethodNoParameter()
    {
        string Result = StringFormatHelper.ToMethodSignature("Create", methodGenericParameterCount: 2, [], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("Create``2"));
    }

    [Test]
    public void TestToGenericMethod()
    {
        string Result = StringFormatHelper.ToMethodSignature("ConvertAll", methodGenericParameterCount: 1, [ConverterType], declaringTypeGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo("ConvertAll``1(System.Converter{`0,``0})"));
    }

    [Test]
    public void TestToConstructorNoParameter()
    {
        string Result = StringFormatHelper.ToMethodSignature(Constructor, methodGenericParameterCount: 0, [], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(Constructor));
    }

    [Test]
    public void TestToConstructor()
    {
        string Result = StringFormatHelper.ToMethodSignature(Constructor, methodGenericParameterCount: 0, [IntType], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("#ctor(System.Int32)"));
    }

    [Test]
    public void TestToFromTuple()
    {
        string Result = StringFormatHelper.ToMethodSignature(("ConvertAll", 1, [ConverterType]), declaringTypeGenericParameterCount: 1);

        Assert.That(Result, Is.EqualTo("ConvertAll``1(System.Converter{`0,``0})"));
    }

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a b")]
    [TestCase("@class")]
    [TestCase("M``1")]
    [TestCase("M(")]
    [TestCase("#cctor")]
    [TestCase("#Ctor")]
    public void TestToInvalidIdentifier(string identifier)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature(identifier, methodGenericParameterCount: 0, [], declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'identifier')"));
        Assert.That(() => StringFormatHelper.ToMethodSignature((identifier, 0, []), declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'identifier')"));
    }

    [Test]
    public void TestToEmptyIdentifier()
        => Assert.That(() => StringFormatHelper.ToMethodSignature(string.Empty, methodGenericParameterCount: 0, [], declaringTypeGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToNullIdentifier()
    {
        string NullIdentifier = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature(NullIdentifier, methodGenericParameterCount: 0, [], declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToMethodSignature((NullIdentifier, 0, []), declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [Test]
    public void TestToNegativeMethodCount()
        => Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", Sample.NegativeCount, [], declaringTypeGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentOutOfRangeException>());

    [Test]
    public void TestToNegativeDeclaringTypeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 0, [], Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.ToMethodSignature(("Parse", 0, []), Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [Test]
    public void TestToNullParameters()
    {
        IEnumerable<string> NullCollection = Sample.CreateNull<IEnumerable<string>>();

        Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 0, NullCollection, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameters"));
    }

    [Test]
    public void TestToFromTupleNullParameters()
    {
        IEnumerable<string> NullCollection = Sample.CreateNull<IEnumerable<string>>();

        Assert.That(() => StringFormatHelper.ToMethodSignature(("Parse", 0, NullCollection), declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameters"));
    }

    [Test]
    public void TestToNullParameter()
    {
        string NullString = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 0, [StringType, NullString], declaringTypeGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public void TestToGenericConstructor()
        => Assert.That(() => StringFormatHelper.ToMethodSignature(Constructor, methodGenericParameterCount: 1, [], declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo("A constructor has no type parameters. (Parameter 'methodGenericParameterCount')"));

    [TestCase("`0", 1, 0)]
    [TestCase("``0", 0, 1)]
    [TestCase("System.Collections.Generic.List{`0}", 1, 0)]
    [TestCase("System.Collections.Generic.List{``0}", 0, 1)]
    public void TestToInvalidParameter(string parameter, int methodGenericParameterCount, int declaringTypeGenericParameterCount)
        => Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount, [StringType, parameter], declaringTypeGenericParameterCount),
                       Throws.TypeOf<ArgumentException>());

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
        => Assert.That(() => StringFormatHelper.ToMethodSignature("Parse", methodGenericParameterCount: 1, [StringType, parameter], declaringTypeGenericParameterCount: 1),
                       Throws.ArgumentException.With.Message.EqualTo($"'System.String,{parameter}' contains an invalid parameter. (Parameter 'parameters')"));

    [Test]
    public void TestTryParseNoParameter()
    {
        const string Identifier = "Clone";

        bool IsValid = StringFormatHelper.TryParseMethodSignature(Identifier,
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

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
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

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
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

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
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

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
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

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
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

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
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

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
    [TestCase("#cctor")]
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
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.Empty);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseMethodSignature(string.Empty,
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.MethodGenericParameterCount, Is.Zero);
        Assert.That(Parts.Parameters, Is.Empty);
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
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);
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
        string MethodSignature = StringFormatHelper.ToMethodSignature(Identifier, MethodCount, Parameters, DeclaringTypeCount);

        bool IsValid = StringFormatHelper.TryParseMethodSignature(MethodSignature,
                                                                  DeclaringTypeCount,
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.Identifier, Is.EqualTo(Identifier));
        Assert.That(Parts.MethodGenericParameterCount, Is.EqualTo(MethodCount));
        Assert.That(Parts.Parameters, Is.EqualTo(Parameters));
    }

    [Test]
    public void TestToSuffixedParameters()
    {
        string Result = StringFormatHelper.ToMethodSignature("Fill", methodGenericParameterCount: 0, [RowType, GridParameter], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(FillSignature));
    }

    [Test]
    public void TestTryParseSuffixedParameters()
    {
        string[] Expected = [RowType, GridParameter];

        bool IsValid = StringFormatHelper.TryParseMethodSignature(FillSignature,
                                                                  declaringTypeGenericParameterCount: 0,
                                                                  out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) Parts);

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
}
