namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class ArrayParameterTypeTest
{
    private const string IntType = "System.Int32";

    [TestCase(IntType, 1, ExpectedResult = "System.Int32[]")]
    [TestCase(IntType, 2, ExpectedResult = "System.Int32[0:,0:]")]
    [TestCase(IntType, 3, ExpectedResult = "System.Int32[0:,0:,0:]")]
    [TestCase("System.Int32[0:,0:]", 1, ExpectedResult = "System.Int32[0:,0:][]")]
    [TestCase("System.Int32*", 1, ExpectedResult = "System.Int32*[]")]
    [TestCase("`0", 1, ExpectedResult = "`0[]")]
    [TestCase("``0", 2, ExpectedResult = "``0[0:,0:]")]
    [TestCase("System.Collections.Generic.List{`0[]}", 1, ExpectedResult = "System.Collections.Generic.List{`0[]}[]")]
    public string TestTo(string elementType, int rank)
        => StringFormatHelper.ToArrayParameterType(elementType, rank, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 1);

    [Test]
    public void TestToFromTuple()
    {
        string Result = StringFormatHelper.ToArrayParameterType((IntType, 2), declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo("System.Int32[0:,0:]"));
    }

    [TestCase("not valid")]
    [TestCase("String")]
    [TestCase("System.String@")]
    [TestCase("System.String[0:]")]
    [TestCase("`1")]
    [TestCase("``1[]")]
    [TestCase("")]
    public void TestToInvalidElementType(string elementType)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToArrayParameterType(elementType, rank: 1, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 1),
                    Throws.ArgumentException.With.Message.EqualTo($"'{elementType}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));
        Assert.That(() => StringFormatHelper.ToArrayParameterType((elementType, 1), declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 1),
                    Throws.ArgumentException.With.Message.EqualTo($"'{elementType}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));
    }

    [Test]
    public void TestToNull()
    {
        string NullElementType = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToArrayParameterType(NullElementType, rank: 1, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("elementType"));
        Assert.That(() => StringFormatHelper.ToArrayParameterType((NullElementType, 1), declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("elementType"));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(int.MinValue)]
    public void TestToRankTooLow(int rank)
        => Assert.That(() => StringFormatHelper.ToArrayParameterType(IntType, rank, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("rank"));

    [Test]
    public void TestToNegativeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToArrayParameterType(IntType, rank: 1, Sample.NegativeCount, methodGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.ToArrayParameterType(IntType, rank: 1, declaringTypeGenericParameterCount: 0, Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("System.Int32[]", IntType, 1)]
    [TestCase("System.Int32[0:,0:]", IntType, 2)]
    [TestCase("System.Int32[0:,0:,0:]", IntType, 3)]
    [TestCase("System.Int32[0:,0:][]", "System.Int32[0:,0:]", 1)]
    [TestCase("System.Int32[][0:,0:]", "System.Int32[]", 2)]
    [TestCase("System.Int32*[]", "System.Int32*", 1)]
    [TestCase("`0[]", "`0", 1)]
    [TestCase("``0[0:,0:]", "``0", 2)]
    [TestCase("System.Collections.Generic.List{`0[0:,0:]}[]", "System.Collections.Generic.List{`0[0:,0:]}", 1)]
    [TestCase("System.Collections.Generic.Dictionary{`0[],``0[0:,0:]}[0:,0:]", "System.Collections.Generic.Dictionary{`0[],``0[0:,0:]}", 2)]
    public void TestTryParse(string parameterType, string elementType, int rank)
    {
        bool IsValid = StringFormatHelper.TryParseArrayParameterType(parameterType,
                                                                     declaringTypeGenericParameterCount: 1,
                                                                     methodGenericParameterCount: 1,
                                                                     out (string ElementType, int Rank) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.ElementType, Is.EqualTo(elementType));
        Assert.That(Parts.Rank, Is.EqualTo(rank));
    }

    [TestCase("")]
    [TestCase("[]")]
    [TestCase("]")]
    [TestCase("System.Int32")]
    [TestCase("System.Int32*")]
    [TestCase("System.Int32[]@")]
    [TestCase("System.Int32]")]
    [TestCase("System.Int32[")]
    [TestCase("System.Int32[[]")]
    [TestCase("System.Int32[]]")]
    [TestCase("System.Int32[0:]")]
    [TestCase("System.Int32[0]")]
    [TestCase("System.Int32[,]")]
    [TestCase("System.Int32[0:,]")]
    [TestCase("System.Int32[,0:]")]
    [TestCase("System.Int32[0:,0]")]
    [TestCase("System.Int32[0:,1:]")]
    [TestCase("System.Int32[0:,0:,]")]
    [TestCase("System.Int32[0:, 0:]")]
    [TestCase("System.Int32[ ]")]
    [TestCase("System.Int32 []")]
    [TestCase("System.Int32[1:5]")]
    [TestCase("System.Int32[0:5]")]
    [TestCase("System.Int32[0:;0:]")]
    [TestCase("System.Int32[]x[]")]
    [TestCase("not valid[]")]
    [TestCase("String[]")]
    [TestCase("`1[]")]
    [TestCase("``1[]")]
    [TestCase("System.String@[]")]
    [TestCase("System.Collections.Generic.List{System.Int32[0:]}[]")]
    [TestCase("System.Collections.Generic.List{System.Int32}[]{System.Int32}")]
    public void TestTryParseInvalid(string parameterType)
    {
        bool IsValid = StringFormatHelper.TryParseArrayParameterType(parameterType,
                                                                     declaringTypeGenericParameterCount: 1,
                                                                     methodGenericParameterCount: 1,
                                                                     out (string ElementType, int Rank) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.ElementType, Is.Empty);
        Assert.That(Parts.Rank, Is.Zero);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullParameterType = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseArrayParameterType(NullParameterType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
    }

    [TestCase("System.Int32[]")]
    [TestCase("not valid")]
    public void TestTryParseNegativeCount(string parameterType)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.TryParseArrayParameterType(parameterType, Sample.NegativeCount, methodGenericParameterCount: 0, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.TryParseArrayParameterType(parameterType, declaringTypeGenericParameterCount: 0, Sample.NegativeCount, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase(IntType, 1)]
    [TestCase("`0*", 2)]
    [TestCase("System.Int32[0:,0:]", 3)]
    public void TestBuildThenParse(string elementType, int rank)
    {
        string ParameterType = StringFormatHelper.ToArrayParameterType((elementType, rank), declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0);

        bool IsValid = StringFormatHelper.TryParseArrayParameterType(ParameterType,
                                                                     declaringTypeGenericParameterCount: 1,
                                                                     methodGenericParameterCount: 0,
                                                                     out (string ElementType, int Rank) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.ElementType, Is.EqualTo(elementType));
        Assert.That(Parts.Rank, Is.EqualTo(rank));
    }

    [TestCase("System.Int32[]")]
    [TestCase("`0*[0:,0:]")]
    [TestCase("System.Int32[0:,0:][0:,0:,0:]")]
    public void TestParseThenBuild(string parameterType)
    {
        bool IsValid = StringFormatHelper.TryParseArrayParameterType(parameterType,
                                                                     declaringTypeGenericParameterCount: 1,
                                                                     methodGenericParameterCount: 0,
                                                                     out (string ElementType, int Rank) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToArrayParameterType(Parts, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(parameterType));
    }
}
