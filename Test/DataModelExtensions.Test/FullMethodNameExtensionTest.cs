namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class FullMethodNameExtensionTest
{
    [TestCase("System", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", ExpectedResult = true)]
    [TestCase("System.", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    public bool TestIsNamespaceValid(string @namespace)
        => new FullMethodName(@namespace, Sample.TypeName, Sample.MethodSignature).IsNamespaceValid;

    [Test]
    public void TestIsNamespaceValidEmpty()
        => Assert.That(new FullMethodName(string.Empty, Sample.TypeName, Sample.MethodSignature).IsNamespaceValid, Is.False);

    [TestCase("Int32", ExpectedResult = true)]
    [TestCase("List`1", ExpectedResult = true)]
    [TestCase("List`0", ExpectedResult = false)]
    [TestCase("System.Int32", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    [TestCase("Outer`1.Inner`1", ExpectedResult = true)]
    [TestCase("Outer`1.Inner", ExpectedResult = true)]
    [TestCase("Outer.Inner`1", ExpectedResult = false)]
    public bool TestIsTypeNameValid(string typeName)
        => new FullMethodName(Sample.Namespace, typeName, Sample.MethodSignature).IsTypeNameValid;

    [Test]
    public void TestIsTypeNameValidEmpty()
        => Assert.That(new FullMethodName(Sample.Namespace, string.Empty, Sample.MethodSignature).IsTypeNameValid, Is.False);

    [TestCase("Clone", ExpectedResult = true)]
    [TestCase("Parse(System.String)", ExpectedResult = true)]
    [TestCase("#ctor(System.Int32)", ExpectedResult = true)]
    [TestCase("Convert``1(``0)", ExpectedResult = true)]
    [TestCase("Add(`0)", ExpectedResult = true)]
    [TestCase("Add(`99)", ExpectedResult = true)]
    [TestCase("Convert``1(``1)", ExpectedResult = false)]
    [TestCase("Clone()", ExpectedResult = false)]
    [TestCase("not valid", ExpectedResult = false)]
    [TestCase("#cctor", ExpectedResult = true)]
    [TestCase("op_Implicit(Ns.Money)~System.Decimal", ExpectedResult = true)]
    [TestCase("op_Implicit(Ns.Money)", ExpectedResult = false)]
    [TestCase("System#IDisposable#Dispose", ExpectedResult = true)]
    [TestCase("IDisposable#Dispose", ExpectedResult = false)]
    public bool TestIsSignatureValid(string signature)
        => Sample.CreateFullMethodName(signature).IsSignatureValid;

    [Test]
    public void TestIsSignatureValidEmpty()
        => Assert.That(Sample.CreateFullMethodName(string.Empty).IsSignatureValid, Is.False);

    [TestCase("Parse(System.String)", 0, ExpectedResult = true)]
    [TestCase("Add(`0)", 1, ExpectedResult = true)]
    [TestCase("Add(`0)", 0, ExpectedResult = false)]
    [TestCase("Add(`1)", 1, ExpectedResult = false)]
    [TestCase("Add(`1)", 2, ExpectedResult = true)]
    [TestCase("not valid", 1, ExpectedResult = false)]
    public bool TestIsSignatureValidForDeclaringType(string signature, int declaringTypeGenericParameterCount)
        => Sample.CreateFullMethodName(signature).IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount);

    [Test]
    public void TestIsSignatureValidForDeclaringTypeNegativeCount()
    {
        FullMethodName Instance = Sample.CreateFullMethodName();

        Assert.That(() => Instance.IsSignatureValidForDeclaringType(Sample.NegativeCount), Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("System", "Int32", "Parse(System.String)", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", "List`1", "Add(`0)", ExpectedResult = true)]
    [TestCase("System.Collections.Generic", "Dictionary`2", "Add(`0,`1)", ExpectedResult = true)]
    [TestCase("not valid", "Int32", "Parse(System.String)", ExpectedResult = false)]
    [TestCase("System", "not valid", "Parse(System.String)", ExpectedResult = false)]
    [TestCase("System", "Int32", "not valid", ExpectedResult = false)]
    [TestCase("System", "Int32", "Add(`0)", ExpectedResult = false)]
    [TestCase("System.Collections.Generic", "List`1", "Add(`1)", ExpectedResult = false)]
    [TestCase("Ns", "Outer`1.Inner`1", "Run(`1)", ExpectedResult = true)]
    [TestCase("Ns", "Outer`1.Inner`1", "Run(`2)", ExpectedResult = false)]
    [TestCase("Ns", "Outer`1.Inner`1.Deepest", "#ctor(`0,`1)", ExpectedResult = true)]
    [TestCase("Ns", "Outer`2.Plain.Inner`3", "Run(`4)", ExpectedResult = true)]
    [TestCase("Ns", "Outer`2.Plain.Inner`3", "Run(`5)", ExpectedResult = false)]
    [TestCase("Ns", "Money", "#cctor", ExpectedResult = true)]
    [TestCase("Ns", "Money", "op_Implicit(Ns.Money)~System.Decimal", ExpectedResult = true)]
    [TestCase("Ns", "Coll`1", "System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals(System.Collections.Generic.List{`0}[0:,0:])", ExpectedResult = true)]
    public bool TestIsValid(string @namespace, string typeName, string signature)
        => new FullMethodName(@namespace, typeName, signature).IsValid;

    [Test]
    public void TestIsValidUsesTypeNameCount()
    {
        FullMethodName Instance = new(Sample.Namespace, Sample.TypeName, Sample.DeclaringTypeParameterMethodSignature);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsNamespaceValid, Is.True);
        Assert.That(Instance.IsTypeNameValid, Is.True);
        Assert.That(Instance.IsSignatureValid, Is.True);
        Assert.That(Instance.IsValid, Is.False);
    }
}
