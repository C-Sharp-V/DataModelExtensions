namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class ParameterTest
{
    [TestCase("System.String", false, ExpectedResult = "System.String")]
    [TestCase("System.String", true, ExpectedResult = "System.String@")]
    [TestCase("System.Int32[]", true, ExpectedResult = "System.Int32[]@")]
    [TestCase("System.Double[0:,0:]", false, ExpectedResult = "System.Double[0:,0:]")]
    [TestCase("System.Byte*", true, ExpectedResult = "System.Byte*@")]
    [TestCase("`0", true, ExpectedResult = "`0@")]
    [TestCase("``0[]", true, ExpectedResult = "``0[]@")]
    [TestCase("System.Collections.Generic.List{`0[]}", true, ExpectedResult = "System.Collections.Generic.List{`0[]}@")]
    public string TestTo(string parameterType, bool isByReference)
        => StringFormatHelper.ToParameter(parameterType, isByReference, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 1);

    [TestCase("System.Int32[]", true, ExpectedResult = "System.Int32[]@")]
    [TestCase("System.Int32[]", false, ExpectedResult = "System.Int32[]")]
    public string TestToFromTuple(string parameterType, bool isByReference)
        => StringFormatHelper.ToParameter((parameterType, isByReference), declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0);

    [TestCase("not valid")]
    [TestCase("String")]
    [TestCase("System.String@")]
    [TestCase("System.String[0:]")]
    [TestCase("`0")]
    [TestCase("``0[]")]
    [TestCase("")]
    public void TestToInvalid(string parameterType)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameter(parameterType, isByReference: true, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{parameterType}' is not a valid parameter type. (Parameter 'parameterType')"));
        Assert.That(() => StringFormatHelper.ToParameter((parameterType, false), declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{parameterType}' is not a valid parameter type. (Parameter 'parameterType')"));
    }

    [Test]
    public void TestToNull()
    {
        string NullParameterType = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameter(NullParameterType, isByReference: false, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
        Assert.That(() => StringFormatHelper.ToParameter((NullParameterType, true), declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
    }

    [Test]
    public void TestToNullCheckedFirst()
    {
        string NullParameterType = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameter(NullParameterType, isByReference: false, Sample.NegativeCount, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
        Assert.That(() => StringFormatHelper.ToParameter(NullParameterType, isByReference: false, declaringTypeGenericParameterCount: 0, Sample.NegativeCount),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
        Assert.That(() => StringFormatHelper.ToParameter((NullParameterType, true), Sample.NegativeCount, methodGenericParameterCount: 0),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameterType"));
    }

    [Test]
    public void TestToNegativeCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameter(Sample.TypeSignature, isByReference: false, Sample.NegativeCount, methodGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.ToParameter(Sample.TypeSignature, isByReference: false, declaringTypeGenericParameterCount: 0, Sample.NegativeCount),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("System.String", "System.String", false)]
    [TestCase("System.String@", "System.String", true)]
    [TestCase("System.Int32[]@", "System.Int32[]", true)]
    [TestCase("System.Int32[]", "System.Int32[]", false)]
    [TestCase("System.Double[0:,0:]@", "System.Double[0:,0:]", true)]
    [TestCase("System.Byte*@", "System.Byte*", true)]
    [TestCase("`0@", "`0", true)]
    [TestCase("``0*[]@", "``0*[]", true)]
    public void TestTryParse(string parameter, string parameterType, bool isByReference)
    {
        bool IsValid = StringFormatHelper.TryParseParameter(parameter,
                                                            declaringTypeGenericParameterCount: 1,
                                                            methodGenericParameterCount: 1,
                                                            out (string ParameterType, bool IsByReference) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.ParameterType, Is.EqualTo(parameterType));
        Assert.That(Parts.IsByReference, Is.EqualTo(isByReference));
    }

    [TestCase("")]
    [TestCase("@")]
    [TestCase("not valid")]
    [TestCase("not valid@")]
    [TestCase("System.String@@")]
    [TestCase("System.String@[]")]
    [TestCase("System.String@*")]
    [TestCase("@System.String")]
    [TestCase("System.@String")]
    [TestCase("System.String @")]
    [TestCase("System.Collections.Generic.List{System.String@}")]
    [TestCase("System.Collections.Generic.List{System.String@}@")]
    [TestCase("`1@")]
    [TestCase("``1@")]
    public void TestTryParseInvalid(string parameter)
    {
        bool IsValid = StringFormatHelper.TryParseParameter(parameter,
                                                            declaringTypeGenericParameterCount: 1,
                                                            methodGenericParameterCount: 1,
                                                            out (string ParameterType, bool IsByReference) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.ParameterType, Is.Empty);
        Assert.That(Parts.IsByReference, Is.False);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullParameter = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseParameter(NullParameter, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("parameter"));
    }

    [TestCase("System.String@")]
    [TestCase("not valid")]
    public void TestTryParseNegativeCount(string parameter)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.TryParseParameter(parameter, Sample.NegativeCount, methodGenericParameterCount: 0, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
        Assert.That(() => StringFormatHelper.TryParseParameter(parameter, declaringTypeGenericParameterCount: 0, Sample.NegativeCount, out _),
                    Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("System.Int32[0:,0:][]", true)]
    [TestCase("`0*", false)]
    public void TestBuildThenParse(string parameterType, bool isByReference)
    {
        string Parameter = StringFormatHelper.ToParameter((parameterType, isByReference), declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0);

        bool IsValid = StringFormatHelper.TryParseParameter(Parameter,
                                                            declaringTypeGenericParameterCount: 1,
                                                            methodGenericParameterCount: 0,
                                                            out (string ParameterType, bool IsByReference) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.ParameterType, Is.EqualTo(parameterType));
        Assert.That(Parts.IsByReference, Is.EqualTo(isByReference));
    }

    [TestCase("System.Int32[0:,0:][]@")]
    [TestCase("`0*")]
    public void TestParseThenBuild(string parameter)
    {
        bool IsValid = StringFormatHelper.TryParseParameter(parameter,
                                                            declaringTypeGenericParameterCount: 1,
                                                            methodGenericParameterCount: 0,
                                                            out (string ParameterType, bool IsByReference) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToParameter(Parts, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(parameter));
    }
}
