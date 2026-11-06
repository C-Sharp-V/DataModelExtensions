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
    [TestCase("Ns.Outer`1.Inner`1", ExpectedResult = true)]
    [TestCase("Ns.NonGenericOuter.Outer`1.Plain", ExpectedResult = true)]
    [TestCase("Outer`1.Inner`1", ExpectedResult = false)]
    [TestCase("Ns.Outer`1.Inner`0", ExpectedResult = false)]
    public bool TestIsSignatureValid(string signature)
        => Sample.CreateTypeContract(signature).IsSignatureValid;

    [Test]
    public void TestIsSignatureValidEmpty()
        => Assert.That(Sample.CreateTypeContract(string.Empty).IsSignatureValid, Is.False);

    [Test]
    public void TestIsInvariantsValid()
    {
        TypeContract Empty = Sample.CreateTypeContract() with { Invariants = [] };
        TypeContract Valid = Sample.CreateTypeContract() with { Invariants = [Sample.CreateInvariant(), Sample.CreateInvariant("MinValue < 0")] };
        TypeContract Invalid = Sample.CreateTypeContract() with { Invariants = [Sample.CreateInvariant(), Sample.CreateInvariant(string.Empty)] };
        TypeContract InvalidSource = Sample.CreateTypeContract() with { Invariants = [Sample.CreateInvariant() with { Source = (ConditionSource)3 }] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsInvariantsValid, Is.True);
        Assert.That(Valid.IsInvariantsValid, Is.True);
        Assert.That(Invalid.IsInvariantsValid, Is.False);
        Assert.That(InvalidSource.IsInvariantsValid, Is.False);
    }

    [Test]
    public void TestIsInvariantsValidDuplicates()
    {
        Invariant Item = Sample.CreateInvariant();
        TypeContract Identical = Sample.CreateTypeContract() with { Invariants = [Item, Item] };
        TypeContract SameConditionOnly = Sample.CreateTypeContract() with { Invariants = [Item, Item with { Description = string.Empty }] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Identical.IsInvariantsValid, Is.True);
        Assert.That(Identical.IsValid, Is.True);
        Assert.That(SameConditionOnly.IsInvariantsValid, Is.True);
        Assert.That(SameConditionOnly.IsValid, Is.True);
    }

    [Test]
    public void TestIsInvariantsValidInvalidSignature()
    {
        TypeContract Instance = Sample.CreateTypeContract(Sample.Invalid);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsInvariantsValid, Is.True);
        Assert.That(Instance.IsValid, Is.False);
    }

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
        TypeContract Generic = new(Sample.GenericTypeSignature, [], [Method], []);
        TypeContract NotGeneric = new(Sample.TypeSignature, [], [Method], []);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Method.IsValid, Is.True);
        Assert.That(Generic.IsMethodsValid, Is.True);
        Assert.That(NotGeneric.IsMethodsValid, Is.False);
    }

    [Test]
    public void TestIsMethodsValidUsesTotalSignatureCount()
    {
        MethodContract Method = Sample.CreateMethodContract("Run(`1)");
        TypeContract Nested = new("Ns.Outer`1.Inner`1", [], [Method], []);
        TypeContract NestedDeeper = new("Ns.Outer`1.Inner`1.Deepest", [], [Method], []);
        TypeContract NotNested = new("Ns.Inner`1", [], [Method], []);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Method.IsValid, Is.True);
        Assert.That(Nested.IsMethodsValid, Is.True);
        Assert.That(Nested.IsValid, Is.True);
        Assert.That(NestedDeeper.IsMethodsValid, Is.True);
        Assert.That(NotNested.IsMethodsValid, Is.False);
        Assert.That(NotNested.IsValid, Is.False);
    }

    [Test]
    public void TestIsMethodsValidInvalidSignature()
    {
        MethodContract Method = Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature);
        TypeContract WithValidMethod = new(Sample.Invalid, [], [Method], []);
        TypeContract WithInvalidMethod = new(Sample.Invalid, [], [Sample.CreateMethodContract(Sample.Invalid)], []);
        TypeContract WithValidAndInvalidMethod = new(Sample.Invalid, [], [Method, Sample.CreateMethodContract(Sample.Invalid)], []);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithValidMethod.IsMethodsValid, Is.True);
        Assert.That(WithInvalidMethod.IsMethodsValid, Is.False);
        Assert.That(WithValidAndInvalidMethod.IsMethodsValid, Is.False);
    }

    [Test]
    public void TestIsMethodsValidDuplicates()
    {
        const string OtherCaseMethodSignature = "parse(System.String)";

        MethodContract Method = Sample.CreateMethodContract();
        MethodContract DifferentContent = Sample.CreateMethodContract() with { Contract = MemberContract.Empty };
        TypeContract Identical = Sample.CreateTypeContract() with { Methods = [Method, Method] };
        TypeContract SameSignatureOnly = Sample.CreateTypeContract() with { Methods = [Method, DifferentContent] };
        TypeContract NotAdjacent = Sample.CreateTypeContract() with { Methods = [Method, Sample.CreateMethodContract("Clone"), DifferentContent] };
        TypeContract OtherCase = Sample.CreateTypeContract() with { Methods = [Method, Sample.CreateMethodContract(OtherCaseMethodSignature)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(DifferentContent, Is.Not.EqualTo(Method));
        Assert.That(Identical.IsMethodsValid, Is.False);
        Assert.That(SameSignatureOnly.IsMethodsValid, Is.False);
        Assert.That(NotAdjacent.IsMethodsValid, Is.False);
        Assert.That(OtherCase.IsMethodsValid, Is.True);
    }

    [Test]
    public void TestIsMethodsValidDuplicatesUsesSignatureCount()
    {
        MethodContract Method = Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature);
        TypeContract Generic = new(Sample.GenericTypeSignature, [], [Method, Method], []);

        Assert.That(Generic.IsMethodsValid, Is.False);
    }

    [Test]
    public void TestIsMethodsValidDuplicatesInvalidSignature()
    {
        MethodContract Method = Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature);
        TypeContract Duplicates = new(Sample.Invalid, [], [Method, Method], []);

        Assert.That(Duplicates.IsMethodsValid, Is.False);
    }

    [Test]
    public void TestIsValidDuplicateMethods()
    {
        MethodContract Method = Sample.CreateMethodContract();
        TypeContract Duplicates = Sample.CreateTypeContract() with { Methods = [Method, Method] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Duplicates.IsSignatureValid, Is.True);
        Assert.That(Duplicates.IsValid, Is.False);
        Assert.That(Duplicates.IsSignatureValidForNamespace(Sample.Namespace), Is.True);
        Assert.That(Duplicates.IsValidForNamespace(Sample.Namespace), Is.False);
    }

    [Test]
    public void TestIsPropertiesValid()
    {
        TypeContract Empty = Sample.CreateTypeContract() with { Properties = [] };
        TypeContract Valid = Sample.CreateTypeContract() with { Properties = [Sample.CreatePropertyContract(), Sample.CreatePropertyContract(Sample.IndexerSignature)] };
        TypeContract Invalid = Sample.CreateTypeContract() with { Properties = [Sample.CreatePropertyContract(), Sample.CreatePropertyContract(Sample.Invalid)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Empty.IsPropertiesValid, Is.True);
        Assert.That(Valid.IsPropertiesValid, Is.True);
        Assert.That(Invalid.IsPropertiesValid, Is.False);
    }

    [Test]
    public void TestIsPropertiesValidUsesSignatureCount()
    {
        PropertyContract Property = Sample.CreatePropertyContract(Sample.DeclaringTypeParameterIndexerSignature);
        TypeContract Generic = new(Sample.GenericTypeSignature, [], [], [Property]);
        TypeContract NotGeneric = new(Sample.TypeSignature, [], [], [Property]);
        TypeContract Nested = new("Ns.Outer`1.Inner`1", [], [], [Sample.CreatePropertyContract("Item(`1)")]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Property.IsValid, Is.True);
        Assert.That(Generic.IsPropertiesValid, Is.True);
        Assert.That(NotGeneric.IsPropertiesValid, Is.False);
        Assert.That(Nested.IsPropertiesValid, Is.True);
        Assert.That(Nested.IsValid, Is.True);
    }

    [Test]
    public void TestIsPropertiesValidInvalidSignature()
    {
        PropertyContract Property = Sample.CreatePropertyContract(Sample.DeclaringTypeParameterIndexerSignature);
        TypeContract WithValidProperty = new(Sample.Invalid, [], [], [Property]);
        TypeContract WithInvalidProperty = new(Sample.Invalid, [], [], [Property, Sample.CreatePropertyContract(Sample.Invalid)]);
        TypeContract WithDuplicates = new(Sample.Invalid, [], [], [Property, Property]);
        TypeContract WithNameConflict = new(Sample.Invalid, [], [], [Sample.CreatePropertyContract("Item"), Property]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(WithValidProperty.IsPropertiesValid, Is.True);
        Assert.That(WithInvalidProperty.IsPropertiesValid, Is.False);
        Assert.That(WithDuplicates.IsPropertiesValid, Is.False);
        Assert.That(WithNameConflict.IsPropertiesValid, Is.False);
    }

    [Test]
    public void TestIsPropertiesValidDuplicates()
    {
        PropertyContract Property = Sample.CreatePropertyContract(Sample.IndexerSignature);
        PropertyContract DifferentContent = Property with { SetterContract = null };
        TypeContract Identical = Sample.CreateTypeContract() with { Properties = [Property, Property] };
        TypeContract SameSignatureOnly = Sample.CreateTypeContract() with { Properties = [Property, DifferentContent] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Identical.IsPropertiesValid, Is.False);
        Assert.That(SameSignatureOnly.IsPropertiesValid, Is.False);
        Assert.That(SameSignatureOnly.IsValid, Is.False);
    }

    [TestCase("Count", "Item(System.Int32)", ExpectedResult = true)]
    [TestCase("Item(System.Int32)", "Item(System.String)", ExpectedResult = true)]
    [TestCase("Item(System.Int32)", "Item(System.Int32,System.Int32)", ExpectedResult = true)]
    [TestCase("Count", "count", ExpectedResult = true)]
    [TestCase("Item(System.Int32)", "System#Collections#IList#Item(System.Int32)", ExpectedResult = true)]
    [TestCase("System#Collections#ICollection#Count", "System#Collections#Generic#ICollection{T}#Count", ExpectedResult = true)]
    [TestCase("Item", "Item(System.Int32)", ExpectedResult = false)]
    [TestCase("Item(System.Int32)", "Item", ExpectedResult = false)]
    [TestCase("System#Collections#IList#Item", "System#Collections#IList#Item(System.Int32)", ExpectedResult = false)]
    public bool TestIsPropertiesValidNameConflict(string firstSignature, string secondSignature)
    {
        TypeContract Instance = Sample.CreateTypeContract() with { Methods = [], Properties = [Sample.CreatePropertyContract(firstSignature), Sample.CreatePropertyContract(secondSignature)] };

        Assert.That(Instance.IsPropertiesValid, Is.EqualTo(Instance.IsValid));

        return Instance.IsPropertiesValid;
    }

    [TestCase("Count", "Count", ExpectedResult = false)]
    [TestCase("Item(System.Int32)", "Item(System.String)", ExpectedResult = false)]
    [TestCase("Item", "Item(System.Int32)", ExpectedResult = false)]
    [TestCase("op_Implicit(Ns.Money)~System.Decimal", "op_Implicit", ExpectedResult = false)]
    [TestCase("System#Collections#IList#Item(System.Int32)", "System#Collections#IList#Item(System.String)", ExpectedResult = false)]
    [TestCase("Count", "count", ExpectedResult = true)]
    [TestCase("get_Count", "Count", ExpectedResult = true)]
    [TestCase("System#Collections#IList#Item(System.Int32)", "Item(System.Int32)", ExpectedResult = true)]
    [TestCase("Item(System.Int32)", "System#Collections#IList#Item(System.Int32)", ExpectedResult = true)]
    [TestCase("#ctor", "Count", ExpectedResult = true)]
    public bool TestIsValidMethodPropertyNameConflict(string methodSignature, string propertySignature)
    {
        TypeContract Instance = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(methodSignature)], Properties = [Sample.CreatePropertyContract(propertySignature)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.IsMethodsValid, Is.True);
        Assert.That(Instance.IsPropertiesValid, Is.True);
        Assert.That(Instance.IsValidForNamespace(Sample.Namespace), Is.EqualTo(Instance.IsValid));

        return Instance.IsValid;
    }

    [Test]
    public void TestIsValid()
    {
        TypeContract NotGeneric = Sample.CreateTypeContract();
        TypeContract Generic = Sample.CreateGenericTypeContract();
        TypeContract NoMethod = Sample.CreateTypeContract() with { Methods = [] };
        TypeContract NoProperty = Sample.CreateTypeContract() with { Properties = [] };
        TypeContract NoMember = Sample.CreateTypeContract() with { Methods = [], Properties = [] };
        TypeContract NoInvariant = Sample.CreateTypeContract() with { Invariants = [] };
        TypeContract NoContent = Sample.CreateTypeContract() with { Invariants = [], Methods = [], Properties = [] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(NotGeneric.IsValid, Is.True);
        Assert.That(Generic.IsValid, Is.True);
        Assert.That(NoMethod.IsValid, Is.True);
        Assert.That(NoProperty.IsValid, Is.True);
        Assert.That(NoMember.IsValid, Is.True);
        Assert.That(NoInvariant.IsValid, Is.True);
        Assert.That(NoContent.IsValid, Is.True);
    }

    [Test]
    public void TestIsValidInvalidMember()
    {
        TypeContract InvalidSignature = Sample.CreateTypeContract(Sample.Invalid);
        TypeContract InvalidMethod = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(Sample.Invalid)] };
        TypeContract MethodOutOfRange = Sample.CreateTypeContract() with { Methods = [Sample.CreateMethodContract(Sample.DeclaringTypeParameterMethodSignature)] };
        TypeContract InvalidProperty = Sample.CreateTypeContract() with { Properties = [Sample.CreatePropertyContract(Sample.Invalid)] };
        TypeContract PropertyOutOfRange = Sample.CreateTypeContract() with { Properties = [Sample.CreatePropertyContract(Sample.DeclaringTypeParameterIndexerSignature)] };
        TypeContract InvalidInvariant = Sample.CreateTypeContract() with { Invariants = [Sample.CreateInvariant(string.Empty)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidInvariant.IsSignatureValid, Is.True);
        Assert.That(InvalidInvariant.IsMethodsValid, Is.True);
        Assert.That(InvalidInvariant.IsPropertiesValid, Is.True);
        Assert.That(InvalidInvariant.IsValid, Is.False);
        Assert.That(InvalidSignature.IsMethodsValid, Is.True);
        Assert.That(InvalidSignature.IsPropertiesValid, Is.True);
        Assert.That(InvalidSignature.IsValid, Is.False);
        Assert.That(InvalidMethod.IsSignatureValid, Is.True);
        Assert.That(InvalidMethod.IsValid, Is.False);
        Assert.That(MethodOutOfRange.IsSignatureValid, Is.True);
        Assert.That(MethodOutOfRange.IsValid, Is.False);
        Assert.That(InvalidProperty.IsMethodsValid, Is.True);
        Assert.That(InvalidProperty.IsValid, Is.False);
        Assert.That(PropertyOutOfRange.IsMethodsValid, Is.True);
        Assert.That(PropertyOutOfRange.IsPropertiesValid, Is.False);
        Assert.That(PropertyOutOfRange.IsValid, Is.False);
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
    [TestCase("Ns.Outer`1.Inner`1", "Ns", ExpectedResult = true)]
    [TestCase("Ns.Outer`1.Inner`1", "Ns.Outer`1", ExpectedResult = false)]
    [TestCase("Ns.NonGenericOuter.Nested", "Ns.NonGenericOuter", ExpectedResult = true)]
    [TestCase("Ns.NonGenericOuter.Nested", "Ns", ExpectedResult = false)]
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
    public void TestForNamespaceNull()
    {
        string NullNamespace = Sample.CreateNull<string>();
        TypeContract Instance = Sample.CreateTypeContract();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => Instance.IsSignatureValidForNamespace(NullNamespace),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
        Assert.That(() => Instance.IsValidForNamespace(NullNamespace),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("namespaceQualifiedName"));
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
        TypeContract InvalidInvariant = Sample.CreateTypeContract() with { Invariants = [Sample.CreateInvariant(string.Empty)] };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(InvalidSignature.IsValidForNamespace(Sample.Namespace), Is.False);
        Assert.That(InvalidInvariant.IsSignatureValidForNamespace(Sample.Namespace), Is.True);
        Assert.That(InvalidInvariant.IsValidForNamespace(Sample.Namespace), Is.False);
        Assert.That(InvalidMethod.IsSignatureValidForNamespace(Sample.Namespace), Is.True);
        Assert.That(InvalidMethod.IsValidForNamespace(Sample.Namespace), Is.False);
        Assert.That(MethodOutOfRange.IsSignatureValidForNamespace(Sample.Namespace), Is.True);
        Assert.That(MethodOutOfRange.IsValidForNamespace(Sample.Namespace), Is.False);
    }
}
