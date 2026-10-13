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
    /// <exception cref="ArgumentNullException"><paramref name="identifier"/> or <paramref name="parameters"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="identifier"/> is neither a valid identifier nor <c>#ctor</c>, <paramref name="identifier"/> is <c>#ctor</c> and <paramref name="methodGenericParameterCount"/> is greater than zero, or <paramref name="parameters"/> contains a <see langword="null"/> element or a string that is not a valid parameter type.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="methodGenericParameterCount"/> or <paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    public static string ToMethodSignature(string identifier,
                                           int methodGenericParameterCount,
                                           IEnumerable<string> parameters,
                                           int declaringTypeGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        if (!IsConstructorName(identifier))
            ThrowIfInvalidIdentifier(identifier);
        else if (methodGenericParameterCount > 0)
            throw new ArgumentException("A constructor has no type parameters.", nameof(methodGenericParameterCount));

        List<string> ParameterList = [.. parameters];
        ThrowIfContainsNull(ParameterList, nameof(parameters));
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
    /// <exception cref="ArgumentNullException">The identifier or the parameter types in <paramref name="parts"/> are <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The identifier in <paramref name="parts"/> is neither a valid identifier nor <c>#ctor</c>, it is <c>#ctor</c> and the number of type parameters in <paramref name="parts"/> is greater than zero, or the parameter types in <paramref name="parts"/> contain a <see langword="null"/> element or a string that is not a valid parameter type.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The number of type parameters in <paramref name="parts"/>, or <paramref name="declaringTypeGenericParameterCount"/>, is negative.</exception>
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
    /// <exception cref="ArgumentNullException"><paramref name="methodSignature"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    public static bool TryParseMethodSignature(string methodSignature,
                                               int declaringTypeGenericParameterCount,
                                               out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) parts)
    {
        ArgumentNullException.ThrowIfNull(methodSignature);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        SplitArguments(methodSignature, ParametersStart, ParametersEnd, out string MethodName, out List<string> ParameterList);

        if (!TryParseMethodName(MethodName, out string Identifier, out int MethodGenericParameterCount))
        {
            parts = (string.Empty, 0, []);
            return false;
        }

        if (!IsValidParameterTypeList(ParameterList, declaringTypeGenericParameterCount, MethodGenericParameterCount))
        {
            parts = (string.Empty, 0, []);
            return false;
        }

        parts = (Identifier, MethodGenericParameterCount, ParameterList);
        return true;
    }

    private static bool TryParseMethodName(string methodName, out string identifier, out int methodGenericParameterCount)
    {
        bool IsGeneric = IsGenericMethodName(methodName, out int BacktickIndex);

        identifier = IsGeneric ? methodName[..BacktickIndex] : methodName;
        methodGenericParameterCount = 0;

        bool IsCountValid = !IsGeneric || TryParseNumber(methodName[(BacktickIndex + DoubleBacktick.Length)..], minimum: 1, out methodGenericParameterCount);
        bool IsIdentifierValid = IsConstructorName(identifier) ? methodGenericParameterCount == 0 : IdentifierHelper.IsValidIdentifier(identifier);

        return IsCountValid && IsIdentifierValid;
    }

    private static bool IsConstructorName(string identifier)
        => string.Equals(identifier, ConstructorName, StringComparison.Ordinal);

    private static bool IsGenericMethodName(string methodName, out int backtickIndex)
    {
        backtickIndex = methodName.IndexOf(DoubleBacktick, StringComparison.Ordinal);

        // Stryker disable once Equality : an index of zero leaves an empty identifier, which is rejected either way.
        return backtickIndex >= 0;
    }
}
