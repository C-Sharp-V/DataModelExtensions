namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <content>
/// Contains the methods for method signatures.
/// </content>
public static partial class StringFormatHelper
{
    private const string ConstructorName = "#ctor";
    private const char ParametersStart = '(';
    private const char ParametersEnd = ')';

    /// <summary>
    /// Returns a method signature built from an identifier, a number of type parameters and parameter types.
    /// </summary>
    /// <param name="identifier">The identifier, or <c>#ctor</c> for a constructor.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parameters">The parameter types.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    public static string ToMethodSignature(string identifier,
                                           int methodGenericParameterCount,
                                           IEnumerable<string> parameters,
                                           int declaringTypeGenericParameterCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        if (!IsConstructorName(identifier))
            ThrowIfInvalidIdentifier(identifier);
        else if (methodGenericParameterCount > 0)
            throw new ArgumentException("A constructor has no type parameters.", nameof(methodGenericParameterCount));

        List<string> ParameterList = [.. parameters];
        ThrowIfInvalidParameterTypeList(ParameterList, declaringTypeGenericParameterCount, methodGenericParameterCount, nameof(parameters));

        string TypeParameters = methodGenericParameterCount > 0 ? $"{DoubleBacktick}{methodGenericParameterCount}" : string.Empty;
        string Parameters = ParameterList.Count > 0 ? $"{ParametersStart}{string.Join(ListSeparator, ParameterList)}{ParametersEnd}" : string.Empty;

        return $"{identifier}{TypeParameters}{Parameters}";
    }

    /// <summary>
    /// Returns a method signature built from an identifier, a number of type parameters and parameter types.
    /// </summary>
    /// <param name="parts">The identifier, the number of type parameters of the method and the parameter types.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    public static string ToMethodSignature((string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) parts,
                                           int declaringTypeGenericParameterCount)
        => ToMethodSignature(parts.Identifier, parts.MethodGenericParameterCount, parts.Parameters, declaringTypeGenericParameterCount);

    /// <summary>
    /// Gets the identifier, the number of type parameters and the parameter types of a method signature.
    /// </summary>
    /// <param name="methodSignature">The method signature.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="parts">The identifier, the number of type parameters of the method and the parameter types upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="methodSignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseMethodSignature(string methodSignature,
                                               int declaringTypeGenericParameterCount,
                                               out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) parts)
    {
        ArgumentNullException.ThrowIfNull(methodSignature);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        if (TrySplitArguments(methodSignature, ParametersStart, ParametersEnd, out string MethodName, out List<string> ParameterList) &&
            TryParseMethodName(MethodName, out string Identifier, out int MethodGenericParameterCount) &&
            IsValidParameterTypeList(ParameterList, declaringTypeGenericParameterCount, MethodGenericParameterCount))
        {
            parts = (Identifier, MethodGenericParameterCount, ParameterList);
            return true;
        }

        parts = (string.Empty, 0, []);
        return false;
    }

    private static bool TryParseMethodName(string methodName, out string identifier, out int methodGenericParameterCount)
    {
        int BacktickIndex = methodName.IndexOf(DoubleBacktick, StringComparison.Ordinal);

        identifier = BacktickIndex < 0 ? methodName : methodName[..BacktickIndex];
        methodGenericParameterCount = 0;

        bool IsCountValid = BacktickIndex < 0 || TryParseNumber(methodName[(BacktickIndex + DoubleBacktick.Length)..], minimum: 1, out methodGenericParameterCount);
        bool IsIdentifierValid = IsConstructorName(identifier) ? methodGenericParameterCount == 0 : IdentifierHelper.IsValidIdentifier(identifier);

        return IsCountValid && IsIdentifierValid;
    }

    private static bool IsConstructorName(string identifier)
        => string.Equals(identifier, ConstructorName, StringComparison.Ordinal);
}
