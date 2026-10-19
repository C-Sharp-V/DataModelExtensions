namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class ExplicitImplementationNameTest
{
    private const string DisposableInterface = "System#IDisposable";
    private const string ComparerInterface = "System#Collections#Generic#IComparer{System#Collections#Generic#KeyValuePair{System#Int32,T}}";
    private const string EquatableInterface = "System#IEquatable{System#Collections#Generic#List{T}[,]}";
    private const string NestedInterface = "Ns#Host{System#String}#IInner{T}";

    [TestCase(DisposableInterface)]
    [TestCase(ComparerInterface)]
    [TestCase(EquatableInterface)]
    [TestCase(NestedInterface)]
    [TestCase("Ns#IGen")]
    [TestCase("IEquatable#IDisposable")]
    [TestCase("System#IEquatable{System#Int32?[]}")]
    [TestCase("System#IEquatable{System#ValueTuple{System#Int32,T}}")]
    [TestCase("System#IEquatable{System#String?}")]
    [TestCase("System#IEquatable{nint}")]
    [TestCase("System#IEquatable{System#Int32[][,]}")]
    [TestCase("System#IEquatable{System#Int32??}")]
    [TestCase("System#Collections#Generic#IComparer{System#Int32?}")]
    [TestCase("Ns#NonGenericOuter#IInner")]
    [TestCase("Ns#Outer{T}#Plain#IInner{U}")]
    [TestCase("System#IEquatable{Ns#Outer{T}#Inner}")]
    public void TestIsValidInterfaceName(string interfaceName)
        => Assert.That(StringFormatHelper.IsValidInterfaceName(interfaceName), Is.True);

    [TestCase("")]
    [TestCase("IDisposable")]
    [TestCase("T")]
    [TestCase("IEquatable{T}")]
    [TestCase("IEquatable{T}#IDisposable")]
    [TestCase("System#IDisposable?")]
    [TestCase("System#IDisposable[]")]
    [TestCase("System#")]
    [TestCase("#IDisposable")]
    [TestCase("System##IDisposable")]
    [TestCase("System.IDisposable")]
    [TestCase("System#IEquatable{}")]
    [TestCase("System#IEquatable{System#Int32")]
    [TestCase("System#IEquatable{System#Int32}}")]
    [TestCase("System#IEquatable{System#Int32,}")]
    [TestCase("System#IEquatable{,System#Int32}")]
    [TestCase("System#IEquatable{System#Int32, T}")]
    [TestCase("System#IEquatable{ System#Int32}")]
    [TestCase("System#IEquatable{System#Int32}x")]
    [TestCase("System#IEquatable{System#Int32}{System#Int32}")]
    [TestCase("System#IEquatable{`0}")]
    [TestCase("System#IEquatable{``0}")]
    [TestCase("System#IEquatable{System.Int32}")]
    [TestCase("System#IEquatable{System#Int32[0:]}")]
    [TestCase("System#IEquatable{System#Int32[0:,0:]}")]
    [TestCase("System#IEquatable{System#Int32*}")]
    [TestCase("System#IEquatable{System#Int32@}")]
    [TestCase("System#IEquatable{System#Int32[}")]
    [TestCase("System#IEquatable{System#Int32]}")]
    [TestCase("System#IEquatable{[]}")]
    [TestCase("System#IEquatable{List{T}}")]
    [TestCase("System#IEquatable{T{System#Int32}}")]
    [TestCase("System#IEquatable{1T}")]
    [TestCase("System#IEquatable{@T}")]
    [TestCase("System#IEquatable`1")]
    [TestCase("System#1IDisposable")]
    [TestCase(" System#IDisposable")]
    [TestCase("System#IDisposable ")]
    [TestCase("System#IDisposable#Dispose(System.Int32)")]
    public void TestIsValidInterfaceNameInvalid(string interfaceName)
        => Assert.That(StringFormatHelper.IsValidInterfaceName(interfaceName), Is.False);

    [Test]
    public void TestIsValidInterfaceNameNull()
    {
        string NullInterfaceName = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.IsValidInterfaceName(NullInterfaceName),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("interfaceName"));
    }

    [TestCase(DisposableInterface, "Dispose", ExpectedResult = "System#IDisposable#Dispose")]
    [TestCase(ComparerInterface, "Compare", ExpectedResult = $"{ComparerInterface}#Compare")]
    [TestCase(EquatableInterface, "Equals", ExpectedResult = $"{EquatableInterface}#Equals")]
    [TestCase(NestedInterface, "Run", ExpectedResult = $"{NestedInterface}#Run")]
    [TestCase("Ns#IConv{T}", "op_Implicit", ExpectedResult = "Ns#IConv{T}#op_Implicit")]
    public string TestTo(string interfaceName, string identifier)
        => StringFormatHelper.ToExplicitImplementationName(interfaceName, identifier);

    [TestCase(DisposableInterface, "Dispose", ExpectedResult = "System#IDisposable#Dispose")]
    [TestCase(NestedInterface, "Run", ExpectedResult = $"{NestedInterface}#Run")]
    public string TestToFromTuple(string interfaceName, string identifier)
        => StringFormatHelper.ToExplicitImplementationName((interfaceName, identifier));

    [TestCase("IDisposable")]
    [TestCase("T")]
    [TestCase("System#IDisposable?")]
    [TestCase("System#IEquatable{}")]
    [TestCase("System#IEquatable{`0}")]
    [TestCase("")]
    public void TestToInvalidInterfaceName(string interfaceName)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName(interfaceName, "Dispose"),
                    Throws.ArgumentException.With.Message.EqualTo($"'{interfaceName}' is not a valid interface name, or is nested too deeply. (Parameter 'interfaceName')"));
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName((interfaceName, "Dispose")),
                    Throws.ArgumentException.With.Message.EqualTo($"'{interfaceName}' is not a valid interface name, or is nested too deeply. (Parameter 'interfaceName')"));
    }

    [TestCase("1x")]
    [TestCase("a.b")]
    [TestCase("a#b")]
    [TestCase("@class")]
    [TestCase("#ctor")]
    [TestCase("M``1")]
    [TestCase("")]
    public void TestToInvalidIdentifier(string identifier)
    {
        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName(DisposableInterface, identifier),
                    Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'identifier')"));
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName((DisposableInterface, identifier)),
                    Throws.ArgumentException.With.Message.EqualTo($"'{identifier}' is not a valid identifier. (Parameter 'identifier')"));
    }

    [Test]
    public void TestToNullArguments()
    {
        string NullString = Sample.CreateNull<string>();

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName(NullString, "Dispose"),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("interfaceName"));
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName(DisposableInterface, NullString),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName((NullString, "Dispose")),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("interfaceName"));
        Assert.That(() => StringFormatHelper.ToExplicitImplementationName((DisposableInterface, NullString)),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("identifier"));
    }

    [TestCase("System#IDisposable#Dispose", DisposableInterface, "Dispose")]
    [TestCase($"{ComparerInterface}#Compare", ComparerInterface, "Compare")]
    [TestCase($"{EquatableInterface}#Equals", EquatableInterface, "Equals")]
    [TestCase($"{NestedInterface}#Run", NestedInterface, "Run")]
    [TestCase("Ns#IGen#G", "Ns#IGen", "G")]
    [TestCase("Ns#IConv{T}#op_Implicit", "Ns#IConv{T}", "op_Implicit")]
    public void TestTryParse(string explicitImplementationName, string interfaceName, string identifier)
    {
        bool IsValid = StringFormatHelper.TryParseExplicitImplementationName(explicitImplementationName, out (string InterfaceName, string Identifier) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.InterfaceName, Is.EqualTo(interfaceName));
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
    }

    [TestCase("")]
    [TestCase("Dispose")]
    [TestCase("#Dispose")]
    [TestCase("System#IDisposable#")]
    [TestCase("IDisposable#Dispose")]
    [TestCase("T#Dispose")]
    [TestCase("System#IDisposable#1Dispose")]
    [TestCase("System#IDisposable#Dispose ")]
    [TestCase("System#IDisposable?#Dispose")]
    [TestCase("System#IEquatable{}#Equals")]
    [TestCase("System#IEquatable{`0}#Equals")]
    [TestCase("System#IEquatable{T}")]
    [TestCase("System#IDisposable#Dispose``1")]
    [TestCase("System#IDisposable#Dispose()")]
    [TestCase("System.IDisposable#Dispose")]
    [TestCase("System#IDisposable.Dispose")]
    public void TestTryParseInvalid(string explicitImplementationName)
    {
        bool IsValid = StringFormatHelper.TryParseExplicitImplementationName(explicitImplementationName, out (string InterfaceName, string Identifier) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Parts.InterfaceName, Is.Empty);
        Assert.That(Parts.Identifier, Is.Empty);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullExplicitImplementationName = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseExplicitImplementationName(NullExplicitImplementationName, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("explicitImplementationName"));
    }

    [TestCase("System#IDisposable#Dispose")]
    [TestCase($"{ComparerInterface}#Compare")]
    [TestCase($"{EquatableInterface}#Equals")]
    [TestCase($"{NestedInterface}#Run")]
    public void TestParseThenBuild(string explicitImplementationName)
    {
        bool IsValid = StringFormatHelper.TryParseExplicitImplementationName(explicitImplementationName, out (string InterfaceName, string Identifier) Parts);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToExplicitImplementationName(Parts);

        Assert.That(Result, Is.EqualTo(explicitImplementationName));
    }

    [TestCase(ComparerInterface, "Compare")]
    [TestCase(NestedInterface, "Run")]
    public void TestBuildThenParse(string interfaceName, string identifier)
    {
        string ExplicitImplementationName = StringFormatHelper.ToExplicitImplementationName(interfaceName, identifier);

        bool IsValid = StringFormatHelper.TryParseExplicitImplementationName(ExplicitImplementationName, out (string InterfaceName, string Identifier) Parts);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Parts.InterfaceName, Is.EqualTo(interfaceName));
        Assert.That(Parts.Identifier, Is.EqualTo(identifier));
    }
}
