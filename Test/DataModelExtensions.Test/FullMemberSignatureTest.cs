namespace CSharpV.Models.Test;

using System;
using NUnit.Framework;

[TestFixture]
internal class FullMemberSignatureTest
{
    [TestCase("System", "Int32", "Parse(System.String)", ExpectedResult = "System.Int32.Parse(System.String)")]
    [TestCase("System", "Object", "GetHashCode", ExpectedResult = "System.Object.GetHashCode")]
    [TestCase("System", "Object", "#ctor", ExpectedResult = "System.Object.#ctor")]
    [TestCase("System", "String", "#ctor(System.Char,System.Int32)", ExpectedResult = "System.String.#ctor(System.Char,System.Int32)")]
    [TestCase("System", "Activator", "CreateInstance``1", ExpectedResult = "System.Activator.CreateInstance``1")]
    [TestCase("System.Collections.Generic", "List`1", "Add(`0)", ExpectedResult = "System.Collections.Generic.List`1.Add(`0)")]
    [TestCase("System.Collections.Generic", "Dictionary`2", "Add(`0,`1)", ExpectedResult = "System.Collections.Generic.Dictionary`2.Add(`0,`1)")]
    [TestCase("System.Collections.Generic", "List`1", "ConvertAll``1(System.Converter{`0,``0})", ExpectedResult = "System.Collections.Generic.List`1.ConvertAll``1(System.Converter{`0,``0})")]
    [TestCase("System.Collections.Generic", "List`1", "Item(System.Int32)", ExpectedResult = "System.Collections.Generic.List`1.Item(System.Int32)")]
    [TestCase("System.Collections.Generic", "List`1", "Count", ExpectedResult = "System.Collections.Generic.List`1.Count")]
    [TestCase("Ns", "Money", "op_Implicit", ExpectedResult = "Ns.Money.op_Implicit")]
    public string TestTo(string @namespace, string typeName, string signature)
        => StringFormatHelper.ToFullMemberSignature(new FullMemberName(@namespace, typeName, signature));

    [TestCase("not valid", "Int32", "Parse(System.String)")]
    [TestCase("System.", "Int32", "Parse(System.String)")]
    [TestCase("System", "not valid", "Parse(System.String)")]
    [TestCase("System", "System.Int32", "Parse(System.String)")]
    [TestCase("System", "List`0", "Parse(System.String)")]
    [TestCase("System", "Int32", "not valid")]
    [TestCase("System", "Int32", "Parse()")]
    [TestCase("System", "Int32", "Int32.Parse(System.String)")]
    [TestCase("System", "Int32", "Add(`0)")]
    [TestCase("System.Collections.Generic", "List`1", "Add(`1)")]
    [TestCase("System.Collections.Generic", "List`1", "Convert``1(``1)")]
    public void TestToInvalid(string @namespace, string typeName, string signature)
    {
        FullMemberName Instance = new(@namespace, typeName, signature);

        Assert.That(() => StringFormatHelper.ToFullMemberSignature(Instance),
                    Throws.ArgumentException.With.Message.EqualTo("The full name of the member is not valid. (Parameter 'fullMemberName')"));
    }

    [Test]
    public void TestToEmptyMembers()
    {
        FullMemberName EmptyNamespace = new(string.Empty, Sample.TypeName, Sample.MethodSignature);
        FullMemberName EmptyTypeName = new(Sample.Namespace, string.Empty, Sample.MethodSignature);
        FullMemberName EmptySignature = new(Sample.Namespace, Sample.TypeName, string.Empty);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(() => StringFormatHelper.ToFullMemberSignature(EmptyNamespace), Throws.ArgumentException.With.Message.EqualTo("The full name of the member is not valid. (Parameter 'fullMemberName')"));
        Assert.That(() => StringFormatHelper.ToFullMemberSignature(EmptyTypeName), Throws.ArgumentException.With.Message.EqualTo("The full name of the member is not valid. (Parameter 'fullMemberName')"));
        Assert.That(() => StringFormatHelper.ToFullMemberSignature(EmptySignature), Throws.ArgumentException.With.Message.EqualTo("The full name of the member is not valid. (Parameter 'fullMemberName')"));
    }

    [Test]
    public void TestToNull()
    {
        FullMemberName NullFullMemberName = Sample.CreateNull<FullMemberName>();

        Assert.That(() => StringFormatHelper.ToFullMemberSignature(NullFullMemberName),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("fullMemberName"));
    }

    [TestCase("System.Int32.Parse(System.String)", "System", "Int32", "Parse(System.String)")]
    [TestCase("System.Object.GetHashCode", "System", "Object", "GetHashCode")]
    [TestCase("System.Object.#ctor", "System", "Object", "#ctor")]
    [TestCase("System.String.#ctor(System.Char,System.Int32)", "System", "String", "#ctor(System.Char,System.Int32)")]
    [TestCase("System.Activator.CreateInstance``1", "System", "Activator", "CreateInstance``1")]
    [TestCase("System.Text.StringBuilder.Append(System.String)", "System.Text", "StringBuilder", "Append(System.String)")]
    [TestCase("System.Collections.Generic.List`1.Add(`0)", "System.Collections.Generic", "List`1", "Add(`0)")]
    [TestCase("System.Collections.Generic.Dictionary`2.Add(`0,`1)", "System.Collections.Generic", "Dictionary`2", "Add(`0,`1)")]
    [TestCase("System.Collections.Generic.List`1.ConvertAll``1(System.Converter{`0,``0})", "System.Collections.Generic", "List`1", "ConvertAll``1(System.Converter{`0,``0})")]
    [TestCase("System.Int32.TryParse(System.String,System.Int32@)", "System", "Int32", "TryParse(System.String,System.Int32@)")]
    [TestCase("System.Array.Copy(System.Byte*,System.Int32[0:,0:][])", "System", "Array", "Copy(System.Byte*,System.Int32[0:,0:][])")]
    [TestCase("System.Collections.Generic.List`1.Fill(`0[0:,0:]@)", "System.Collections.Generic", "List`1", "Fill(`0[0:,0:]@)")]
    [TestCase("A.B.C", "A", "B", "C")]
    [TestCase("System.List`1.Int32.Parse(System.String)", "System", "List`1.Int32", "Parse(System.String)")]
    [TestCase("Ns.Money.#cctor", "Ns", "Money", "#cctor")]
    [TestCase("Ns.Money.op_Implicit(Ns.Money)~System.Decimal", "Ns", "Money", "op_Implicit(Ns.Money)~System.Decimal")]
    [TestCase("Ns.Money.op_Explicit(System.Decimal)~Ns.Money", "Ns", "Money", "op_Explicit(System.Decimal)~Ns.Money")]
    [TestCase("Ns.Outer`1.Inner`1.InnerMethod``1(`0,`1,``0,Ns.Outer{`1}.Inner{`0})", "Ns", "Outer`1.Inner`1", "InnerMethod``1(`0,`1,``0,Ns.Outer{`1}.Inner{`0})")]
    [TestCase("Ns.Outer`1.Inner`1.Deepest.#ctor(`0,`1)", "Ns", "Outer`1.Inner`1.Deepest", "#ctor(`0,`1)")]
    [TestCase("Ns.Outer`1.OuterMethod(`0,Ns.Outer{`0}.Inner{System.Int32},Ns.Outer{`0}.Inner{`0}.Deepest)", "Ns", "Outer`1", "OuterMethod(`0,Ns.Outer{`0}.Inner{System.Int32},Ns.Outer{`0}.Inner{`0}.Deepest)")]
    [TestCase("Ns.NonGenericOuter.Nested.M(System.Collections.Generic.Dictionary{System.Int32,System.String}.KeyCollection)", "Ns.NonGenericOuter", "Nested", "M(System.Collections.Generic.Dictionary{System.Int32,System.String}.KeyCollection)")]
    [TestCase("Ns.Coll`1.System#IDisposable#Dispose", "Ns", "Coll`1", "System#IDisposable#Dispose")]
    [TestCase("Ns.GenImpl.Ns#IGen#G``1(``0)", "Ns", "GenImpl", "Ns#IGen#G``1(``0)")]
    [TestCase("Ns.Many`1.System#Collections#Generic#IComparer{System#Int32?}#Compare(System.Nullable{System.Int32},System.Nullable{System.Int32})", "Ns", "Many`1", "System#Collections#Generic#IComparer{System#Int32?}#Compare(System.Nullable{System.Int32},System.Nullable{System.Int32})")]
    [TestCase("Ns.Many`1.System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals(System.Collections.Generic.List{`0}[0:,0:])", "Ns", "Many`1", "System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals(System.Collections.Generic.List{`0}[0:,0:])")]
    [TestCase("Ns.Many`1.Ns#Host{System#String}#IInner{T}#Run(`0)", "Ns", "Many`1", "Ns#Host{System#String}#IInner{T}#Run(`0)")]
    [TestCase("System.Collections.Generic.List`1.Item(`0)", "System.Collections.Generic", "List`1", "Item(`0)")]
    [TestCase("System.Collections.Generic.List`1.Count", "System.Collections.Generic", "List`1", "Count")]
    [TestCase("Ns.Money.op_Implicit", "Ns", "Money", "op_Implicit")]
    [TestCase("Ns.Money.op_Implicit(Ns.Money)", "Ns", "Money", "op_Implicit(Ns.Money)")]
    [TestCase("Ns.Coll`1.System#Collections#IList#Item(System.Int32)", "Ns", "Coll`1", "System#Collections#IList#Item(System.Int32)")]
    public void TestTryParse(string fullMemberSignature, string @namespace, string typeName, string signature)
    {
        bool IsValid = StringFormatHelper.TryParseFullMemberSignature(fullMemberSignature, out FullMemberName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Result.Namespace, Is.EqualTo(@namespace));
        Assert.That(Result.TypeName, Is.EqualTo(typeName));
        Assert.That(Result.Signature, Is.EqualTo(signature));
    }

    [Test]
    public void TestTryParseSpecificationExample()
    {
        const string Namespace = "System.Collections.Generic";
        const string TypeName = "List`1";
        const string Signature = "Add(`0)";
        const string FullMemberSignature = $"{Namespace}.{TypeName}.{Signature}";

        bool IsValid = StringFormatHelper.TryParseFullMemberSignature(FullMemberSignature, out FullMemberName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Result.Namespace, Is.EqualTo(Namespace));
        Assert.That(Result.TypeName, Is.EqualTo(TypeName));
        Assert.That(Result.Signature, Is.EqualTo(Signature));
    }

    [TestCase("System.Collections.Generic.List`1.Add(`0)", ExpectedResult = true)]
    [TestCase("System.Collections.Generic.List`1.Add(`1)", ExpectedResult = false)]
    [TestCase("System.Collections.Generic.Dictionary`2.Add(`1)", ExpectedResult = true)]
    [TestCase("System.Collections.Generic.Dictionary`2.Add(`2)", ExpectedResult = false)]
    [TestCase("System.Int32.Add(`0)", ExpectedResult = false)]
    [TestCase("Ns.Outer`1.Inner`1.Run(`1)", ExpectedResult = true)]
    [TestCase("Ns.Outer`1.Inner`1.Run(`2)", ExpectedResult = false)]
    [TestCase("Ns.Outer`1.Inner`1.Deepest.Run(`1)", ExpectedResult = true)]
    [TestCase("Ns.Outer`1.Plain.Inner`2.Run(`2)", ExpectedResult = true)]
    [TestCase("Ns.Outer`1.Plain.Inner`2.Run(`3)", ExpectedResult = false)]
    [TestCase("Ns.Money`1.op_Implicit(Ns.Money)~`0", ExpectedResult = true)]
    [TestCase("Ns.Money.op_Implicit(Ns.Money)~`0", ExpectedResult = false)]
    [TestCase("Ns.Coll`1.Item(`0)", ExpectedResult = true)]
    [TestCase("Ns.Coll.Item(`0)", ExpectedResult = false)]
    public bool TestTryParseUsesTypeNameCount(string fullMemberSignature)
        => StringFormatHelper.TryParseFullMemberSignature(fullMemberSignature, out _);

    [TestCase("Parse")]
    [TestCase("Parse(System.String)")]
    [TestCase("(System.Int32.Parse)")]
    [TestCase("Int32.Parse")]
    [TestCase("Int32.Parse(System.String)")]
    [TestCase(".Int32.Parse(System.String)")]
    [TestCase("System..Parse(System.String)")]
    [TestCase("System.Int32.")]
    [TestCase("System.Int32.(System.String)")]
    [TestCase("System.Int32..Parse(System.String)")]
    [TestCase("not valid.Int32.Parse(System.String)")]
    [TestCase("System.not valid.Parse(System.String)")]
    [TestCase("System.Int32.not valid")]
    [TestCase(" System.Int32.Parse(System.String)")]
    [TestCase("System.Int32.Parse(System.String) ")]
    [TestCase("System.Int32`0.Parse(System.String)")]
    [TestCase("System.Int32.Parse()")]
    [TestCase("System.Int32.Parse(System.String")]
    [TestCase("System.Int32.Parse(String)")]
    [TestCase("System.Int32.Parse``1(``1)")]
    [TestCase("System.Int32.#ctor``1")]
    [TestCase("System.Int32.#cctor()")]
    [TestCase("Ns.Money.op_Implicit(Ns.Money)~")]
    [TestCase("Ns.Money.Parse(System.String)~System.Int32")]
    [TestCase("Ns.Outer`1.Inner.Run(`1)")]
    [TestCase("Ns.Outer.Inner`1.Run(`1)")]
    [TestCase("Ns.Coll`1.IDisposable#Dispose")]
    [TestCase("Ns.Coll`1.System#IEquatable{`0}#Equals(`0)")]
    [TestCase("Ns.Coll`1.Item(``0)")]
    [TestCase("Ns.Money.op_Implicit~")]
    [TestCase(".Parse")]
    [TestCase("Ns.Type.")]
    [TestCase(".")]
    public void TestTryParseInvalid(string fullMemberSignature)
    {
        bool IsValid = StringFormatHelper.TryParseFullMemberSignature(fullMemberSignature, out FullMemberName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Result.Namespace, Is.Empty);
        Assert.That(Result.TypeName, Is.Empty);
        Assert.That(Result.Signature, Is.Empty);
    }

    [Test]
    public void TestTryParseEmpty()
    {
        bool IsValid = StringFormatHelper.TryParseFullMemberSignature(string.Empty, out FullMemberName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.False);
        Assert.That(Result.Namespace, Is.Empty);
        Assert.That(Result.TypeName, Is.Empty);
        Assert.That(Result.Signature, Is.Empty);
    }

    [Test]
    public void TestTryParseNull()
    {
        string NullFullMemberSignature = Sample.CreateNull<string>();

        Assert.That(() => StringFormatHelper.TryParseFullMemberSignature(NullFullMemberSignature, out _),
                    Throws.ArgumentNullException.With.Property(nameof(ArgumentNullException.ParamName)).EqualTo("fullMemberSignature"));
    }

    [TestCase("System.Int32.Parse(System.String)")]
    [TestCase("System.Object.GetHashCode")]
    [TestCase("System.Object.#ctor")]
    [TestCase("System.Activator.CreateInstance``1")]
    [TestCase("System.Collections.Generic.List`1.Add(`0)")]
    [TestCase("System.Collections.Generic.List`1.ConvertAll``1(System.Converter{`0,``0})")]
    [TestCase("Ns.Money.#cctor")]
    [TestCase("Ns.Money.op_Implicit(Ns.Money)~System.Decimal")]
    [TestCase("Ns.Outer`1.Inner`1.Deepest.#ctor(`0,`1)")]
    [TestCase("Ns.Many`1.Ns#Host{System#String}#IInner{T}#Run(`0)")]
    [TestCase("System.Collections.Generic.List`1.Item(`0)")]
    [TestCase("Ns.Money.op_Implicit")]
    public void TestParseThenBuild(string fullMemberSignature)
    {
        bool IsValid = StringFormatHelper.TryParseFullMemberSignature(fullMemberSignature, out FullMemberName Parsed);
        Assert.That(IsValid, Is.True);

        string Result = StringFormatHelper.ToFullMemberSignature(Parsed);

        Assert.That(Result, Is.EqualTo(fullMemberSignature));
    }

    [TestCase("System", "Int32", "Parse(System.String)")]
    [TestCase("System", "Object", "#ctor")]
    [TestCase("System", "Activator", "CreateInstance``1")]
    [TestCase("System.Collections.Generic", "List`1", "Add(`0)")]
    [TestCase("System.Collections.Generic", "List`1", "ConvertAll``1(System.Converter{`0,``0})")]
    public void TestBuildThenParse(string @namespace, string typeName, string signature)
    {
        FullMemberName Instance = new(@namespace, typeName, signature);
        string FullMemberSignature = StringFormatHelper.ToFullMemberSignature(Instance);

        bool IsValid = StringFormatHelper.TryParseFullMemberSignature(FullMemberSignature, out FullMemberName Result);

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(IsValid, Is.True);
        Assert.That(Result.Namespace, Is.EqualTo(@namespace));
        Assert.That(Result.TypeName, Is.EqualTo(typeName));
        Assert.That(Result.Signature, Is.EqualTo(signature));
    }
}
