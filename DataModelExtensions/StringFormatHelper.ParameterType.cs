namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <content>
/// Contains the methods for parameter types.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Gets the greatest nesting depth accepted in a parameter type.
    /// </summary>
    public static int MaxNestingDepth { get; internal set; } = 64;

    /// <summary>
    /// Returns the parameter type that refers to a type parameter of the declaring type.
    /// </summary>
    /// <param name="typeParameterIndex">The index of the type parameter.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    public static string ToDeclaringTypeParameterType(int typeParameterIndex, int declaringTypeGenericParameterCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(typeParameterIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(typeParameterIndex, declaringTypeGenericParameterCount);

        return $"{Backtick}{typeParameterIndex}";
    }

    /// <summary>
    /// Returns the parameter type that refers to a type parameter of the method.
    /// </summary>
    /// <param name="typeParameterIndex">The index of the type parameter.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    public static string ToMethodParameterType(int typeParameterIndex, int methodGenericParameterCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(typeParameterIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(typeParameterIndex, methodGenericParameterCount);

        return $"{DoubleBacktick}{typeParameterIndex}";
    }

    /// <summary>
    /// Returns a parameter type built from a namespace qualified name, an identifier and type arguments.
    /// </summary>
    /// <param name="namespaceQualifiedName">The namespace qualified name.</param>
    /// <param name="identifier">The identifier.</param>
    /// <param name="parameters">The type arguments.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    public static string ToParameterType(string namespaceQualifiedName,
                                         string identifier,
                                         IEnumerable<string> parameters,
                                         int declaringTypeGenericParameterCount,
                                         int methodGenericParameterCount)
    {
        ThrowIfInvalidNamespace(namespaceQualifiedName);
        ThrowIfInvalidIdentifier(identifier);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        List<string> TypeArgumentList = [.. parameters];
        ThrowIfInvalidTypeArgumentList(TypeArgumentList, declaringTypeGenericParameterCount, methodGenericParameterCount, nameof(parameters));

        string TypeArguments = TypeArgumentList.Count > 0
            ? $"{TypeArgumentsStart}{string.Join(ListSeparator, TypeArgumentList)}{TypeArgumentsEnd}"
            : string.Empty;

        return $"{namespaceQualifiedName}{Separator}{identifier}{TypeArguments}";
    }

    /// <summary>
    /// Returns a parameter type built from either a type parameter index, or a namespace qualified name, an identifier and type arguments.
    /// </summary>
    /// <param name="parts">The type parameter index, the numbers of type parameters of the declaring type and of the method, the namespace qualified name, the identifier and the type arguments.</param>
    public static string ToParameterType((int TypeParameterIndex,
                                          int DeclaringTypeGenericParameterCount,
                                          int MethodGenericParameterCount,
                                          string NamespaceQualifiedName,
                                          string Identifier,
                                          IEnumerable<string> Parameters) parts)
    {
        if (parts.TypeParameterIndex < 0)
        {
            return ToParameterType(parts.NamespaceQualifiedName,
                                   parts.Identifier,
                                   parts.Parameters,
                                   parts.DeclaringTypeGenericParameterCount,
                                   parts.MethodGenericParameterCount);
        }

        bool IsDeclaringTypeParameter = parts.DeclaringTypeGenericParameterCount > 0;
        bool IsMethodParameter = parts.MethodGenericParameterCount > 0;

        return (IsDeclaringTypeParameter, IsMethodParameter) switch
        {
            (true, false) => ToDeclaringTypeParameterType(parts.TypeParameterIndex, parts.DeclaringTypeGenericParameterCount),
            (false, true) => ToMethodParameterType(parts.TypeParameterIndex, parts.MethodGenericParameterCount),
            _ => throw new ArgumentException("A type parameter index requires exactly one of the two numbers of type parameters to be greater than zero.", nameof(parts)),
        };
    }

    /// <summary>
    /// Gets either the type parameter index, or the namespace qualified name, the identifier and the type arguments of a parameter type.
    /// </summary>
    /// <param name="parameterType">The parameter type.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parts">The type parameter indexes, the namespace qualified name, the identifier and the type arguments upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="parameterType"/> is valid; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseParameterType(string parameterType,
                                             int declaringTypeGenericParameterCount,
                                             int methodGenericParameterCount,
                                             out (int DeclaringTypeParameterIndex,
                                                  int MethodTypeParameterIndex,
                                                  string NamespaceQualifiedName,
                                                  string Identifier,
                                                  IEnumerable<string> Parameters) parts)
    {
        ArgumentNullException.ThrowIfNull(parameterType);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        return TryParseParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth, out parts);
    }

    private static bool TryParseParameterType(string parameterType,
                                              int declaringTypeGenericParameterCount,
                                              int methodGenericParameterCount,
                                              int maxNestingDepth,
                                              out (int DeclaringTypeParameterIndex,
                                                   int MethodTypeParameterIndex,
                                                   string NamespaceQualifiedName,
                                                   string Identifier,
                                                   IEnumerable<string> Parameters) parts)
    {
        parts = (0, 0, string.Empty, string.Empty, []);

        if (parameterType.StartsWith(DoubleBacktick, StringComparison.Ordinal))
        {
            if (!TryParseTypeParameterIndex(parameterType[DoubleBacktick.Length..], methodGenericParameterCount, out int MethodTypeParameterIndex))
                return false;

            parts = (IgnoredValue, MethodTypeParameterIndex, string.Empty, string.Empty, []);
            return true;
        }

        if (parameterType.StartsWith(Backtick))
        {
            if (!TryParseTypeParameterIndex(parameterType[1..], declaringTypeGenericParameterCount, out int DeclaringTypeParameterIndex))
                return false;

            parts = (DeclaringTypeParameterIndex, IgnoredValue, string.Empty, string.Empty, []);
            return true;
        }

        if (!TrySplitArguments(parameterType, TypeArgumentsStart, TypeArgumentsEnd, out string Head, out List<string> TypeArgumentList) ||
            !TrySplitNamespace(Head, out string NamespaceQualifiedName, out string Identifier) ||
            !IdentifierHelper.IsValidIdentifier(Identifier) ||
            !IsValidTypeArgumentList(TypeArgumentList, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth))
        {
            return false;
        }

        parts = (IgnoredValue, IgnoredValue, NamespaceQualifiedName, Identifier, TypeArgumentList);
        return true;
    }

    // Type arguments add one level to the nesting depth of the parameter type that contains them, so they are validated with a limit one level lower.
    private static bool IsValidTypeArgumentList(List<string> typeArgumentList,
                                                int declaringTypeGenericParameterCount,
                                                int methodGenericParameterCount,
                                                int maxNestingDepth)
        => typeArgumentList.Count == 0 ||
           (maxNestingDepth > 0 &&
            typeArgumentList.TrueForAll(p => TryParseParameterType(p, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth - 1, out _)));

    private static void ThrowIfInvalidTypeArgumentList(List<string> typeArgumentList,
                                                       int declaringTypeGenericParameterCount,
                                                       int methodGenericParameterCount,
                                                       string parameterName)
    {
        if (!IsValidTypeArgumentList(typeArgumentList, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth))
            throw new ArgumentException($"'{string.Join(ListSeparator, typeArgumentList)}' contains a parameter type that is invalid or nested too deeply.", parameterName);
    }

    private static bool TryParseTypeParameterIndex(string text, int genericParameterCount, out int typeParameterIndex)
        => TryParseNumber(text, minimum: 0, out typeParameterIndex) && typeParameterIndex < genericParameterCount;
}
