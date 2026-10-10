namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class TypeContractExtensionTest
{
    [TestCase("System.Int32", ExpectedResult = true)]
    [TestCase("System.Text.StringBuilder", ExpectedResult = true)]
    [TestCase("System.Collections.Generic.List`1", ExpectedResult = true)]
    [TestCase("Int32", ExpectedResult = false)]
    [TestCase("System.List`0", ExpectedResult = false)]
    [TestCase("System.List{System.Int32}", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    public bool TestIsSignatureValid(string signature)
        => Sample.CreateTypeContract(signature).IsSignatureValid;

    [Test]
    public void TestIsSignatureValidEmpty()
        => Assert.That(Sample.CreateTypeContract(string.Empty).IsSignatureValid, Is.False);

    [Test]
    public void TestIsMethodsValid()
    {
        TypeContract Empty = Sample.CreateTypeContract() with { Methods = [] };
        TypeContract Valid = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(), Sample.CreateMethodContract("Clone")] };
        TypeContract Invalid = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(), Sample.CreateMethodContract(Sample.Invalid)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsMethodsValid, Is.True);
        Assert.That(Valid.IsMethodsValid, Is.True);
        Assert.That(Invalid.IsMethodsValid, Is.False);
    }

    [Test]
    public void TestIsMethodsValidUsesSignatureCount()
    {
        MethodContract Method = Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature);
        TypeContract Generic = new(Sample.GenericTypeSignature, [Method]);
        TypeContract NotGeneric = new(Sample.TypeSignature, [Method]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Method.IsValid, Is.True);
        Assert.That(Generic.IsMethodsValid, Is.True);
        Assert.That(NotGeneric.IsMethodsValid, Is.False);
    }

    [Test]
    public void TestIsMethodsValidInvalidSignature()
    {
        MethodContract Method = Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature);
        TypeContract WithValidMethod = new(Sample.Invalid, [Method]);
        TypeContract WithInvalidMethod = new(Sample.Invalid, [Sample.CreateMethodContract(Sample.Invalid)]);
        TypeContract WithValidAndInvalidMethod = new(Sample.Invalid, [Method, Sample.CreateMethodContract(Sample.Invalid)]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithValidMethod.IsMethodsValid, Is.True);
        Assert.That(WithInvalidMethod.IsMethodsValid, Is.False);
        Assert.That(WithValidAndInvalidMethod.IsMethodsValid, Is.False);
    }

    [Test]
    public void TestIsValid()
    {
        TypeContract NotGeneric = Sample.CreateTypeContract();
        TypeContract Generic = Sample.CreateGenericTypeContract();
        TypeContract NoMethod = Sample.CreateTypeContract() with { Methods = [] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(NotGeneric.IsValid, Is.True);
        Assert.That(Generic.IsValid, Is.True);
        Assert.That(NoMethod.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidInvalidMember()
    {
        TypeContract InvalidSignature = Sample.CreateTypeContract(Sample.Invalid);
        TypeContract InvalidMethod = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(Sample.Invalid)] };
        TypeContract MethodOutOfRange = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidSignature.IsMethodsValid, Is.True);
        Assert.That(InvalidSignature.IsValid, Is.False);
        Assert.That(InvalidMethod.IsSignatureValid, Is.True);
        Assert.That(InvalidMethod.IsValid, Is.False);
        Assert.That(MethodOutOfRange.IsSignatureValid, Is.True);
        Assert.That(MethodOutOfRange.IsValid, Is.False);
    }

    [TestCase("System.Int32", "System", ExpectedResult = true)]
    [TestCase("System.Text.StringBuilder", "System.Text", ExpectedResult = true)]
    [TestCase("System.Collections.Generic.List`1", "System.Collections.Generic", ExpectedResult = true)]
    [TestCase("System.Int32", "System.Text", ExpectedResult = false)]
    [TestCase("System.Int32", "system", ExpectedResult = false)]
    [TestCase("System.Text.StringBuilder", "System", ExpectedResult = false)]
    [TestCase("System.Collections.Generic.List`1", "System.Collections", ExpectedResult = false)]
    [TestCase("System.Int32", "not valid", ExpectedResult = false)]
    [TestCase("not valid", "System", ExpectedResult = false)]
    [TestCase("not valid", "not valid", ExpectedResult = false)]
    [TestCase("Int32", "System", ExpectedResult = false)]
    public bool TestIsSignatureValidForNamespace(string signature, string namespaceQualifiedName)
        => Sample.CreateTypeContract(signature).IsSignatureValidForNamespace(namespaceQualifiedName);

    [Test]
    public void TestIsSignatureValidForNamespaceEmpty()
    {
        TypeContract Valid = Sample.CreateTypeContract();
        TypeContract Empty = Sample.CreateTypeContract(string.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Valid.IsSignatureValidForNamespace(string.Empty), Is.False);
        Assert.That(Empty.IsSignatureValidForNamespace(string.Empty), Is.False);
        Assert.That(Empty.IsSignatureValidForNamespace(Sample.Namespace), Is.False);
    }

    [Test]
    public void TestIsValidForNamespace()
    {
        TypeContract NotGeneric = Sample.CreateTypeContract();
        TypeContract Generic = Sample.CreateGenericTypeContract();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(NotGeneric.IsValidForNamespace(Sample.Namespace), Is.True);
        Assert.That(NotGeneric.IsValidForNamespace(Sample.OtherNamespace), Is.False);
        Assert.That(Generic.IsValidForNamespace(Sample.GenericNamespace), Is.True);
        Assert.That(Generic.IsValidForNamespace(Sample.Namespace), Is.False);
    }

    [Test]
    public void TestIsValidForNamespaceOtherChecks()
    {
        TypeContract InvalidSignature = Sample.CreateTypeContract(Sample.Invalid);
        TypeContract InvalidMethod = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(Sample.Invalid)] };
        TypeContract MethodOutOfRange = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidSignature.IsValidForNamespace(Sample.Namespace), Is.False);
        Assert.That(InvalidMethod.IsSignatureValidForNamespace(Sample.Namespace), Is.True);
        Assert.That(InvalidMethod.IsValidForNamespace(Sample.Namespace), Is.False);
        Assert.That(MethodOutOfRange.IsSignatureValidForNamespace(Sample.Namespace), Is.True);
        Assert.That(MethodOutOfRange.IsValidForNamespace(Sample.Namespace), Is.False);
    }
}
