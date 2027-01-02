namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using NUnit.Framework;

[TestFixture]
internal class NestingDepthTest
{
    private const int LowMaxNestingDepth = 2;
    private const string ListIdentifier = "List";
    private const string MethodIdentifier = "Parse";
    private const string Depth0 = "System.String";
    private const string Depth1 = $"System.Collections.Generic.List{{{Depth0}}}";
    private const string Depth2 = $"System.Collections.Generic.List{{{Depth1}}}";
    private const string Depth3 = $"System.Collections.Generic.List{{{Depth2}}}";
    private const string Depth4 = $"System.Collections.Generic.List{{{Depth3}}}";
    private const string TypeParameterDepth2 = "System.Collections.Generic.List{System.Collections.Generic.List{`0}}";
    private const string TypeParameterDepth3 = $"System.Collections.Generic.List{{{TypeParameterDepth2}}}";
    private const string WideDepth2 = $"System.Tuple{{{Depth1},{Depth0},{Depth1}}}";
    private const string WideDepth3First = $"System.Tuple{{{Depth2},{Depth0}}}";
    private const string WideDepth3Last = $"System.Tuple{{{Depth0},{Depth2}}}";
    private const string ArrayDepth1 = "System.Int32[]";
    private const string ArrayDepth2 = $"{ArrayDepth1}[0:,0:]";
    private const string ArrayDepth3 = $"{ArrayDepth2}[]";
    private const string SignatureAtLimit = $"Parse({Depth2})";
    private const string SignatureOverLimit = $"Parse({Depth3})";
    private const string FullSignaturePrefix = $"{Sample.Namespace}.{Sample.TypeName}.";
    private const string FullSignatureAtLimit = $"{FullSignaturePrefix}{SignatureAtLimit}";
    private const string FullSignatureOverLimit = $"{FullSignaturePrefix}{SignatureOverLimit}";

    private int SavedMaxNestingDepth;

    [SetUp]
    public void SetUp()
    {
        SavedMaxNestingDepth = StringFormatHelper.MaxNestingDepth;
        StringFormatHelper.MaxNestingDepth = LowMaxNestingDepth;
    }

    [TearDown]
    public void TearDown()
        => StringFormatHelper.MaxNestingDepth = SavedMaxNestingDepth;

    [TestCase(Depth0, ExpectedResult = true)]
    [TestCase(Depth1, ExpectedResult = true)]
    [TestCase(Depth2, ExpectedResult = true)]
    [TestCase(TypeParameterDepth2, ExpectedResult = true)]
    [TestCase(WideDepth2, ExpectedResult = true)]
    [TestCase(Depth3, ExpectedResult = false)]
    [TestCase(Depth4, ExpectedResult = false)]
    [TestCase(TypeParameterDepth3, ExpectedResult = false)]
    [TestCase(WideDepth3First, ExpectedResult = false)]
    [TestCase(WideDepth3Last, ExpectedResult = false)]
    public bool TestTryParseParameterType(string parameterType)
        => StringFormatHelper.TryParseParameterType(parameterType, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0, out _);

    [TestCase(ArrayDepth1, ExpectedResult = true)]
    [TestCase(ArrayDepth2, ExpectedResult = true)]
    [TestCase("System.Int32[0:,0:,0:][0:,0:]", ExpectedResult = true)]
    [TestCase("System.Int32**", ExpectedResult = true)]
    [TestCase("System.Int32*[]", ExpectedResult = true)]
    [TestCase("`0[][]", ExpectedResult = true)]
    [TestCase($"System.Collections.Generic.List{{{ArrayDepth1}}}", ExpectedResult = true)]
    [TestCase($"{Depth1}[]", ExpectedResult = true)]
    [TestCase(ArrayDepth3, ExpectedResult = false)]
    [TestCase("System.Int32***", ExpectedResult = false)]
    [TestCase("System.Int32*[]*", ExpectedResult = false)]
    [TestCase($"System.Collections.Generic.List{{{ArrayDepth2}}}", ExpectedResult = false)]
    [TestCase($"System.Collections.Generic.List{{{ArrayDepth1}}}[]", ExpectedResult = false)]
    [TestCase($"{Depth2}[]", ExpectedResult = false)]
    [TestCase($"{Depth1}[]*", ExpectedResult = false)]
    public bool TestTryParseSuffixedParameter(string parameterType)
        => StringFormatHelper.TryParseParameter(parameterType, declaringTypeGenericParameterCount: 1, methodGenericParameterCount: 0, out _);

    [Test]
    public void TestByReferenceDoesNotCount()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.TryParseParameter($"{ArrayDepth2}@", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.True);
        Assert.That(StringFormatHelper.TryParseParameter($"{ArrayDepth3}@", declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _), Is.False);
        Assert.That(StringFormatHelper.ToParameter(ArrayDepth2, isByReference: true, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Is.EqualTo($"{ArrayDepth2}@"));
        Assert.That(() => StringFormatHelper.ToParameter(ArrayDepth3, isByReference: true, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{ArrayDepth3}' is not a valid parameter type. (Parameter 'parameterType')"));
    }

    [Test]
    public void TestTryParseSuffixOverLimit()
    {
        bool IsArrayValid = StringFormatHelper.TryParseArrayParameterType(ArrayDepth3,
                                                                          declaringTypeGenericParameterCount: 0,
                                                                          methodGenericParameterCount: 0,
                                                                          out (string ElementType, int Rank) ArrayParts);
        bool IsPointerValid = StringFormatHelper.TryParsePointerParameterType("System.Int32***",
                                                                              declaringTypeGenericParameterCount: 0,
                                                                              methodGenericParameterCount: 0,
                                                                              out string PointerElementType);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsArrayValid, Is.False);
        Assert.That(ArrayParts.ElementType, Is.Empty);
        Assert.That(ArrayParts.Rank, Is.Zero);
        Assert.That(IsPointerValid, Is.False);
        Assert.That(PointerElementType, Is.Empty);
    }

    [Test]
    public void TestToSuffixAtLimit()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.ToArrayParameterType(ArrayDepth1, rank: 2, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.EqualTo(ArrayDepth2));
        Assert.That(StringFormatHelper.ToPointerParameterType(ArrayDepth1, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.EqualTo($"{ArrayDepth1}*"));
    }

    [TestCase(ArrayDepth2)]
    [TestCase(ArrayDepth3)]
    [TestCase(Depth2)]
    public void TestToSuffixOverLimit(string elementType)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToArrayParameterType(elementType, rank: 1, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{elementType}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));
        Assert.That(() => StringFormatHelper.ToPointerParameterType(elementType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{elementType}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));
    }

    [Test]
    public void TestToParameterTypeWithSuffixedTypeArgumentOverLimit()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.GenericNamespace,
                                                                [new ParameterTypeSegment(ListIdentifier, [ArrayDepth2])],
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{ArrayDepth2}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [TestCase($"Fill({ArrayDepth2}@)", ExpectedResult = true)]
    [TestCase($"Fill({ArrayDepth3})", ExpectedResult = false)]
    [TestCase($"Fill({Depth0},{ArrayDepth3}@)", ExpectedResult = false)]
    public bool TestTryParseSuffixedMethodSignature(string methodSignature)
        => StringFormatHelper.TryParseMethodSignature(methodSignature, declaringTypeGenericParameterCount: 0, out _);

    [Test]
    public void TestTryParseParameterTypeOverLimitParts()
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(Depth3,
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.Zero);
        Assert.That(Parts.MethodTypeParameterIndex, Is.Zero);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Segments, Is.Empty);
    }

    [TestCase(1, ExpectedResult = false)]
    [TestCase(2, ExpectedResult = true)]
    [TestCase(3, ExpectedResult = true)]
    public bool TestTryParseParameterTypeFollowsLimit(int maxNestingDepth)
    {
        StringFormatHelper.MaxNestingDepth = maxNestingDepth;

        return StringFormatHelper.TryParseParameterType(Depth2, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _);
    }

    [Test]
    public void TestToParameterTypeAtLimit()
    {
        string Result = StringFormatHelper.ToParameterType(Sample.GenericNamespace,
                                                           [new ParameterTypeSegment(ListIdentifier, [Depth1])],
                                                           declaringTypeGenericParameterCount: 0,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(Depth2));
    }

    [TestCase(Depth2)]
    [TestCase(Depth3)]
    public void TestToParameterTypeOverLimit(string typeArgument)
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.GenericNamespace,
                                                                [new ParameterTypeSegment(ListIdentifier, [Depth0, typeArgument])],
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{Depth0},{typeArgument}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [TestCase(Depth0, ExpectedResult = true)]
    [TestCase(Depth1, ExpectedResult = true)]
    [TestCase(ArrayDepth1, ExpectedResult = true)]
    [TestCase(Depth2, ExpectedResult = false)]
    [TestCase(Depth3, ExpectedResult = false)]
    [TestCase(ArrayDepth2, ExpectedResult = false)]
    public bool TestIsValidElementType(string elementType)
        => StringFormatHelper.IsValidElementType(elementType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0);

    [Test]
    public void TestToParameterTypeSecondSegmentOverLimit()
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.GenericNamespace,
                                                                [new ParameterTypeSegment("Outer", [Depth0]), new ParameterTypeSegment("Inner", [Depth2])],
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{Depth2}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [Test]
    public void TestToParameterTypeZeroLimit()
    {
        StringFormatHelper.MaxNestingDepth = 0;

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.ToParameterType(Sample.GenericNamespace, [new ParameterTypeSegment(ListIdentifier, [])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Is.EqualTo($"{Sample.GenericNamespace}.{ListIdentifier}"));
        Assert.That(() => StringFormatHelper.ToParameterType(Sample.GenericNamespace, [new ParameterTypeSegment(ListIdentifier, [Depth0])], declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{Depth0}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));
    }

    [Test]
    public void TestElementTypeZeroLimit()
    {
        StringFormatHelper.MaxNestingDepth = 0;

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.IsValidElementType(Depth0, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Is.False);
        Assert.That(() => StringFormatHelper.ToArrayParameterType(Depth0, rank: 1, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Throws.ArgumentException.With.Message.EqualTo($"'{Depth0}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));
        Assert.That(() => StringFormatHelper.ToPointerParameterType(Depth0, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0), Throws.ArgumentException.With.Message.EqualTo($"'{Depth0}' is not a valid parameter type, or is nested too deeply. (Parameter 'elementType')"));
    }

    [Test]
    public void TestToParameterTypeFromTupleAtLimit()
    {
        string Result = StringFormatHelper.ToParameterType((-1, 0, 0, Sample.GenericNamespace, [new ParameterTypeSegment(ListIdentifier, [Depth1])]));

        Assert.That(Result, Is.EqualTo(Depth2));
    }

    [TestCase(Depth2)]
    [TestCase(Depth3)]
    public void TestToParameterTypeFromTupleOverLimit(string typeArgument)
        => Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 0, Sample.GenericNamespace, [new ParameterTypeSegment(ListIdentifier, [typeArgument])])),
                       Throws.ArgumentException.With.Message.EqualTo($"'{typeArgument}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [Test]
    public void TestBuildThenParseAtLimit()
    {
        string ParameterType = StringFormatHelper.ToParameterType((-1, 0, 0, Sample.GenericNamespace, [new ParameterTypeSegment(ListIdentifier, [Depth1])]));

        bool IsValid = StringFormatHelper.TryParseParameterType(ParameterType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _);

        Assert.That(IsValid, Is.True);
    }

    [TestCase(SignatureAtLimit, ExpectedResult = true)]
    [TestCase($"Parse({Depth2},{Depth2})", ExpectedResult = true)]
    [TestCase($"Parse({TypeParameterDepth2})", ExpectedResult = true)]
    [TestCase(SignatureOverLimit, ExpectedResult = false)]
    [TestCase($"Parse({Depth0},{Depth3})", ExpectedResult = false)]
    [TestCase($"Parse({Depth3},{Depth0})", ExpectedResult = false)]
    public bool TestTryParseMethodSignature(string methodSignature)
        => StringFormatHelper.TryParseMethodSignature(methodSignature, declaringTypeGenericParameterCount: 1, out _);

    [Test]
    public void TestToMethodSignatureAtLimit()
    {
        string Result = StringFormatHelper.ToMethodSignature(MethodIdentifier, methodGenericParameterCount: 0, [Depth2], returnType: string.Empty, declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(SignatureAtLimit));
    }

    [Test]
    public void TestToMethodSignatureOverLimit()
        => Assert.That(() => StringFormatHelper.ToMethodSignature(MethodIdentifier, methodGenericParameterCount: 0, [Depth0, Depth3], returnType: string.Empty, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{Depth0},{Depth3}' contains an invalid parameter. (Parameter 'parameters')"));

    [Test]
    public void TestToMethodSignatureFromTupleOverLimit()
        => Assert.That(() => StringFormatHelper.ToMethodSignature((MethodIdentifier, 0, [Depth3], string.Empty), declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{Depth3}' contains an invalid parameter. (Parameter 'parameters')"));

    [TestCase($"Item({Depth2})", ExpectedResult = true)]
    [TestCase($"Item({Depth2},{Depth2})", ExpectedResult = true)]
    [TestCase($"Item({TypeParameterDepth2})", ExpectedResult = true)]
    [TestCase($"Item({Depth3})", ExpectedResult = false)]
    [TestCase($"Item({Depth0},{Depth3})", ExpectedResult = false)]
    [TestCase($"Item({TypeParameterDepth3})", ExpectedResult = false)]
    public bool TestTryParsePropertySignature(string propertySignature)
        => StringFormatHelper.TryParsePropertySignature(propertySignature, declaringTypeGenericParameterCount: 1, out _);

    [Test]
    public void TestToPropertySignatureOverLimit()
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.ToPropertySignature("Item", [Depth2], declaringTypeGenericParameterCount: 0), Is.EqualTo($"Item({Depth2})"));
        Assert.That(() => StringFormatHelper.ToPropertySignature("Item", [Depth0, Depth3], declaringTypeGenericParameterCount: 0),
                    Throws.ArgumentException.With.Message.EqualTo($"'{Depth0},{Depth3}' contains an invalid parameter. (Parameter 'parameters')"));
    }

    [Test]
    public void TestPropertyContractOverLimit()
    {
        PropertyContract AtLimit = Sample.CreatePropertyContract($"Item({Depth2})");
        PropertyContract OverLimit = Sample.CreatePropertyContract($"Item({Depth3})");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(AtLimit.IsValid, Is.True);
        Assert.That(OverLimit.IsSignatureValid, Is.False);
        Assert.That(OverLimit.IsValid, Is.False);
        Assert.That(StringFormatHelper.TryParseFullMemberSignature($"{FullSignaturePrefix}Item({Depth3})", out _), Is.False);
    }

    [Test]
    public void TestMethodContractAtLimit()
    {
        MethodContract Instance = Sample.CreateMethodContract(SignatureAtLimit);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsSignatureValid, Is.True);
        Assert.That(Instance.IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount: 0), Is.True);
        Assert.That(Instance.IsValid, Is.True);
        Assert.That(Instance.IsValidForDeclaringType(declaringTypeGenericParameterCount: 0), Is.True);
    }

    [Test]
    public void TestMethodContractOverLimit()
    {
        MethodContract Instance = Sample.CreateMethodContract(SignatureOverLimit);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsSignatureValid, Is.False);
        Assert.That(Instance.IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount: 0), Is.False);
        Assert.That(Instance.IsValid, Is.False);
        Assert.That(Instance.IsValidForDeclaringType(declaringTypeGenericParameterCount: 0), Is.False);
    }

    [Test]
    public void TestFullMemberNameAtLimit()
    {
        FullMemberName Instance = Sample.CreateFullMemberName(SignatureAtLimit);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsSignatureValid, Is.True);
        Assert.That(Instance.IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount: 0), Is.True);
        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestFullMemberNameOverLimit()
    {
        FullMemberName Instance = Sample.CreateFullMemberName(SignatureOverLimit);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsSignatureValid, Is.False);
        Assert.That(Instance.IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount: 0), Is.False);
        Assert.That(Instance.IsValid, Is.False);
    }

    [TestCase(FullSignatureAtLimit, ExpectedResult = true)]
    [TestCase($"{FullSignaturePrefix}Parse({Depth2},{Depth2})", ExpectedResult = true)]
    [TestCase(FullSignatureOverLimit, ExpectedResult = false)]
    [TestCase($"{FullSignaturePrefix}Parse({Depth0},{Depth3})", ExpectedResult = false)]
    [TestCase($"{FullSignaturePrefix}Parse({Depth3},{Depth0})", ExpectedResult = false)]
    public bool TestTryParseFullMemberSignature(string fullMemberSignature)
        => StringFormatHelper.TryParseFullMemberSignature(fullMemberSignature, out _);

    [Test]
    public void TestTryParseFullMemberSignatureOverLimitResult()
    {
        bool IsValid = StringFormatHelper.TryParseFullMemberSignature(FullSignatureOverLimit, out FullMemberName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Result.Namespace, Is.Empty);
        Assert.That(Result.TypeName, Is.Empty);
        Assert.That(Result.Signature, Is.Empty);
    }

    [Test]
    public void TestToFullMemberSignatureAtLimit()
    {
        string Result = StringFormatHelper.ToFullMemberSignature(Sample.CreateFullMemberName(SignatureAtLimit));

        Assert.That(Result, Is.EqualTo(FullSignatureAtLimit));
    }

    [Test]
    public void TestToFullMemberSignatureOverLimit()
    {
        FullMemberName Instance = Sample.CreateFullMemberName(SignatureOverLimit);

        Assert.That(() => StringFormatHelper.ToFullMemberSignature(Instance), Throws.ArgumentException.With.Message.EqualTo("The full name of the member is not valid. (Parameter 'fullMemberName')"));
    }

    [TestCase($"Ns.Outer{{{Depth1}}}.Inner{{{Depth1}}}", ExpectedResult = true)]
    [TestCase($"Ns.Outer{{{Depth0}}}.Inner{{{Depth1}}}.Deepest", ExpectedResult = true)]
    [TestCase($"Ns.Outer{{{Depth0}}}.Inner{{{Depth2}}}", ExpectedResult = false)]
    [TestCase($"Ns.Outer{{{Depth2}}}.Inner", ExpectedResult = false)]
    [TestCase($"Ns.Outer{{{Depth2}}}.Inner{{{Depth0}}}", ExpectedResult = false)]
    public bool TestTryParseNestedParameterType(string parameterType)
        => StringFormatHelper.TryParseParameterType(parameterType, declaringTypeGenericParameterCount: 0, methodGenericParameterCount: 0, out _);

    [Test]
    public void TestToNestedParameterTypeAtLimit()
    {
        string Result = StringFormatHelper.ToParameterType("Ns",
                                                           [new ParameterTypeSegment("Outer", [Depth1]), new ParameterTypeSegment("Inner", [Depth1])],
                                                           declaringTypeGenericParameterCount: 0,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo($"Ns.Outer{{{Depth1}}}.Inner{{{Depth1}}}"));
    }

    [Test]
    public void TestToNestedParameterTypeOverLimit()
        => Assert.That(() => StringFormatHelper.ToParameterType("Ns",
                                                                [new ParameterTypeSegment("Outer", [Depth0]), new ParameterTypeSegment("Inner", [Depth2])],
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{Depth2}' contains a parameter type that is invalid or nested too deeply. (Parameter 'segments')"));

    [TestCase("System#IDisposable", ExpectedResult = true)]
    [TestCase("System#IEquatable{T}", ExpectedResult = true)]
    [TestCase("System#IEquatable{System#Int32?}", ExpectedResult = true)]
    [TestCase("System#IEquatable{System#IEquatable{T}}", ExpectedResult = true)]
    [TestCase("Ns#Host{System#Int32?}#IInner{T[]}", ExpectedResult = true)]
    [TestCase("System#IEquatable{System#Int32?[]}", ExpectedResult = false)]
    [TestCase("System#IEquatable{T??}", ExpectedResult = false)]
    [TestCase("System#IEquatable{System#IEquatable{T}?}", ExpectedResult = false)]
    [TestCase("System#IEquatable{System#IEquatable{System#IEquatable{T}}}", ExpectedResult = false)]
    [TestCase("System#IEquatable{System#IEquatable{T[]}}", ExpectedResult = false)]
    [TestCase("Ns#Host{System#Int32}#IInner{T[][]}", ExpectedResult = false)]
    public bool TestIsValidInterfaceName(string interfaceName)
        => StringFormatHelper.IsValidInterfaceName(interfaceName);

    [Test]
    public void TestExplicitImplementationOverLimit()
    {
        const string InterfaceName = "System#IEquatable{System#Int32?[]}";

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(StringFormatHelper.TryParseExplicitImplementationName($"{InterfaceName}#Equals", out _), Is.False);
        Assert.That(StringFormatHelper.TryParseMethodSignature($"{InterfaceName}#Equals(System.Int32)", declaringTypeGenericParameterCount: 0, out _), Is.False);
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName(InterfaceName, "Equals"), Throws.ArgumentException.With.Message.EqualTo($"'{InterfaceName}' is not a valid interface name, or is nested too deeply. (Parameter 'interfaceName')"));
    }

    [Test]
    public void TestExplicitImplementationLimitIsSeparateFromParameters()
        => Assert.That(StringFormatHelper.TryParseMethodSignature($"System#IEquatable{{System#Int32?}}#Equals({Depth2})", declaringTypeGenericParameterCount: 0, out _), Is.True);

    [TestCase($"op_Implicit({Depth0})~{Depth2}", ExpectedResult = true)]
    [TestCase($"op_Implicit({Depth2})~{Depth2}", ExpectedResult = true)]
    [TestCase($"op_Implicit({Depth0})~{Depth3}", ExpectedResult = false)]
    [TestCase($"op_Implicit({Depth0})~{ArrayDepth3}", ExpectedResult = false)]
    public bool TestTryParseReturnType(string methodSignature)
        => StringFormatHelper.TryParseMethodSignature(methodSignature, declaringTypeGenericParameterCount: 0, out _);

    [Test]
    public void TestToMethodSignatureReturnTypeOverLimit()
        => Assert.That(() => StringFormatHelper.ToMethodSignature("op_Implicit", methodGenericParameterCount: 0, [Depth0], Depth3, declaringTypeGenericParameterCount: 0),
                       Throws.ArgumentException.With.Message.EqualTo($"'{Depth3}' is not a valid parameter type, or is nested too deeply. (Parameter 'returnType')"));
}
