namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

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
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="typeParameterIndex"/> is negative, or is greater than or equal to <paramref name="declaringTypeGenericParameterCount"/>.</exception>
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
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="typeParameterIndex"/> is negative, or is greater than or equal to <paramref name="methodGenericParameterCount"/>.</exception>
    public static string ToMethodParameterType(int typeParameterIndex, int methodGenericParameterCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(typeParameterIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(typeParameterIndex, methodGenericParameterCount);

        return $"{DoubleBacktick}{typeParameterIndex}";
    }

    /// <summary>
    /// Returns a parameter type built from a namespace qualified name and type segments, from the outermost containing type to the type itself.
    /// </summary>
    /// <param name="namespaceQualifiedName">The namespace qualified name.</param>
    /// <param name="segments">The type segments, with their type arguments.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    /// <precondition exception="ArgumentException" condition="StringFormatHelper.IsValidNamespaceQualifiedName(namespaceQualifiedName) &amp;&amp; StringFormatHelper.AreValidParameterTypeSegments(segments, declaringTypeGenericParameterCount, methodGenericParameterCount)"><paramref name="namespaceQualifiedName"/> is not a valid namespace qualified name, <paramref name="segments"/> is empty, contains a <see langword="null"/> element, an element whose identifier is not a valid identifier or whose type arguments contain a <see langword="null"/> element or a string that is not a valid parameter type, has more than one element and a first element with no type arguments, or the nesting depth of the result exceeds <see cref="MaxNestingDepth"/>.</precondition>
    public static string ToParameterType(string namespaceQualifiedName,
                                         ReadOnlySpan<ParameterTypeSegment> segments,
                                         int declaringTypeGenericParameterCount,
                                         int methodGenericParameterCount)
    {
        ThrowIfInvalidNamespace(namespaceQualifiedName);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        if (segments.Length == 0)
            throw new ArgumentException("A parameter type contains at least one type segment.", nameof(segments));

        List<string> SegmentTextList = [];

        foreach (ParameterTypeSegment Segment in segments)
            SegmentTextList.Add(ToParameterTypeSegment(Segment, declaringTypeGenericParameterCount, methodGenericParameterCount, nameof(segments)));

        return IsValidFirstParameterTypeSegment(segments)
            ? $"{namespaceQualifiedName}{Separator}{string.Join(Separator, SegmentTextList)}"
            : throw new ArgumentException("A parameter type with several type segments starts with a type segment that has type arguments.", nameof(segments));
    }

    /// <summary>
    /// Checks whether type segments are valid for <see cref="ToParameterType(string, ReadOnlySpan{ParameterTypeSegment}, int, int)"/>.
    /// </summary>
    /// <param name="segments">The type segments, with their type arguments.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <returns><see langword="true"/> if <paramref name="segments"/> is not empty, contains no <see langword="null"/> element, only elements whose identifier is a valid identifier and whose type arguments are valid parameter types, has a first element with type arguments if it has more than one element, and the nesting depth of the result does not exceed <see cref="MaxNestingDepth"/>; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static bool AreValidParameterTypeSegments(ReadOnlySpan<ParameterTypeSegment> segments,
                                                     int declaringTypeGenericParameterCount,
                                                     int methodGenericParameterCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        if (segments.Length == 0)
            return false;

        foreach (ParameterTypeSegment Segment in segments)
            if (!IsValidParameterTypeSegment(Segment, declaringTypeGenericParameterCount, methodGenericParameterCount))
                return false;

        return IsValidFirstParameterTypeSegment(segments);
    }

    /// <summary>
    /// Returns a parameter type built from either a type parameter index, or a namespace qualified name and type segments.
    /// </summary>
    /// <param name="parts">The type parameter index, the numbers of type parameters of the declaring type and of the method, the namespace qualified name and the type segments.</param>
    /// <exception cref="ArgumentNullException">The type parameter index in <paramref name="parts"/> is negative, and the namespace qualified name is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The type parameter index in <paramref name="parts"/> is greater than or equal to the number of type parameters it applies to. Or the index is negative, and one of the two numbers of type parameters is negative.</exception>
    /// <precondition exception="ArgumentException" condition="StringFormatHelper.IsValidParameterTypeParts(parts)">The type parameter index in <paramref name="parts"/> is not negative, and the two numbers of type parameters are not such that exactly one of them is greater than zero. Or the index is negative, and the namespace qualified name or the type segments are not valid, as specified for <see cref="ToParameterType(string, ReadOnlySpan{ParameterTypeSegment}, int, int)"/>.</precondition>
    public static string ToParameterType((int TypeParameterIndex,
                                          int DeclaringTypeGenericParameterCount,
                                          int MethodGenericParameterCount,
                                          string NamespaceQualifiedName,
                                          ImmutableArray<ParameterTypeSegment> Segments) parts)
    {
        if (parts.TypeParameterIndex < 0)
        {
            return ToParameterType(parts.NamespaceQualifiedName,
                                   parts.Segments.AsSpan(),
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
    /// Checks whether values are valid for <see cref="ToParameterType(ValueTuple{int, int, int, string, ImmutableArray{ParameterTypeSegment}})"/>.
    /// </summary>
    /// <param name="parts">The type parameter index, the numbers of type parameters of the declaring type and of the method, the namespace qualified name and the type segments.</param>
    /// <returns>If the type parameter index in <paramref name="parts"/> is not negative, <see langword="true"/> if exactly one of the two numbers of type parameters is greater than zero. Otherwise, <see langword="true"/> if the namespace qualified name and the type segments are valid, as specified for <see cref="ToParameterType(string, ReadOnlySpan{ParameterTypeSegment}, int, int)"/>. In all other cases, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">The type parameter index in <paramref name="parts"/> is negative, and the namespace qualified name is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The type parameter index in <paramref name="parts"/> is negative, the namespace qualified name is valid, and one of the two numbers of type parameters is negative.</exception>
    public static bool IsValidParameterTypeParts((int TypeParameterIndex,
                                                  int DeclaringTypeGenericParameterCount,
                                                  int MethodGenericParameterCount,
                                                  string NamespaceQualifiedName,
                                                  ImmutableArray<ParameterTypeSegment> Segments) parts)
        => parts.TypeParameterIndex >= 0
            ? (parts.DeclaringTypeGenericParameterCount > 0) != (parts.MethodGenericParameterCount > 0)
            : IsValidNamespaceQualifiedName(parts.NamespaceQualifiedName) &&
              AreValidParameterTypeSegments(parts.Segments.AsSpan(), parts.DeclaringTypeGenericParameterCount, parts.MethodGenericParameterCount);

    /// <summary>
    /// Gets either the type parameter index, or the namespace qualified name and the type segments of a parameter type.
    /// </summary>
    /// <param name="parameterType">The parameter type.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parts">The type parameter indexes, the namespace qualified name and the type segments upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="parameterType"/> is a valid parameter type that is neither an array nor a pointer type; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="parameterType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static bool TryParseParameterType(string parameterType,
                                             int declaringTypeGenericParameterCount,
                                             int methodGenericParameterCount,
                                             out (int DeclaringTypeParameterIndex,
                                                  int MethodTypeParameterIndex,
                                                  string NamespaceQualifiedName,
                                                  ImmutableArray<ParameterTypeSegment> Segments) parts)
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
                                                   ImmutableArray<ParameterTypeSegment> Segments) parts)
    {
        parts = (0, 0, string.Empty, []);

        if (parameterType.StartsWith(DoubleBacktick, StringComparison.Ordinal))
        {
            if (!TryParseTypeParameterIndex(parameterType[DoubleBacktick.Length..], methodGenericParameterCount, out int MethodTypeParameterIndex))
                return false;

            parts = (IgnoredValue, MethodTypeParameterIndex, string.Empty, []);
            return true;
        }

        if (parameterType.StartsWith(Backtick))
        {
            if (!TryParseTypeParameterIndex(parameterType[1..], declaringTypeGenericParameterCount, out int DeclaringTypeParameterIndex))
                return false;

            parts = (DeclaringTypeParameterIndex, IgnoredValue, string.Empty, []);
            return true;
        }

        if (TrySplitNamespace(parameterType, TypeArgumentsStart, out string NamespaceQualifiedName, out string TypeSegments) &&
            TryParseParameterTypeSegments(TypeSegments, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth, out List<ParameterTypeSegment> SegmentList))
        {
            parts = (IgnoredValue, IgnoredValue, NamespaceQualifiedName, [.. SegmentList]);
            return true;
        }

        return false;
    }

    private static string ToParameterTypeSegment(ParameterTypeSegment segment,
                                                 int declaringTypeGenericParameterCount,
                                                 int methodGenericParameterCount,
                                                 string parameterName)
    {
        ParameterTypeSegment Segment = segment ?? throw new ArgumentException("The collection contains a null element.", parameterName);
        string Identifier = Segment.Identifier ?? throw new ArgumentException("The identifier of a type segment is null.", parameterName);
        ThrowIfInvalidIdentifier(Identifier, parameterName);

        ReadOnlySpan<string> TypeArguments = Segment.TypeArguments.AsSpan();
        ThrowIfContainsNull(TypeArguments, parameterName);
        ThrowIfInvalidTypeArgumentList(TypeArguments, declaringTypeGenericParameterCount, methodGenericParameterCount, parameterName);

        return TypeArguments.Length > 0
            ? $"{Identifier}{TypeArgumentsStart}{string.Join(ListSeparator, TypeArguments.ToArray())}{TypeArgumentsEnd}"
            : Identifier;
    }

    private static bool IsValidParameterTypeSegment(ParameterTypeSegment segment,
                                                    int declaringTypeGenericParameterCount,
                                                    int methodGenericParameterCount)
        => segment is not null &&
           segment.Identifier is not null &&
           IdentifierHelper.IsValidIdentifier(segment.Identifier) &&
           IsValidTypeArgumentList(segment.TypeArguments.AsSpan(), declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth);

    private static bool IsValidFirstParameterTypeSegment(ReadOnlySpan<ParameterTypeSegment> segments)
        => segments.Length == 1 || segments[0].TypeArguments.Length > 0;

    // The namespace split makes the first type segment the one with type arguments, if any has them, so the rule on the first segment always holds here.
    private static bool TryParseParameterTypeSegments(string text,
                                                      int declaringTypeGenericParameterCount,
                                                      int methodGenericParameterCount,
                                                      int maxNestingDepth,
                                                      out List<ParameterTypeSegment> segmentList)
    {
        segmentList = [];

        foreach (string SegmentText in SplitList(text, Separator))
        {
            SplitArguments(SegmentText, TypeArgumentsStart, TypeArgumentsEnd, out string Identifier, out List<string> TypeArgumentList);
            ImmutableArray<string> TypeArguments = [.. TypeArgumentList];

            if (!IdentifierHelper.IsValidIdentifier(Identifier) ||
                !IsValidTypeArgumentList(TypeArguments.AsSpan(), declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth))
            {
                segmentList = [];
                return false;
            }

            segmentList.Add(new ParameterTypeSegment(Identifier, TypeArguments));
        }

        return true;
    }

    // Type arguments add one level to the nesting depth of the parameter type that contains them, so they are validated with a limit one level lower.
    private static bool IsValidTypeArgumentList(ReadOnlySpan<string> typeArguments,
                                                int declaringTypeGenericParameterCount,
                                                int methodGenericParameterCount,
                                                int maxNestingDepth)
    {
        if (typeArguments.Length == 0)
            return true;

        if (maxNestingDepth <= 0)
            return false;

        foreach (string TypeArgument in typeArguments)
            if (TypeArgument is null || !IsValidParameterType(TypeArgument, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth - 1))
                return false;

        return true;
    }

    private static void ThrowIfInvalidTypeArgumentList(ReadOnlySpan<string> typeArguments,
                                                       int declaringTypeGenericParameterCount,
                                                       int methodGenericParameterCount,
                                                       string parameterName)
    {
        if (!IsValidTypeArgumentList(typeArguments, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth))
            throw new ArgumentException($"'{string.Join(ListSeparator, typeArguments.ToArray())}' contains a parameter type that is invalid or nested too deeply.", parameterName);
    }

    // A parameter type without suffix never ends with a suffix character, so the last character tells which form the parameter type has.
    private static bool IsValidParameterType(string parameterType,
                                             int declaringTypeGenericParameterCount,
                                             int methodGenericParameterCount,
                                             int maxNestingDepth)
        => parameterType switch
        {
            [.., ArraySuffixEnd] => TryParseArrayParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth, out _),
            [.., PointerSuffix] => TryParsePointerParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth, out _),
            _ => TryParseParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth, out _),
        };

    // A suffix adds one level to the nesting depth of the parameter type that contains it, so the element type is validated with a limit one level lower.
    private static bool IsValidElementType(string elementType,
                                           int declaringTypeGenericParameterCount,
                                           int methodGenericParameterCount,
                                           int maxNestingDepth)
        => maxNestingDepth > 0 &&
           IsValidParameterType(elementType, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth - 1);

    private static void ThrowIfInvalidElementType(string elementType,
                                                  int declaringTypeGenericParameterCount,
                                                  int methodGenericParameterCount,
                                                  [CallerArgumentExpression(nameof(elementType))] string? parameterName = null)
    {
        if (!IsValidElementType(elementType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth))
            throw new ArgumentException($"'{elementType}' is not a valid parameter type, or is nested too deeply.", parameterName);
    }

    private static bool TryParseTypeParameterIndex(string text, int genericParameterCount, out int typeParameterIndex)
        => TryParseNumber(text, minimum: 0, out typeParameterIndex) && typeParameterIndex < genericParameterCount;
}
