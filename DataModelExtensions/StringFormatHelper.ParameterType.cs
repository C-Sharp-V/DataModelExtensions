namespace CSharpV.Models;

using System;
using System.Collections.Generic;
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
    /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> or <paramref name="segments"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="namespaceQualifiedName"/> is not a valid namespace qualified name, <paramref name="segments"/> is empty, contains a <see langword="null"/> element, an element whose identifier is not a valid identifier or whose type arguments contain a <see langword="null"/> element or a string that is not a valid parameter type, has more than one element and a first element with no type arguments, or the nesting depth of the result exceeds <see cref="MaxNestingDepth"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static string ToParameterType(string namespaceQualifiedName,
                                         IEnumerable<ParameterTypeSegment> segments,
                                         int declaringTypeGenericParameterCount,
                                         int methodGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(segments);
        ThrowIfInvalidNamespace(namespaceQualifiedName);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        List<ParameterTypeSegment> SegmentList = [.. segments];

        if (SegmentList.Count == 0)
            throw new ArgumentException("A parameter type contains at least one type segment.", nameof(segments));

        List<string> SegmentTextList = SegmentList.ConvertAll(p => ToParameterTypeSegment(p, declaringTypeGenericParameterCount, methodGenericParameterCount, nameof(segments)));

        // A type segment ends with a right curly bracket only if it has type arguments.
        return SegmentTextList.Count == 1 || SegmentTextList[0].EndsWith(TypeArgumentsEnd)
            ? $"{namespaceQualifiedName}{Separator}{string.Join(Separator, SegmentTextList)}"
            : throw new ArgumentException("A parameter type with several type segments starts with a type segment that has type arguments.", nameof(segments));
    }

    /// <summary>
    /// Returns a parameter type built from either a type parameter index, or a namespace qualified name and type segments.
    /// </summary>
    /// <param name="parts">The type parameter index, the numbers of type parameters of the declaring type and of the method, the namespace qualified name and the type segments.</param>
    /// <exception cref="ArgumentNullException">The type parameter index in <paramref name="parts"/> is negative, and the namespace qualified name or the type segments are <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The type parameter index in <paramref name="parts"/> is not negative, and the two numbers of type parameters are not such that exactly one of them is greater than zero. Or the index is negative, and the namespace qualified name or the type segments are not valid, as specified for <see cref="ToParameterType(string, IEnumerable{ParameterTypeSegment}, int, int)"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The type parameter index in <paramref name="parts"/> is greater than or equal to the number of type parameters it applies to. Or the index is negative, and one of the two numbers of type parameters is negative.</exception>
    public static string ToParameterType((int TypeParameterIndex,
                                          int DeclaringTypeGenericParameterCount,
                                          int MethodGenericParameterCount,
                                          string NamespaceQualifiedName,
                                          IEnumerable<ParameterTypeSegment> Segments) parts)
    {
        if (parts.TypeParameterIndex < 0)
        {
            return ToParameterType(parts.NamespaceQualifiedName,
                                   parts.Segments,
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
                                                  IEnumerable<ParameterTypeSegment> Segments) parts)
    {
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
                                                   IEnumerable<ParameterTypeSegment> Segments) parts)
    {
        ArgumentNullException.ThrowIfNull(parameterType);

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
            parts = (IgnoredValue, IgnoredValue, NamespaceQualifiedName, SegmentList);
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

        List<string> TypeArgumentList = [.. Segment.TypeArguments];
        ThrowIfContainsNull(TypeArgumentList, parameterName);
        ThrowIfInvalidTypeArgumentList(TypeArgumentList, declaringTypeGenericParameterCount, methodGenericParameterCount, parameterName);

        return TypeArgumentList.Count > 0
            ? $"{Identifier}{TypeArgumentsStart}{string.Join(ListSeparator, TypeArgumentList)}{TypeArgumentsEnd}"
            : Identifier;
    }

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

            if (!IdentifierHelper.IsValidIdentifier(Identifier) ||
                !IsValidTypeArgumentList(TypeArgumentList, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth))
            {
                segmentList = [];
                return false;
            }

            segmentList.Add(new ParameterTypeSegment(Identifier, TypeArgumentList));
        }

        return true;
    }

    // Type arguments add one level to the nesting depth of the parameter type that contains them, so they are validated with a limit one level lower.
    private static bool IsValidTypeArgumentList(List<string> typeArgumentList,
                                                int declaringTypeGenericParameterCount,
                                                int methodGenericParameterCount,
                                                int maxNestingDepth)
        => typeArgumentList.Count == 0 ||
           (maxNestingDepth > 0 &&
            typeArgumentList.TrueForAll(p => IsValidParameterType(p, declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth - 1)));

    private static void ThrowIfInvalidTypeArgumentList(List<string> typeArgumentList,
                                                       int declaringTypeGenericParameterCount,
                                                       int methodGenericParameterCount,
                                                       string parameterName)
    {
        if (!IsValidTypeArgumentList(typeArgumentList, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth))
            throw new ArgumentException($"'{string.Join(ListSeparator, typeArgumentList)}' contains a parameter type that is invalid or nested too deeply.", parameterName);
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
