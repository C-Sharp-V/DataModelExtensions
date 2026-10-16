namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class PointerParameterTypeTest
{
    private const string ByteType = "System.Byte";

    [TestCase(ByteType, ExpectedResult = "System.Byte*")]
    [TestCase("System.Byte*", ExpectedResult = "System.Byte**")]
    [TestCase("System.Int32[]", ExpectedResult = "System.Int32[]*")]
    [TestCase("System.String", ExpectedResult = "System.String*")]
    [TestCase("`0", ExpectedResult = "`0*")]
    [TestCase("``0", ExpectedResult = "``0*")]
    public string TestTo(string elementType)
        => StringFormatHelper.ToPointerParameterType(elementType, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 1);

    [TestCase("not valid")]
    [TestCase("Byte")]
    [TestCase("System.Byte@")]
    [TestCase("System.Byte[0:]")]
    [TestCase("`1")]
    [TestCase("``1*")]
    [TestCase("")]
    public void TestToInvalidElementType(string elementType)
        => Assert.That(() => StringFormatHelper.ToPointerParameterType(elementType, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 1),
                       Throws.ArgumentException.With.Message.EqualTo($"'{elementType}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));

    [Test]
    public void TestToNull()
    {
        string NullElementType = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.ToPointerParameterType(NullElementType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("elementType"));
    }

    [Test]
    public void TestToNegativeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToPointerParameterType(ByteType, Sample.NegativeCount, methodGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.ToPointerParameterType(ByteType, declaringTypeGenericParameterCount: 0, Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("System.Byte*", ByteType)]
    [TestCase("System.Byte**", "System.Byte*")]
    [TestCase("System.Int32[]*", "System.Int32[]")]
    [TestCase("System.String*", "System.String")]
    [TestCase("`0*", "`0")]
    [TestCase("``0[0:,0:]*", "``0[0:,0:]")]
    [TestCase("System.Collections.Generic.List{System.Byte*}*", "System.Collections.Generic.List{System.Byte*}")]
    public void TestTryParse(string parameterType, string elementType)
    {
        bool IsValid = StringFormatHelper.TryParsePointerParameterType(parameterType,
                                                                       declaringTypeGenericParameterCount: 1,
                                                                       methodGenericParameterCount: 1,
                                                                       out string Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Result, Is.EqualTo(elementType));
    }

    [TestCase("")]
    [TestCase("*")]
    [TestCase("System.Byte")]
    [TestCase("System.Byte[]")]
    [TestCase("System.Byte*@")]
    [TestCase("System.Byte@*")]
    [TestCase("*System.Byte")]
    [TestCase("System.*Byte")]
    [TestCase("System.Byte *")]
    [TestCase("not valid*")]
    [TestCase("Byte*")]
    [TestCase("`1*")]
    [TestCase("``1*")]
    [TestCase("System.Byte[0:]*")]
    public void TestTryParseInvalid(string parameterType)
    {
        bool IsValid = StringFormatHelper.TryParsePointerParameterType(parameterType,
                                                                       declaringTypeGenericParameterCount: 1,
                                                                       methodGenericParameterCount: 1,
                                                                       out string Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Result, Is.Empty);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullParameterType = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParsePointerParameterType(NullParameterType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
    }

    [TestCase("System.Byte*")]
    [TestCase("not valid")]
    public void TestTryParseNegativeCount(string parameterType)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.TryParsePointerParameterType(parameterType, Sample.NegativeCount, methodGenericParameterCount: 0, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.TryParsePointerParameterType(parameterType, declaringTypeGenericParameterCount: 0, Sample.NegativeCount, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase(ByteType)]
    [TestCase("`0[]")]
    public void TestBuildThenParse(string elementType)
    {
        string ParameterType = StringFormatHelper.ToPointerParameterType(elementType, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0);

        bool IsValid = StringFormatHelper.TryParsePointerParameterType(ParameterType, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0, out string Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Result, Is.EqualTo(elementType));
    }

    [TestCase("System.Byte*")]
    [TestCase("`0[]**")]
    public void TestParseThenBuild(string parameterType)
    {
        bool IsValid = StringFormatHelper.TryParsePointerParameterType(parameterType, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0, out string ElementType);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToPointerParameterType(ElementType, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(parameterType));
    }
}
