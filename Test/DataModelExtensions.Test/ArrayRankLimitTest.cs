namespace CSharpV.Models.Test;

using System;
using System.Linq;
using NUnit.Framework;

[TestFixture]
internal class ArrayRankLimitTest
{
    private const int MaxRank = 32;
    private const string IntType = "System.Int32";
    private static readonly string ArrayAtLimit = CreateArrayType(MaxRank);
    private static readonly string ArrayOverLimit = CreateArrayType(MaxRank + 1);

    [Test]
    public void TestTryParseArrayParameterTypeAtLimit()
    {
        bool IsValid = StringFormatHelper.TryParseArrayParameterType(ArrayAtLimit,
                                                                     declaringTypeGenericParameterCount: 0,
                                                                     methodGenericParameterCount: 0,
                                                                     out (string ElementType, int Rank) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.ElementType, Is.EqualTo(IntType));
        Assert.That(Parts.Rank, Is.EqualTo(MaxRank));
    }

    [Test]
    public void TestTryParseArrayParameterTypeOverLimit()
    {
        bool IsValid = StringFormatHelper.TryParseArrayParameterType(ArrayOverLimit,
                                                                     declaringTypeGenericParameterCount: 0,
                                                                     methodGenericParameterCount: 0,
                                                                     out (string ElementType, int Rank) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.ElementType, Is.Empty);
        Assert.That(Parts.Rank, Is.Zero);
    }

    [Test]
    public void TestToArrayParameterTypeAtLimit()
    {
        string Result = StringFormatHelper.ToArrayParameterType(IntType, MaxRank, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(ArrayAtLimit));
    }

    [TestCase(MaxRank + 1)]
    [TestCase(int.MaxValue)]
    public void TestToArrayParameterTypeOverLimit(int rank)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToArrayParameterType(IntType, rank, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("rank"));
        Assert.That(() => StringFormatHelper.ToArrayParameterType((IntType, rank), declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.TypeOf<ArgumentOutOfRangeException>().With.Property(nameof(ArgumentOutOfRangeException.ParamName)).EqualTo("rank"));
    }

    [Test]
    public void TestTryParseContainingArrayAtLimit()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.TryParseParameterType($"System.Collections.Generic.List{{{ArrayAtLimit}}}", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.True);
        Assert.That(StringFormatHelper.TryParseArrayParameterType($"{ArrayAtLimit}[]", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.True);
        Assert.That(StringFormatHelper.TryParsePointerParameterType($"{ArrayAtLimit}*", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.True);
        Assert.That(StringFormatHelper.TryParseParameter($"{ArrayAtLimit}@", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.True);
        Assert.That(StringFormatHelper.TryParseMethodSignature($"Fill({ArrayAtLimit})", declaringTypeGenericParameterCount: 0, out _), Is.True);
        Assert.That(StringFormatHelper.TryParseFullMemberSignature($"System.Array.Fill({ArrayAtLimit})", out _), Is.True);
    }

    [Test]
    public void TestTryParseContainingArrayOverLimit()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.TryParseParameterType($"System.Collections.Generic.List{{{ArrayOverLimit}}}", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.False);
        Assert.That(StringFormatHelper.TryParseArrayParameterType($"{ArrayOverLimit}[]", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.False);
        Assert.That(StringFormatHelper.TryParsePointerParameterType($"{ArrayOverLimit}*", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.False);
        Assert.That(StringFormatHelper.TryParseParameter($"{ArrayOverLimit}@", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.False);
        Assert.That(StringFormatHelper.TryParseMethodSignature($"Fill({ArrayOverLimit})", declaringTypeGenericParameterCount: 0, out _), Is.False);
        Assert.That(StringFormatHelper.TryParseFullMemberSignature($"System.Array.Fill({ArrayOverLimit})", out _), Is.False);
        Assert.That(StringFormatHelper.TryParsePropertySignature($"Item({ArrayOverLimit})", declaringTypeGenericParameterCount: 0, out _), Is.False);
        Assert.That(StringFormatHelper.TryParseFullMemberSignature($"System.Array.Item({ArrayOverLimit})", out _), Is.False);
    }

    [Test]
    public void TestToContainingArrayOverLimit()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToParameterType(Sample.GenericNamespace, [new ParameterTypeSegment("List", [ArrayOverLimit])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Throws.ArgumentException.With.Message.EqualTo($"'{ArrayOverLimit}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));
        Assert.That(() => StringFormatHelper.ToArrayParameterType(ArrayOverLimit, rank: 1, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Throws.ArgumentException.With.Message.EqualTo($"'{ArrayOverLimit}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));
        Assert.That(() => StringFormatHelper.ToPointerParameterType(ArrayOverLimit, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Throws.ArgumentException.With.Message.EqualTo($"'{ArrayOverLimit}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));
        Assert.That(() => StringFormatHelper.ToParameter(ArrayOverLimit, isByReference: true, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Throws.ArgumentException.With.Message.EqualTo($"'{ArrayOverLimit}' is not a valid parameter type. (Parameter 'parameterType')"));
        Assert.That(() => StringFormatHelper.ToMethodSignature("Fill", methodGenericParameterCount: 0, [ArrayOverLimit], returnType: string.Empty, declaringTypeGenericParameterCount: 0), Throws.ArgumentException.With.Message.EqualTo($"'{ArrayOverLimit}' contains an invalid parameter. (Parameter 'parameters')"));
        Assert.That(() => StringFormatHelper.ToPropertySignature("Item", [ArrayOverLimit], declaringTypeGenericParameterCount: 0), Throws.ArgumentException.With.Message.EqualTo($"'{ArrayOverLimit}' contains an invalid parameter. (Parameter 'parameters')"));
    }

    [Test]
    public void TestExtensionsOverLimit()
    {
        MethodContract Contract = Sample.CreateMethodContract($"Fill({ArrayOverLimit})");
        PropertyContract Property = Sample.CreatePropertyContract($"Item({ArrayOverLimit})");
        FullMemberName Name = Sample.CreateFullMemberName($"Fill({ArrayOverLimit})");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Contract.IsSignatureValid, Is.False);
        Assert.That(Contract.IsValid, Is.False);
        Assert.That(Property.IsSignatureValid, Is.False);
        Assert.That(Property.IsValid, Is.False);
        Assert.That(Name.IsSignatureValid, Is.False);
        Assert.That(Name.IsValid, Is.False);
    }

    [Test]
    public void TestExtensionsAtLimit()
    {
        MethodContract Contract = Sample.CreateMethodContract($"Fill({ArrayAtLimit})");
        PropertyContract Property = Sample.CreatePropertyContract($"Item({ArrayAtLimit})");
        FullMemberName Name = Sample.CreateFullMemberName($"Fill({ArrayAtLimit})");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Contract.IsSignatureValid, Is.True);
        Assert.That(Contract.IsValid, Is.True);
        Assert.That(Property.IsSignatureValid, Is.True);
        Assert.That(Property.IsValid, Is.True);
        Assert.That(Name.IsSignatureValid, Is.True);
        Assert.That(Name.IsValid, Is.True);
    }

    [Test]
    public void TestInterfaceNameAtLimit()
    {
        string InterfaceName = $"System#IEquatable{{{CreateInterfaceArrayType(MaxRank)}}}";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidInterfaceName(InterfaceName), Is.True);
        Assert.That(StringFormatHelper.TryParseExplicitImplementationName($"{InterfaceName}#Equals", out _), Is.True);
        Assert.That(StringFormatHelper.TryParseMethodSignature($"{InterfaceName}#Equals({ArrayAtLimit})", declaringTypeGenericParameterCount: 0, out _), Is.True);
    }

    [Test]
    public void TestInterfaceNameOverLimit()
    {
        string InterfaceName = $"System#IEquatable{{{CreateInterfaceArrayType(MaxRank + 1)}}}";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidInterfaceName(InterfaceName), Is.False);
        Assert.That(StringFormatHelper.TryParseExplicitImplementationName($"{InterfaceName}#Equals", out _), Is.False);
        Assert.That(StringFormatHelper.TryParseMethodSignature($"{InterfaceName}#Equals({ArrayAtLimit})", declaringTypeGenericParameterCount: 0, out _), Is.False);
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName(InterfaceName, "Equals"), Throws.ArgumentException.With.Message.EqualTo($"'{InterfaceName}' is not a valid interface name, or is nested too deeply. (Parameter 'interfaceName')"));
    }

    [Test]
    public void TestReturnTypeAtLimit()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.TryParseMethodSignature($"op_Implicit(System.Int32)~{ArrayAtLimit}", declaringTypeGenericParameterCount: 0, out _), Is.True);
        Assert.That(StringFormatHelper.ToMethodSignature("op_Implicit", methodGenericParameterCount: 0, [IntType], ArrayAtLimit, declaringTypeGenericParameterCount: 0),
                    Is.EqualTo($"op_Implicit(System.Int32)~{ArrayAtLimit}"));
    }

    [Test]
    public void TestReturnTypeOverLimit()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.TryParseMethodSignature($"op_Implicit(System.Int32)~{ArrayOverLimit}", declaringTypeGenericParameterCount: 0, out _), Is.False);
        Assert.That(() => StringFormatHelper.ToMethodSignature("op_Implicit", methodGenericParameterCount: 0, [IntType], ArrayOverLimit, declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{ArrayOverLimit}' is not a valid parameter type, or is nested too deeply. (Parameter 'returnType')"));
    }

    [Test]
    public void TestNestedTypeArgumentOverLimit()
    {
        string ParameterType = $"Ns.Outer{{{IntType}}}.Inner{{{ArrayOverLimit}}}";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.TryParseParameterType(ParameterType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.False);
        Assert.That(() => StringFormatHelper.ToParameterType("Ns", [new ParameterTypeSegment("Outer", [IntType]), new ParameterTypeSegment("Inner", [ArrayOverLimit])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{ArrayOverLimit}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));
    }

    private static string CreateArrayType(int rank)
        => $"{IntType}[{string.Join(',', Enumerable.Repeat("0:", rank))}]";

    private static string CreateInterfaceArrayType(int rank)
        => $"System#Int32[{new string(',', rank - 1)}]";
}
