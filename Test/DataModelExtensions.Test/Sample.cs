namespace CSharpV.Models.Test;

using System;
using System.Collections.Generic;

internal static class Sample
{
    public const string Namespace = "System";
    public const string OtherNamespace = "System.Text";
    public const string GenericNamespace = "System.Collections.Generic";
    public const string TypeName = "Int32";
    public const string GenericTypeName = "List`1";
    public const string MethodSignature = "Parse(System.String)";
    public const string DeclaringTypeParameterMethodSignature = "Add(`0)";
    public const string PropertySignature = "Count";
    public const string IndexerSignature = "Item(System.Int32)";
    public const string DeclaringTypeParameterIndexerSignature = "Item(`0)";
    public const string TypeSignature = "System.Int32";
    public const string GenericTypeSignature = "System.Collections.Generic.List`1";
    public const string Invalid = "not valid";
    public const int NegativeCount = -1;

    // The elements of a new array are null, and the compiler does not track that: this returns null as a non-nullable type without a diagnostic.
    public static T CreateNull<T>()
        where T : class
    {
        T[] Holder = new T[1];
        return Holder[0];
    }

    public static TypeSegment[] CreateSegments(string[] identifiers, int[] genericParameterCounts)
    {
        TypeSegment[] Segments = new TypeSegment[identifiers.Length];

        for (int i = 0; i < identifiers.Length; i++)
            Segments[i] = new(identifiers[i], genericParameterCounts[i]);

        return Segments;
    }

    public static ParameterTypeSegment[] CreateSingleSegment(string identifier, ReadOnlySpan<string> typeArguments)
        => [new(identifier, [.. typeArguments])];

    public static string[] CreateList(params IEnumerable<string> items)
        => [.. items];

    public static FullTypeName CreateFullTypeName(string typeName = "ArgumentException")
        => new(Namespace, typeName);

    public static FullMemberName CreateFullMemberName(string signature = MethodSignature)
        => new(Namespace, TypeName, signature);

    public static FullMemberName CreateGenericFullMemberName(string signature = DeclaringTypeParameterMethodSignature)
        => new(GenericNamespace, GenericTypeName, signature);

    public static Precondition CreatePrecondition(string condition = "value is not null")
        => new(condition, CreateFullTypeName("ArgumentNullException"), "The value is not null.", ConditionSource.Manual);

    public static Postcondition CreatePostcondition(string condition = "result >= 0")
        => new(condition, "The result is not negative.", ConditionSource.Manual);

    public static Invariant CreateInvariant(string condition = "MaxValue > 0")
        => new(condition, "The maximum value is positive.", ConditionSource.Manual);

    public static MemberContract CreateMemberContract()
        => new([CreatePrecondition()], [CreatePostcondition()], [CreateFullTypeName()], NoThrow: false);

    public static MethodContract CreateMethodContract(string signature = MethodSignature)
        => new(signature, InheritDoc: null, CreateMemberContract());

    public static MethodContract CreateInheritingMethodContract()
        => new(MethodSignature, CreateFullMemberName(), MemberContract.Empty);

    public static PropertyContract CreatePropertyContract(string signature = PropertySignature)
        => new(signature, InheritDoc: null, CreateMemberContract(), CreateMemberContract());

    public static PropertyContract CreateInheritingPropertyContract()
        => new(PropertySignature, CreateFullMemberName(PropertySignature), MemberContract.Empty, MemberContract.Empty);

    public static TypeContract CreateTypeContract(string signature = TypeSignature)
        => new(signature, [CreateInvariant()], [CreateMethodContract()], [CreatePropertyContract()]);

    public static TypeContract CreateGenericTypeContract()
        => new(GenericTypeSignature, [CreateInvariant()], [CreateMethodContract(DeclaringTypeParameterMethodSignature)], [CreatePropertyContract(DeclaringTypeParameterIndexerSignature)]);

    public static NamespaceContract CreateNamespaceContract(string @namespace = Namespace)
        => new(@namespace, [CreateTypeContract()]);

    public static AssemblyContract CreateAssemblyContract()
        => new("0123456789ABCDEF", "System.Runtime", "10.0.0.0", [CreateNamespaceContract()]);
}
