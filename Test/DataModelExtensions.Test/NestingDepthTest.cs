namespace CSharpV.Models.Test;

using System;
using System.Collections.Generic;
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

    [Test]
    public void TestTryParseParameterTypeOverLimitParts()
    {
        bool IsValid = StringFormatHelper.TryParseParameterType(Depth3,
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0,
                                                                out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.DeclaringTypeParameterIndex, Is.Zero);
        Assert.That(Parts.MethodTypeParameterIndex, Is.Zero);
        Assert.That(Parts.NamespaceQualifiedName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
        Assert.That(Parts.Parameters, Is.Empty);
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
                                                           ListIdentifier,
                                                           [Depth1],
                                                           declaringTypeGenericParameterCount: 0,
                                                           methodGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(Depth2));
    }

    [TestCase(Depth2)]
    [TestCase(Depth3)]
    public void TestToParameterTypeOverLimit(string typeArgument)
        => Assert.That(() => StringFormatHelper.ToParameterType(Sample.GenericNamespace,
                                                                ListIdentifier,
                                                                [Depth0, typeArgument],
                                                                declaringTypeGenericParameterCount: 0,
                                                                methodGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToParameterTypeFromTupleAtLimit()
    {
        string Result = StringFormatHelper.ToParameterType((-1, 0, 0, Sample.GenericNamespace, ListIdentifier, [Depth1]));

        Assert.That(Result, Is.EqualTo(Depth2));
    }

    [TestCase(Depth2)]
    [TestCase(Depth3)]
    public void TestToParameterTypeFromTupleOverLimit(string typeArgument)
        => Assert.That(() => StringFormatHelper.ToParameterType((-1, 0, 0, Sample.GenericNamespace, ListIdentifier, [typeArgument])),
                       Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestBuildThenParseAtLimit()
    {
        string ParameterType = StringFormatHelper.ToParameterType((-1, 0, 0, Sample.GenericNamespace, ListIdentifier, [Depth1]));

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
        string Result = StringFormatHelper.ToMethodSignature(MethodIdentifier, methodGenericParameterCount: 0, [Depth2], declaringTypeGenericParameterCount: 0);

        Assert.That(Result, Is.EqualTo(SignatureAtLimit));
    }

    [Test]
    public void TestToMethodSignatureOverLimit()
        => Assert.That(() => StringFormatHelper.ToMethodSignature(MethodIdentifier, methodGenericParameterCount: 0, [Depth0, Depth3], declaringTypeGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentException>());

    [Test]
    public void TestToMethodSignatureFromTupleOverLimit()
        => Assert.That(() => StringFormatHelper.ToMethodSignature((MethodIdentifier, 0, [Depth3]), declaringTypeGenericParameterCount: 0),
                       Throws.TypeOf<ArgumentException>());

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
    public void TestFullMethodNameAtLimit()
    {
        FullMethodName Instance = Sample.CreateFullMethodName(SignatureAtLimit);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsSignatureValid, Is.True);
        Assert.That(Instance.IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount: 0), Is.True);
        Assert.That(Instance.IsValid, Is.True);
    }

    [Test]
    public void TestFullMethodNameOverLimit()
    {
        FullMethodName Instance = Sample.CreateFullMethodName(SignatureOverLimit);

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
    public bool TestTryParseFullMethodSignature(string fullMethodSignature)
        => StringFormatHelper.TryParseFullMethodSignature(fullMethodSignature, out _);

    [Test]
    public void TestTryParseFullMethodSignatureOverLimitResult()
    {
        bool IsValid = StringFormatHelper.TryParseFullMethodSignature(FullSignatureOverLimit, out FullMethodName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Result.Namespace, Is.Empty);
        Assert.That(Result.TypeName, Is.Empty);
        Assert.That(Result.Signature, Is.Empty);
    }

    [Test]
    public void TestToFullMethodSignatureAtLimit()
    {
        string Result = StringFormatHelper.ToFullMethodSignature(Sample.CreateFullMethodName(SignatureAtLimit));

        Assert.That(Result, Is.EqualTo(FullSignatureAtLimit));
    }

    [Test]
    public void TestToFullMethodSignatureOverLimit()
    {
        FullMethodName Instance = Sample.CreateFullMethodName(SignatureOverLimit);

        Assert.That(() => StringFormatHelper.ToFullMethodSignature(Instance), Throws.ArgumentException);
    }
}
