namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using CSharpV.StrykerTools;

/// <content>
/// Contains the methods for method signatures.
/// </content>
public static partial class StringFormatHelper
{
    private const string ConstructorName = "#ctor";
    private const string StaticConstructorName = "#cctor";
    private const char ParametersStart = '(';
    private const char ParametersEnd = ')';
    private const char ReturnTypeStart = '~';
    private static readonly string[] ConversionOperatorNames = ["op_Implicit", "op_Explicit", "op_CheckedExplicit"];

    /// <summary>
    /// Returns a method signature built from an identifier, a number of type parameters, parameters and, for a conversion operator, a return type.
    /// </summary>
    /// <param name="identifier">The identifier, <c>#ctor</c> for a constructor, <c>#cctor</c> for a static constructor, or an explicit implementation name.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parameters">The parameters.</param>
    /// <param name="returnType">The return type of a conversion operator, or the empty string for any other method.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <exception cref="ArgumentNullException"><paramref name="identifier"/> or <paramref name="returnType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="methodGenericParameterCount"/> or <paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    /// <precondition cref="ArgumentException" condition="StringFormatHelper.IsValidMethodSignature(identifier, methodGenericParameterCount, parameters, returnType, declaringTypeGenericParameterCount)"><paramref name="identifier"/> is not valid, <paramref name="identifier"/> is <c>#ctor</c> or <c>#cctor</c> and <paramref name="methodGenericParameterCount"/> is greater than zero, <paramref name="identifier"/> is <c>#cctor</c> and <paramref name="parameters"/> is not empty, <paramref name="parameters"/> contains a <see langword="null"/> element or a string that is not a valid parameter, or <paramref name="returnType"/> is not a valid parameter type for a conversion operator, or not the empty string for any other method.</precondition>
    public static string ToMethodSignature(string identifier,
                                           int methodGenericParameterCount,
                                           ReadOnlySpan<string> parameters,
                                           string returnType,
                                           int declaringTypeGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(identifier);
        ArgumentNullException.ThrowIfNull(returnType);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        ThrowIfInvalidMethodIdentifier(identifier, methodGenericParameterCount);
        ThrowIfContainsNull(parameters, nameof(parameters));
        ThrowIfInvalidParameterList(parameters, declaringTypeGenericParameterCount, methodGenericParameterCount, nameof(parameters));

        if (!IsValidStaticConstructorParameterList(identifier, parameters))
            throw new ArgumentException("A static constructor has no parameters.", nameof(parameters));

        ThrowIfInvalidReturnType(identifier, returnType, declaringTypeGenericParameterCount, methodGenericParameterCount);

        string TypeParameters = methodGenericParameterCount > 0 ? $"{DoubleBacktick}{methodGenericParameterCount}" : string.Empty;
        string Parameters = parameters.Length > 0 ? $"{ParametersStart}{string.Join(ListSeparator, parameters.ToArray())}{ParametersEnd}" : string.Empty;
        string ReturnType = returnType.Length > 0 ? $"{ReturnTypeStart}{returnType}" : string.Empty;

        return $"{identifier}{TypeParameters}{Parameters}{ReturnType}";
    }

    /// <summary>
    /// Returns a method signature built from an identifier, a number of type parameters, parameters and, for a conversion operator, a return type.
    /// </summary>
    /// <param name="parts">The identifier, the number of type parameters of the method, the parameters and the return type.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <exception cref="ArgumentNullException">The identifier or the return type in <paramref name="parts"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The number of type parameters in <paramref name="parts"/>, or <paramref name="declaringTypeGenericParameterCount"/>, is negative.</exception>
    /// <precondition cref="ArgumentException" condition="StringFormatHelper.IsValidMethodSignature(parts.Identifier, parts.MethodGenericParameterCount, parts.Parameters.AsSpan(), parts.ReturnType, declaringTypeGenericParameterCount)">The values in <paramref name="parts"/> are not valid, as specified for <see cref="ToMethodSignature(string, int, ReadOnlySpan{string}, string, int)"/>.</precondition>
    public static string ToMethodSignature((string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) parts,
                                           int declaringTypeGenericParameterCount)
        => ToMethodSignature(parts.Identifier, parts.MethodGenericParameterCount, parts.Parameters.AsSpan(), parts.ReturnType, declaringTypeGenericParameterCount);

    /// <summary>
    /// Checks whether values are valid for <see cref="ToMethodSignature(string, int, ReadOnlySpan{string}, string, int)"/>.
    /// </summary>
    /// <param name="identifier">The identifier, <c>#ctor</c> for a constructor, <c>#cctor</c> for a static constructor, or an explicit implementation name.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parameters">The parameters.</param>
    /// <param name="returnType">The return type of a conversion operator, or the empty string for any other method.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <returns><see langword="true"/> if <paramref name="identifier"/> is valid, has no type parameters if it is <c>#ctor</c> or <c>#cctor</c> and no parameters if it is <c>#cctor</c>, <paramref name="parameters"/> contains only valid parameters, and <paramref name="returnType"/> is a valid parameter type for a conversion operator, or the empty string for any other method; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="identifier"/> or <paramref name="returnType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="methodGenericParameterCount"/> or <paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    public static bool IsValidMethodSignature(string identifier,
                                              int methodGenericParameterCount,
                                              ReadOnlySpan<string> parameters,
                                              string returnType,
                                              int declaringTypeGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(identifier);
        ArgumentNullException.ThrowIfNull(returnType);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        return IsValidMethodName(identifier, methodGenericParameterCount) &&
               IsValidParameterList(parameters, declaringTypeGenericParameterCount, methodGenericParameterCount) &&
               IsValidStaticConstructorParameterList(identifier, parameters) &&
               IsValidReturnType(identifier, returnType.Length > 0, returnType, declaringTypeGenericParameterCount, methodGenericParameterCount);
    }

    /// <summary>
    /// Gets the identifier, the number of type parameters, the parameters and the return type of a method signature.
    /// </summary>
    /// <param name="methodSignature">The method signature.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <param name="parts">The identifier, the number of type parameters of the method, the parameters and the return type upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="methodSignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="methodSignature"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    public static bool TryParseMethodSignature(string methodSignature,
                                               int declaringTypeGenericParameterCount,
                                               out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) parts)
    {
        ArgumentNullException.ThrowIfNull(methodSignature);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        SplitReturnType(methodSignature, out string MethodNameAndParameters, out bool HasReturnType, out string ReturnType);
        SplitArguments(MethodNameAndParameters, ParametersStart, ParametersEnd, out string MethodName, out List<string> ParameterList);
        ImmutableArray<string> Parameters = [.. ParameterList];

        if (TryParseMethodName(MethodName, out string Identifier, out int MethodGenericParameterCount) &&
            IsValidParameterList(Parameters.AsSpan(), declaringTypeGenericParameterCount, MethodGenericParameterCount) &&
            IsValidStaticConstructorParameterList(Identifier, Parameters.AsSpan()) &&
            IsValidReturnType(Identifier, HasReturnType, ReturnType, declaringTypeGenericParameterCount, MethodGenericParameterCount))
        {
            parts = (Identifier, MethodGenericParameterCount, Parameters, ReturnType);
            return true;
        }

        parts = (string.Empty, 0, [], string.Empty);
        return false;
    }

    // Parameter types never contain a tilde, so the first one starts the return type.
    private static void SplitReturnType(string methodSignature, out string methodNameAndParameters, out bool hasReturnType, out string returnType)
    {
        int ReturnTypeIndex = methodSignature.IndexOf(ReturnTypeStart, StringComparison.Ordinal);
        hasReturnType = ReturnTypeIndex.IsFound;

        methodNameAndParameters = hasReturnType ? methodSignature[..ReturnTypeIndex] : methodSignature;
        returnType = hasReturnType ? methodSignature[(ReturnTypeIndex + 1)..] : string.Empty;
    }

    private static bool TryParseMethodName(string methodName, out string identifier, out int methodGenericParameterCount)
    {
        int BacktickIndex = methodName.IndexOf(DoubleBacktick, StringComparison.Ordinal);
        bool IsGeneric = BacktickIndex.IsFound;

        identifier = IsGeneric ? methodName[..BacktickIndex] : methodName;
        methodGenericParameterCount = 0;

        bool IsCountValid = !IsGeneric || TryParseNumber(methodName[(BacktickIndex + DoubleBacktick.Length)..], minimum: 1, out methodGenericParameterCount);

        return IsCountValid && IsValidMethodName(identifier, methodGenericParameterCount);
    }

    private static bool IsValidMethodName(string identifier, int methodGenericParameterCount)
        => IsAnyConstructorName(identifier) ? methodGenericParameterCount == 0 : IsValidMemberIdentifier(identifier);

    private static bool IsValidMemberIdentifier(string identifier)
        => IdentifierHelper.IsValidNonNullIdentifier(identifier) || IsValidNonNullExplicitImplementationName(identifier);

    private static bool IsValidStaticConstructorParameterList(string identifier, ReadOnlySpan<string> parameters)
        => !IsStaticConstructorName(identifier) || parameters.Length == 0;

    private static void ThrowIfInvalidMethodIdentifier(string identifier, int methodGenericParameterCount)
    {
        if (IsConstructorName(identifier))
        {
            if (methodGenericParameterCount > 0)
                throw new ArgumentException("A constructor has no type parameters.", nameof(methodGenericParameterCount));
        }
        else if (IsStaticConstructorName(identifier))
        {
            if (methodGenericParameterCount > 0)
                throw new ArgumentException("A static constructor has no type parameters.", nameof(methodGenericParameterCount));
        }
        else if (!IsValidMemberIdentifier(identifier))
        {
            throw new ArgumentException($"'{identifier}' is not a valid identifier.", nameof(identifier));
        }
    }

    // Only conversion operators have a return type, and theirs is required: two of them can differ only by their return type.
    private static bool IsValidReturnType(string identifier,
                                          bool hasReturnType,
                                          string returnType,
                                          int declaringTypeGenericParameterCount,
                                          int methodGenericParameterCount)
        => IsConversionOperatorName(identifier)
            ? hasReturnType && IsValidParameterType(returnType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth)
            : !hasReturnType;

    private static void ThrowIfInvalidReturnType(string identifier,
                                                 string returnType,
                                                 int declaringTypeGenericParameterCount,
                                                 int methodGenericParameterCount)
    {
        if (!IsConversionOperatorName(identifier))
        {
            if (returnType.Length > 0)
                throw new ArgumentException("Only a conversion operator has a return type.", nameof(returnType));
        }
        else if (returnType.Length == 0)
        {
            throw new ArgumentException("A conversion operator has a return type.", nameof(returnType));
        }
        else if (!IsValidParameterType(returnType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth))
        {
            throw new ArgumentException($"'{returnType}' is not a valid parameter type, or is nested too deeply.", nameof(returnType));
        }
    }

    private static bool IsConstructorName(string identifier)
        => string.Equals(identifier, ConstructorName, StringComparison.Ordinal);

    private static bool IsStaticConstructorName(string identifier)
        => string.Equals(identifier, StaticConstructorName, StringComparison.Ordinal);

    private static bool IsAnyConstructorName(string identifier)
        => IsConstructorName(identifier) || IsStaticConstructorName(identifier);

    private static bool IsConversionOperatorName(string identifier)
        => Array.Exists(ConversionOperatorNames, p => string.Equals(p, identifier, StringComparison.Ordinal));
}
