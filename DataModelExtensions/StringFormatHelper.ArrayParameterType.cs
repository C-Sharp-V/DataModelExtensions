namespace CSharpV.Models;

using System;
using System.Linq;

/// <content>
/// Contains the methods for array types.
/// </content>
public static partial class StringFormatHelper
{
    // The greatest rank of an array in .NET.
    private const int MaxArrayRank = 32;
    private const char ArraySuffixStart = '[';
    private const char ArraySuffixEnd = ']';
    private const string LowerBound = "0:";

    /// <summary>
    /// Returns an array type built from the type of its elements and its number of dimensions.
    /// </summary>
    /// <param name="elementType">The type of the elements.</param>
    /// <param name="rank">The number of dimensions.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <exception cref="ArgumentNullException"><paramref name="elementType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rank"/> is less than one or greater than 32, or <paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="elementType"/> is not a valid parameter type, or the nesting depth of the result exceeds <see cref="MaxNestingDepth"/>.</exception>
    public static string ToArrayParameterType(string elementType, int rank, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(elementType);
        ArgumentOutOfRangeException.ThrowIfLessThan(rank, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rank, MaxArrayRank);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);
        ThrowIfInvalidElementType(elementType, declaringTypeGenericParameterCount, methodGenericParameterCount);

        string Bounds = rank > 1 ? string.Join(ListSeparator, Enumerable.Repeat(LowerBound, rank)) : string.Empty;

        return $"{elementType}{ArraySuffixStart}{Bounds}{ArraySuffixEnd}";
    }

    /// <summary>
    /// Returns an array type built from the type of its elements and its number of dimensions.
    /// </summary>
    /// <param name="parts">The type of the elements and the number of dimensions.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <exception cref="ArgumentNullException">The type of the elements in <paramref name="parts"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The number of dimensions in <paramref name="parts"/> is less than one or greater than 32, or <paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    /// <exception cref="ArgumentException">The type of the elements in <paramref name="parts"/> is not a valid parameter type, or the nesting depth of the result exceeds <see cref="MaxNestingDepth"/>.</exception>
    public static string ToArrayParameterType((string ElementType, int Rank) parts, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => ToArrayParameterType(parts.ElementType, parts.Rank, declaringTypeGenericParameterCount, methodGenericParameterCount);

    /// <summary>
    /// Gets the type of the elements and the number of dimensions of an array type.
    /// </summary>
    /// <param name="parameterType">The parameter type.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parts">The type of the elements and the number of dimensions upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="parameterType"/> is a valid array type; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="parameterType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static bool TryParseArrayParameterType(string parameterType,
                                                  int declaringTypeGenericParameterCount,
                                                  int methodGenericParameterCount,
                                                  out (string ElementType, int Rank) parts)
    {
        ArgumentNullException.ThrowIfNull(parameterType);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        return TryParseArrayParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth, out parts);
    }

    // The bounds of an array suffix contain no square bracket, so the suffix starts at the last left square bracket.
    private static bool TryParseArrayParameterType(string parameterType,
                                                   int declaringTypeGenericParameterCount,
                                                   int methodGenericParameterCount,
                                                   int maxNestingDepth,
                                                   out (string ElementType, int Rank) parts)
    {
        int SuffixStartIndex = parameterType.LastIndexOf(ArraySuffixStart);

        // Stryker disable once Equality : an index of zero leaves an empty element type, which is rejected either way.
        if (parameterType.EndsWith(ArraySuffixEnd) &&
            SuffixStartIndex >= 0 &&
            TryParseArrayRank(parameterType[(SuffixStartIndex + 1)..^1], out int Rank) &&
            IsValidElementType(parameterType[..SuffixStartIndex], declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth))
        {
            parts = (parameterType[..SuffixStartIndex], Rank);
            return true;
        }

        parts = (string.Empty, 0);
        return false;
    }

    // A single-dimensional array has no bounds, and each dimension of a multidimensional array has a lower bound of zero.
    private static bool TryParseArrayRank(string bounds, out int rank)
    {
        if (bounds.Length == 0)
        {
            rank = 1;
            return true;
        }

        string[] BoundList = bounds.Split(ListSeparator);
        rank = BoundList.Length;

        return rank > 1 &&
               rank <= MaxArrayRank &&
               Array.TrueForAll(BoundList, p => string.Equals(p, LowerBound, StringComparison.Ordinal));
    }
}
