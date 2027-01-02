namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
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
    /// <precondition cref="ArgumentException" condition="Proof.Split(namespaceQualifiedName, '.').All(x =&gt; IdentifierHelper.IsValidIdentifier(x))"><paramref name="namespaceQualifiedName"/> is not a valid namespace qualified name.</precondition>
    /// <precondition cref="ArgumentException" condition="segments.Length &gt; 0 &amp;&amp; segments.Content.All(x =&gt; x is not null &amp;&amp; x.Identifier is not null &amp;&amp; IdentifierHelper.IsValidIdentifier(x.Identifier) &amp;&amp; x.TypeArguments.All(y =&gt; y is not null &amp;&amp; Proof.Succeeds(StringFormatHelper.IsValidElementType(y, declaringTypeGenericParameterCount, methodGenericParameterCount)))) &amp;&amp; (segments.Length == 1 || segments[0].TypeArguments.Length &gt; 0)"><paramref name="segments"/> is empty, contains a <see langword="null"/> element, an element whose identifier is not a valid identifier or whose type arguments contain a <see langword="null"/> element or a string that is not a valid parameter type, has more than one element and a first element with no type arguments, or the nesting depth of the result exceeds <see cref="MaxNestingDepth"/>.</precondition>
    /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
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
            ? $"{namespaceQualifiedName}{Separator}{string.Join(Separator, SegmentTextList.ToArray())}"
            : throw new ArgumentException("A parameter type with several type segments starts with a type segment that has type arguments.", nameof(segments));
    }

    /// <summary>
    /// Returns a parameter type built from either a type parameter index, or a namespace qualified name and type segments.
    /// </summary>
    /// <param name="parts">The type parameter index, the numbers of type parameters of the declaring type and of the method, the namespace qualified name and the type segments.</param>
    /// <precondition cref="ArgumentException" condition="parts.TypeParameterIndex &lt; 0 || (parts.DeclaringTypeGenericParameterCount &gt; 0) != (parts.MethodGenericParameterCount &gt; 0)">The type parameter index in <paramref name="parts"/> is not negative, and the two numbers of type parameters are not such that exactly one of them is greater than zero.</precondition>
    /// <precondition cref="ArgumentException" condition="parts.TypeParameterIndex &gt;= 0 || Proof.Split(parts.NamespaceQualifiedName, '.').All(x =&gt; IdentifierHelper.IsValidIdentifier(x))">The type parameter index in <paramref name="parts"/> is negative, and the namespace qualified name is not valid.</precondition>
    /// <precondition cref="ArgumentException" condition="parts.TypeParameterIndex &gt;= 0 || (parts.Segments.Length &gt; 0 &amp;&amp; parts.Segments.All(x =&gt; x is not null &amp;&amp; x.Identifier is not null &amp;&amp; IdentifierHelper.IsValidIdentifier(x.Identifier) &amp;&amp; x.TypeArguments.All(y =&gt; y is not null &amp;&amp; Proof.Succeeds(StringFormatHelper.IsValidElementType(y, parts.DeclaringTypeGenericParameterCount, parts.MethodGenericParameterCount)))) &amp;&amp; (parts.Segments.Length == 1 || parts.Segments[0].TypeArguments.Length &gt; 0))">The type parameter index in <paramref name="parts"/> is negative, and the type segments are not valid, as specified for <see cref="ToParameterType(string, ReadOnlySpan{ParameterTypeSegment}, int, int)"/>.</precondition>
    /// <exception cref="ArgumentNullException">The type parameter index in <paramref name="parts"/> is negative, and the namespace qualified name is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The type parameter index in <paramref name="parts"/> is greater than or equal to the number of type parameters it applies to. Or the index is negative, and one of the two numbers of type parameters is negative.</exception>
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
    /// Checks whether a string is a valid parameter type that can be a part of another parameter type: a type argument, the type of the elements of an array, or the type a pointer points to.
    /// </summary>
    /// <param name="elementType">The string to check.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <returns><see langword="true"/> if <paramref name="elementType"/> is a valid parameter type, and its nesting depth is less than <see cref="MaxNestingDepth"/>; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="elementType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static bool IsValidElementType(string elementType, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(elementType);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        return IsValidElementType(elementType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth);
    }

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

        // A parameter type that is neither an array nor a pointer type never ends with a suffix character.
        if (parameterType.EndsWith(ArraySuffixEnd) ||
            parameterType.EndsWith(PointerSuffix) ||
            !IsValidParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth))
        {
            parts = (0, 0, string.Empty, []);
            return false;
        }

        parts = ParseParameterType(parameterType);
        return true;
    }

    // The parts of a parameter type already validated, that is neither an array nor a pointer type.
    private static (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) ParseParameterType(string parameterType)
    {
        if (parameterType.StartsWith(DoubleBacktick, StringComparison.Ordinal))
            return (IgnoredValue, ParseNumber(parameterType[DoubleBacktick.Length..]), string.Empty, []);

        if (parameterType.StartsWith(Backtick))
            return (ParseNumber(parameterType[1..]), IgnoredValue, string.Empty, []);

        int NamespaceEnd = GetNamespaceEnd(parameterType, TypeArgumentsStart);
        List<ParameterTypeSegment> SegmentList = [];

        foreach (string SegmentText in SplitList(parameterType[(NamespaceEnd + 1)..], Separator))
            SegmentList.Add(ParseParameterTypeSegment(SegmentText));

        return (IgnoredValue, IgnoredValue, parameterType[..NamespaceEnd], [.. SegmentList]);
    }

    // The number is already validated, so the result of TryParse is always true.
    private static int ParseNumber(string text)
    {
        _ = int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int Value);

        return Value;
    }

    private static ParameterTypeSegment ParseParameterTypeSegment(string text)
    {
        SplitArguments(text, TypeArgumentsStart, TypeArgumentsEnd, out string Identifier, out List<string> TypeArgumentList);

        return new ParameterTypeSegment(Identifier, [.. TypeArgumentList]);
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

    private static bool IsValidFirstParameterTypeSegment(ReadOnlySpan<ParameterTypeSegment> segments)
        => segments.Length == 1 || segments[0].TypeArguments.Length > 0;

    // The namespace split makes the first type segment the one with type arguments, if any has them, so the rule on the first segment always holds here.
    private static bool AreValidParameterTypeSegments(string text, int declaringTypeGenericParameterCount, int methodGenericParameterCount, int maxNestingDepth)
    {
        foreach (string SegmentText in SplitList(text, Separator))
        {
            SplitArguments(SegmentText, TypeArgumentsStart, TypeArgumentsEnd, out string Identifier, out List<string> TypeArgumentList);
            ImmutableArray<string> TypeArguments = [.. TypeArgumentList];

            if (!IdentifierHelper.IsValidIdentifier(Identifier) ||
                !IsValidTypeArgumentList(TypeArguments.AsSpan(), declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth))
            {
                return false;
            }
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
            if (!IsValidParameterType(TypeArgument, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth - 1))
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
        => parameterType.EndsWith(ArraySuffixEnd)
            ? TryParseArrayParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth, out _)
            : parameterType.EndsWith(PointerSuffix)
                ? TryParsePointerParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth, out _)
                : IsValidNamedParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth);

    private static bool IsValidNamedParameterType(string parameterType,
                                                  int declaringTypeGenericParameterCount,
                                                  int methodGenericParameterCount,
                                                  int maxNestingDepth)
        => parameterType.StartsWith(DoubleBacktick, StringComparison.Ordinal)
            ? IsValidTypeParameterIndex(parameterType[DoubleBacktick.Length..], methodGenericParameterCount)
            : parameterType.StartsWith(Backtick)
                ? IsValidTypeParameterIndex(parameterType[1..], declaringTypeGenericParameterCount)
                : TrySplitNamespace(parameterType, TypeArgumentsStart, out _, out string TypeSegments) &&
                  AreValidParameterTypeSegments(TypeSegments, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth);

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

    private static bool IsValidTypeParameterIndex(string text, int genericParameterCount)
        => TryParseNumber(text, minimum: 0, out int TypeParameterIndex) && TypeParameterIndex < genericParameterCount;
}
