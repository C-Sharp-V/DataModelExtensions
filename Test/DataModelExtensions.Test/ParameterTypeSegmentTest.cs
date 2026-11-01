namespace CSharpV.Models.Test;

using System;
using System.Collections.Immutable;
using NUnit.Framework;

[TestFixture]
internal class ParameterTypeSegmentTest
{
    private const string Identifier = "Dictionary";
    private const string KeyType = "System.Int32";
    private const string ValueType = "System.String";

    [Test]
    public void TestMembers()
    {
        ImmutableArray<string> TypeArguments = [KeyType, ValueType];

        ParameterTypeSegment Instance = new(Identifier, TypeArguments);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Identifier, Is.EqualTo(Identifier));
        Assert.That(Instance.TypeArguments, Is.EqualTo(TypeArguments));
    }

    [Test]
    public void TestDefaultTypeArguments()
    {
        ParameterTypeSegment Instance = new(Identifier, default);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.TypeArguments.IsDefault, Is.False);
        Assert.That(Instance.TypeArguments, Is.Empty);
    }

    [Test]
    public void TestDefaultTypeArgumentsInit()
    {
        ParameterTypeSegment Instance = new ParameterTypeSegment(Identifier, [KeyType]) with { TypeArguments = default };

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.TypeArguments.IsDefault, Is.False);
        Assert.That(Instance.TypeArguments, Is.Empty);
    }

    [Test]
    public void TestTypeArgumentsInit()
    {
        ImmutableArray<string> TypeArguments = [KeyType, ValueType];

        ParameterTypeSegment Instance = new ParameterTypeSegment(Identifier, []) with { TypeArguments = TypeArguments };

        Assert.That(Instance.TypeArguments, Is.EqualTo(TypeArguments));
    }

    [Test]
    public void TestNoValidation()
    {
        const string InvalidIdentifier = "not valid";
        string NullString = Sample.CreateNull<string>();
        ImmutableArray<string> TypeArguments = [Sample.Invalid, NullString];

        ParameterTypeSegment Instance = new(InvalidIdentifier, TypeArguments);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance.Identifier, Is.EqualTo(InvalidIdentifier));
        Assert.That(Instance.TypeArguments, Is.EqualTo(TypeArguments));
    }

    [Test]
    public void TestEqualWithDifferentArrays()
    {
        ImmutableArray<string> FirstTypeArguments = [KeyType, ValueType];
        ImmutableArray<string> SecondTypeArguments = [KeyType, ValueType];
        ParameterTypeSegment First = new(Identifier, FirstTypeArguments);
        ParameterTypeSegment Second = new(Identifier, SecondTypeArguments);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(First, Is.EqualTo(Second));
        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestEqualNoTypeArguments()
    {
        ParameterTypeSegment First = new(Identifier, []);
        ParameterTypeSegment Second = new(Identifier, default);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(First, Is.EqualTo(Second));
        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestEqualNullMembers()
    {
        string NullString = Sample.CreateNull<string>();
        ParameterTypeSegment First = new(NullString, [NullString]);
        ParameterTypeSegment Second = new(NullString, [NullString]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(First, Is.EqualTo(Second));
        Assert.That(First.GetHashCode(), Is.EqualTo(Second.GetHashCode()));
    }

    [Test]
    public void TestNotEqual()
    {
        ParameterTypeSegment Instance = new(Identifier, [KeyType, ValueType]);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Instance, Is.Not.EqualTo(new ParameterTypeSegment("dictionary", [KeyType, ValueType])));
        Assert.That(Instance, Is.Not.EqualTo(new ParameterTypeSegment(Identifier, [ValueType, KeyType])));
        Assert.That(Instance, Is.Not.EqualTo(new ParameterTypeSegment(Identifier, [KeyType])));
        Assert.That(Instance, Is.Not.EqualTo(new ParameterTypeSegment(Identifier, [KeyType, ValueType, ValueType])));
        Assert.That(Instance, Is.Not.EqualTo(new ParameterTypeSegment(Identifier, [KeyType, "system.string"])));
    }

    [Test]
    public void TestHashCodeNotEqual()
    {
        int HashCode = new ParameterTypeSegment(Identifier, [KeyType, ValueType]).GetHashCode();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(new ParameterTypeSegment("List", [KeyType, ValueType]).GetHashCode(), Is.Not.EqualTo(HashCode));
        Assert.That(new ParameterTypeSegment("dictionary", [KeyType, ValueType]).GetHashCode(), Is.Not.EqualTo(HashCode));
        Assert.That(new ParameterTypeSegment(Identifier, [KeyType, "System.Object"]).GetHashCode(), Is.Not.EqualTo(HashCode));
        Assert.That(new ParameterTypeSegment(Identifier, [KeyType, "system.string"]).GetHashCode(), Is.Not.EqualTo(HashCode));
        Assert.That(new ParameterTypeSegment(Identifier, [ValueType, KeyType]).GetHashCode(), Is.Not.EqualTo(HashCode));
        Assert.That(new ParameterTypeSegment(Identifier, [KeyType, ValueType, ValueType]).GetHashCode(), Is.Not.EqualTo(HashCode));
        Assert.That(new ParameterTypeSegment(Identifier, [KeyType]).GetHashCode(), Is.Not.EqualTo(HashCode));
        Assert.That(new ParameterTypeSegment(Identifier, []).GetHashCode(), Is.Not.EqualTo(HashCode));
    }

    [Test]
    public void TestHashCodeNotEqualToDerivedType()
    {
        ParameterTypeSegment Base = new(Identifier, [KeyType, ValueType]);
        ParameterTypeSegment Derived = new DerivedParameterTypeSegment(Identifier, [KeyType, ValueType]);

        Assert.That(Derived.GetHashCode(), Is.Not.EqualTo(Base.GetHashCode()));
    }

    [Test]
    public void TestNotEqualToDerivedType()
    {
        ParameterTypeSegment Base = new(Identifier, [KeyType, ValueType]);
        ParameterTypeSegment Derived = new DerivedParameterTypeSegment(Identifier, [KeyType, ValueType]);

        bool IsBaseEqualToDerived = Base.Equals(Derived);
        bool IsDerivedEqualToBase = Derived.Equals(Base);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsBaseEqualToDerived, Is.False);
        Assert.That(IsDerivedEqualToBase, Is.False);
    }

    [Test]
    public void TestNotEqualToNull()
    {
        ParameterTypeSegment Instance = new(Identifier, [KeyType]);
        ParameterTypeSegment NullInstance = Sample.CreateNull<ParameterTypeSegment>();

        bool IsEqual = Instance.Equals(NullInstance);

        Assert.That(IsEqual, Is.False);
    }
}
