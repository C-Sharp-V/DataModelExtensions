namespace CSharpV.Models;

using System;
using CSharpV.StrykerTools;

/// <content>
/// Contains the methods that validate parameters and parameter types.
/// </content>
public static partial class StringFormatHelper
{
    // These methods are recursive expressions, so that conditions can call them. Their first parameter is the greatest nesting depth accepted, which decreases
    // when a method validates a type argument or the element type of an array or a pointer, and their second parameter is the number of characters left to
    // validate, which decreases at the other calls. A method that only adds a parameter, such as an index found by a search, passes the others unchanged.

    /// <summary>
    /// Checks whether the parameters in a collection, from an index to the end, are all valid.
    /// </summary>
    /// <param name="remaining">The number of parameters to check, at the end of <paramref name="parameters"/>.</param>
    /// <param name="parameters">The parameters.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <returns><see langword="true"/> if no parameter checked is <see langword="null"/> and all are valid, including when <paramref name="remaining"/> is zero or negative; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="remaining &lt;= parameters.Length"><paramref name="remaining"/> is greater than the number of elements in <paramref name="parameters"/>.</precondition>
    private static bool AreValidLastParameters(int remaining, ReadOnlySpan<string> parameters, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => remaining <= 0 ||
           (parameters[^remaining] is not null &&
            IsValidParameter(parameters[^remaining], declaringTypeGenericParameterCount, methodGenericParameterCount) &&
            AreValidLastParameters(remaining - 1, parameters, declaringTypeGenericParameterCount, methodGenericParameterCount));

    // A parameter is a parameter type, followed by a suffix if it is passed by reference.
    private static bool IsValidParameter(string parameter, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => IsValidParameterTypeIn(MaxNestingDepth,
                                  parameter.Length > 0 && parameter[^1] == ByReferenceSuffix ? parameter.Length - 1 : parameter.Length,
                                  parameter,
                                  0,
                                  declaringTypeGenericParameterCount,
                                  methodGenericParameterCount);

    /// <summary>
    /// Checks whether a part of a string is a valid parameter type.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &lt;= text.Length - start"><paramref name="start"/> is negative, or the part ends after the end of <paramref name="text"/>.</precondition>
    private static bool IsValidParameterTypeIn(int maxNestingDepth,
                                               int length,
                                               string text,
                                               int start,
                                               int declaringTypeGenericParameterCount,
                                               int methodGenericParameterCount)
        => length > 0 &&
           (text[start + length - 1] == ArraySuffixEnd
               ? IsValidArrayTypeIn(maxNestingDepth, length, text, start, declaringTypeGenericParameterCount, methodGenericParameterCount, LastIndexIn(length, text, start, ArraySuffixStart))
               : text[start + length - 1] == PointerSuffix
                   ? maxNestingDepth > 0 && IsValidParameterTypeIn(maxNestingDepth - 1, length - 1, text, start, declaringTypeGenericParameterCount, methodGenericParameterCount)
                   : length > 1 && text[start] == Backtick && text[start + 1] == Backtick
                       ? IsNumberBelowIn(length - 2, text, start + 2, methodGenericParameterCount)
                       : text[start] == Backtick
                           ? IsNumberBelowIn(length - 1, text, start + 1, declaringTypeGenericParameterCount)
                           : IsValidNamedTypeIn(maxNestingDepth, length, text, start, declaringTypeGenericParameterCount, methodGenericParameterCount, NamespaceEndIn(length, text, start)));

    /// <summary>
    /// Checks whether a part of a string that ends with an array suffix is a valid array type.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="suffixStart">The index of the last left square bracket in the part, or -1 if there is none.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &gt; 0 &amp;&amp; length &lt;= text.Length - start &amp;&amp; (suffixStart == -1 || (suffixStart &gt;= start &amp;&amp; suffixStart - start &lt; length))"><paramref name="start"/> is negative, the part is empty or ends after the end of <paramref name="text"/>, or <paramref name="suffixStart"/> is not in the part.</precondition>
    private static bool IsValidArrayTypeIn(int maxNestingDepth,
                                           int length,
                                           string text,
                                           int start,
                                           int declaringTypeGenericParameterCount,
                                           int methodGenericParameterCount,
                                           int suffixStart)
        => suffixStart.IsFound &&
           IsValidArrayBoundsIn(start + length - suffixStart - 2, text, suffixStart + 1) &&
           maxNestingDepth > 0 &&
           IsValidParameterTypeIn(maxNestingDepth - 1, suffixStart - start, text, start, declaringTypeGenericParameterCount, methodGenericParameterCount);

    /// <summary>
    /// Checks whether a part of a string is the bounds of a valid array suffix: empty for a single-dimensional array, and a lower bound of zero for each
    /// dimension of a multidimensional array.
    /// </summary>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &lt;= text.Length - start"><paramref name="start"/> is negative, or the part ends after the end of <paramref name="text"/>.</precondition>
    private static bool IsValidArrayBoundsIn(int length, string text, int start)
        => length == 0 || AreLowerBoundsIn(length, text, start, 1);

    /// <summary>
    /// Checks whether characters of a string are lower bounds separated by commas, that complete the bounds of an array of at most <see cref="MaxArrayRank"/>
    /// dimensions.
    /// </summary>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="rank">The number of dimensions, counting the one at <paramref name="index"/>.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; rank &gt;= 1 &amp;&amp; rank &lt;= StringFormatHelper.MaxArrayRank"><paramref name="index"/> is negative, the characters to check end after the end of <paramref name="text"/>, or <paramref name="rank"/> is not a valid rank.</precondition>
    private static bool AreLowerBoundsIn(int remaining, string text, int index, int rank)
        => remaining >= 2 &&
           text[index] == LowerBound[0] &&
           text[index + 1] == LowerBound[1] &&
           (remaining == 2
               ? rank > 1
               : text[index + 2] == ListSeparator && rank < MaxArrayRank && AreLowerBoundsIn(remaining - 3, text, index + 3, rank + 1));

    /// <summary>
    /// Gets the index of the separator between the namespace and the type segments of a part of a string: the last dot before the first left brace.
    /// </summary>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <returns>The index of the separator, or -1 if there is none.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &lt;= text.Length - start"><paramref name="start"/> is negative, or the part ends after the end of <paramref name="text"/>.</precondition>
    /// <postcondition condition="result == -1 || (result &gt;= start &amp;&amp; result - start &lt; length)"/>
    private static int NamespaceEndIn(int length, string text, int start)
        => LastIndexIn(HeadLength(length, start, FirstIndexIn(length, text, start, TypeArgumentsStart)), text, start, Separator);

    /// <summary>
    /// Gets the length of the head of a part of a string, before the first occurrence of a marker.
    /// </summary>
    /// <param name="length">The length of the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="markerIndex">The index of the first occurrence of the marker, or a negative value if there is none.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; (markerIndex &lt; 0 || markerIndex &gt;= start)"><paramref name="start"/> is negative, or <paramref name="markerIndex"/> is before <paramref name="start"/>.</precondition>
    private static int HeadLength(int length, int start, int markerIndex)
        => markerIndex.IsFound ? markerIndex - start : length;

    /// <summary>
    /// Checks whether a part of a string is a valid named type: a namespace qualified name, then type segments.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="namespaceEnd">The index of the separator between the namespace and the type segments, or -1 if there is none.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &lt;= text.Length - start &amp;&amp; (namespaceEnd == -1 || (namespaceEnd &gt;= start &amp;&amp; namespaceEnd - start &lt; length))"><paramref name="start"/> is negative, the part ends after the end of <paramref name="text"/>, or <paramref name="namespaceEnd"/> is not in the part.</precondition>
    private static bool IsValidNamedTypeIn(int maxNestingDepth,
                                           int length,
                                           string text,
                                           int start,
                                           int declaringTypeGenericParameterCount,
                                           int methodGenericParameterCount,
                                           int namespaceEnd)
        => namespaceEnd.IsFound &&
           IdentifierHelper.IsValidIdentifierListIn(namespaceEnd - start, text, start, Separator) &&
           AreValidTypeSegmentsIn(maxNestingDepth, start + length - namespaceEnd - 1, text, namespaceEnd + 1, declaringTypeGenericParameterCount, methodGenericParameterCount);

    /// <summary>
    /// Checks whether characters of a string are valid type segments separated by dots.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index"><paramref name="index"/> or <paramref name="remaining"/> is negative, or the characters to check end after the end of <paramref name="text"/>.</precondition>
    private static bool AreValidTypeSegmentsIn(int maxNestingDepth,
                                               int remaining,
                                               string text,
                                               int index,
                                               int declaringTypeGenericParameterCount,
                                               int methodGenericParameterCount)
        => AreValidTypeSegmentsTo(maxNestingDepth, remaining, text, index, declaringTypeGenericParameterCount, methodGenericParameterCount, ItemEndIn(remaining, text, index, Separator, 0));

    /// <summary>
    /// Checks whether characters of a string are valid type segments separated by dots, the first segment ending at a known index.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="segmentEnd">The index where the first segment ends.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; segmentEnd &gt;= index &amp;&amp; segmentEnd - index &lt;= remaining"><paramref name="index"/> or <paramref name="remaining"/> is negative, the characters to check end after the end of <paramref name="text"/>, or <paramref name="segmentEnd"/> is not in them.</precondition>
    private static bool AreValidTypeSegmentsTo(int maxNestingDepth,
                                               int remaining,
                                               string text,
                                               int index,
                                               int declaringTypeGenericParameterCount,
                                               int methodGenericParameterCount,
                                               int segmentEnd)
        => IsValidTypeSegmentIn(maxNestingDepth,
                                remaining,
                                text,
                                index,
                                declaringTypeGenericParameterCount,
                                methodGenericParameterCount,
                                segmentEnd,
                                FirstIndexIn(segmentEnd - index, text, index, TypeArgumentsStart));

    /// <summary>
    /// Checks whether the first type segment in characters of a string is valid, and the segments that follow it.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="segmentEnd">The index where the first segment ends.</param>
    /// <param name="argumentsStart">The index of the first left brace in the first segment, or -1 if there is none.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; segmentEnd &gt;= index &amp;&amp; segmentEnd - index &lt;= remaining &amp;&amp; (argumentsStart == -1 || (argumentsStart &gt;= index &amp;&amp; argumentsStart &lt; segmentEnd))"><paramref name="index"/> or <paramref name="remaining"/> is negative, the characters to check end after the end of <paramref name="text"/>, or <paramref name="segmentEnd"/> or <paramref name="argumentsStart"/> is not in them.</precondition>
    private static bool IsValidTypeSegmentIn(int maxNestingDepth,
                                             int remaining,
                                             string text,
                                             int index,
                                             int declaringTypeGenericParameterCount,
                                             int methodGenericParameterCount,
                                             int segmentEnd,
                                             int argumentsStart)
        => (!argumentsStart.IsFound
               ? IdentifierHelper.IsValidIdentifierIn(segmentEnd - index, text, index)
               : text[segmentEnd - 1] == TypeArgumentsEnd &&
                 IdentifierHelper.IsValidIdentifierIn(argumentsStart - index, text, index) &&
                 maxNestingDepth > 0 &&
                 AreValidTypeArgumentsIn(maxNestingDepth, segmentEnd - argumentsStart - 2, text, argumentsStart + 1, declaringTypeGenericParameterCount, methodGenericParameterCount)) &&
           (segmentEnd - index == remaining ||
            AreValidTypeSegmentsIn(maxNestingDepth, remaining - (segmentEnd - index) - 1, text, segmentEnd + 1, declaringTypeGenericParameterCount, methodGenericParameterCount));

    /// <summary>
    /// Checks whether characters of a string are valid type arguments separated by commas, each one at a nesting depth one level lower.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted for the type that has the type arguments.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="maxNestingDepth &gt; 0 &amp;&amp; index &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index"><paramref name="maxNestingDepth"/> is not positive, <paramref name="index"/> is negative, or the characters to check end after the end of <paramref name="text"/>.</precondition>
    private static bool AreValidTypeArgumentsIn(int maxNestingDepth,
                                                int remaining,
                                                string text,
                                                int index,
                                                int declaringTypeGenericParameterCount,
                                                int methodGenericParameterCount)
        => remaining.IsNonZero &&
           AreValidTypeArgumentsTo(maxNestingDepth, remaining, text, index, declaringTypeGenericParameterCount, methodGenericParameterCount, ItemEndIn(remaining, text, index, ListSeparator, 0));

    /// <summary>
    /// Checks whether characters of a string are valid type arguments separated by commas, the first argument ending at a known index.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted for the type that has the type arguments.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="argumentEnd">The index where the first argument ends.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="maxNestingDepth &gt; 0 &amp;&amp; index &gt;= 0 &amp;&amp; remaining &gt; 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; argumentEnd &gt;= index &amp;&amp; argumentEnd - index &lt;= remaining"><paramref name="maxNestingDepth"/> or <paramref name="remaining"/> is not positive, <paramref name="index"/> is negative, the characters to check end after the end of <paramref name="text"/>, or <paramref name="argumentEnd"/> is not in them.</precondition>
    private static bool AreValidTypeArgumentsTo(int maxNestingDepth,
                                                int remaining,
                                                string text,
                                                int index,
                                                int declaringTypeGenericParameterCount,
                                                int methodGenericParameterCount,
                                                int argumentEnd)
        => IsValidParameterTypeIn(maxNestingDepth - 1, argumentEnd - index, text, index, declaringTypeGenericParameterCount, methodGenericParameterCount) &&
           (argumentEnd - index == remaining ||
            AreValidTypeArgumentsIn(maxNestingDepth, remaining - (argumentEnd - index) - 1, text, argumentEnd + 1, declaringTypeGenericParameterCount, methodGenericParameterCount));
}
