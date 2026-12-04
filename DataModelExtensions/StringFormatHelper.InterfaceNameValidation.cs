namespace CSharpV.Models;

using System;
using CSharpV.StrykerTools;

/// <content>
/// Contains the methods that validate explicit implementation names and interface names.
/// </content>
public static partial class StringFormatHelper
{
    // As for parameter types, these methods are recursive expressions whose first parameter is the greatest nesting depth accepted, and whose second parameter
    // is the number of characters left to validate.

    // The identifier contains no number sign, and the number signs of the interface name all come before it.
    private static bool IsValidNonNullExplicitImplementationName(string explicitImplementationName)
        => IsValidExplicitImplementationNameAt(explicitImplementationName, LastIndexIn(explicitImplementationName.Length, explicitImplementationName, 0, InterfaceSeparator));

    /// <summary>
    /// Checks whether a string is a valid explicit implementation name, the separator before the identifier being at a known index.
    /// </summary>
    /// <param name="explicitImplementationName">The string to check.</param>
    /// <param name="separatorIndex">The index of the last number sign, or -1 if there is none.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="separatorIndex &gt;= -1 &amp;&amp; separatorIndex &lt; explicitImplementationName.Length"><paramref name="separatorIndex"/> is not in <paramref name="explicitImplementationName"/>.</precondition>
    private static bool IsValidExplicitImplementationNameAt(string explicitImplementationName, int separatorIndex)
        => separatorIndex.IsFound &&
           IdentifierHelper.IsValidIdentifierIn(explicitImplementationName.Length - separatorIndex - 1, explicitImplementationName, separatorIndex + 1) &&
           IsValidInterfaceNamedTypeIn(MaxNestingDepth, separatorIndex, explicitImplementationName, 0);

    /// <summary>
    /// Checks whether a part of a string is a valid interface type: a type parameter name, an interface name, or a nullable or array type of a valid interface
    /// type.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &lt;= text.Length - start"><paramref name="start"/> is negative, or the part ends after the end of <paramref name="text"/>.</precondition>
    private static bool IsValidInterfaceTypeIn(int maxNestingDepth, int length, string text, int start)
        => length.IsNonZero &&
           (text[start + length - 1] == NullableSuffix
               ? maxNestingDepth > 0 && IsValidInterfaceTypeIn(maxNestingDepth - 1, length - 1, text, start)
               : text[start + length - 1] == ArraySuffixEnd
                   ? IsValidInterfaceArrayTypeIn(maxNestingDepth, length, text, start, LastIndexIn(length, text, start, ArraySuffixStart))
                   : IdentifierHelper.IsValidIdentifierIn(length, text, start) ||
                     IsValidInterfaceNamedTypeAt(maxNestingDepth, length, text, start, ItemEndIn(length, text, start, InterfaceSeparator, 0)));

    /// <summary>
    /// Checks whether a part of a string that ends with an array suffix is a valid array type of a valid interface type. The suffix contains only commas.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="suffixStart">The index of the last left square bracket in the part, or -1 if there is none.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &gt; 0 &amp;&amp; length &lt;= text.Length - start &amp;&amp; (suffixStart == -1 || (suffixStart &gt;= start &amp;&amp; suffixStart - start &lt; length))"><paramref name="start"/> is negative, the part is empty or ends after the end of <paramref name="text"/>, or <paramref name="suffixStart"/> is not in the part.</precondition>
    private static bool IsValidInterfaceArrayTypeIn(int maxNestingDepth, int length, string text, int start, int suffixStart)
        => suffixStart.IsFound &&
           start + length - suffixStart - 2 < MaxArrayRank &&
           AreCommasIn(start + length - suffixStart - 2, text, suffixStart + 1) &&
           maxNestingDepth > 0 &&
           IsValidInterfaceTypeIn(maxNestingDepth - 1, suffixStart - start, text, start);

    /// <summary>
    /// Checks whether characters of a string are all commas.
    /// </summary>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index"><paramref name="index"/> is negative, or the characters to check end after the end of <paramref name="text"/>.</precondition>
    private static bool AreCommasIn(int remaining, string text, int index)
        => remaining <= 0 || (text[index] == ListSeparator && AreCommasIn(remaining - 1, text, index + 1));

    /// <summary>
    /// Checks whether a part of a string is a valid interface name.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &gt;= 0 &amp;&amp; length &lt;= text.Length - start"><paramref name="start"/> or <paramref name="length"/> is negative, or the part ends after the end of <paramref name="text"/>.</precondition>
    private static bool IsValidInterfaceNamedTypeIn(int maxNestingDepth, int length, string text, int start)
        => IsValidInterfaceNamedTypeAt(maxNestingDepth, length, text, start, ItemEndIn(length, text, start, InterfaceSeparator, 0));

    /// <summary>
    /// Checks whether a part of a string is a valid interface name, the first part of the name ending at a known index. As in documentation IDs, the type
    /// segments start at the first part that has type arguments, or at the last part, and the parts before it make the namespace, which cannot be empty.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="firstPartEnd">The index where the first part of the name ends.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &gt;= 0 &amp;&amp; length &lt;= text.Length - start &amp;&amp; firstPartEnd &gt;= start &amp;&amp; firstPartEnd - start &lt;= length"><paramref name="start"/> or <paramref name="length"/> is negative, the part ends after the end of <paramref name="text"/>, or <paramref name="firstPartEnd"/> is not in it.</precondition>
    private static bool IsValidInterfaceNamedTypeAt(int maxNestingDepth, int length, string text, int start, int firstPartEnd)
        => firstPartEnd - start < length &&
           IdentifierHelper.IsValidIdentifierIn(firstPartEnd - start, text, start) &&
           AreValidInterfacePartsIn(maxNestingDepth, start + length - firstPartEnd - 1, text, firstPartEnd + 1);

    /// <summary>
    /// Checks whether characters of a string are valid parts of an interface name, separated by number signs.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index"><paramref name="index"/> or <paramref name="remaining"/> is negative, or the characters to check end after the end of <paramref name="text"/>.</precondition>
    private static bool AreValidInterfacePartsIn(int maxNestingDepth, int remaining, string text, int index)
        => AreValidInterfacePartsTo(maxNestingDepth, remaining, text, index, ItemEndIn(remaining, text, index, InterfaceSeparator, 0));

    /// <summary>
    /// Checks whether characters of a string are valid parts of an interface name, the first part ending at a known index.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="partEnd">The index where the first part ends.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; partEnd &gt;= index &amp;&amp; partEnd - index &lt;= remaining"><paramref name="index"/> or <paramref name="remaining"/> is negative, the characters to check end after the end of <paramref name="text"/>, or <paramref name="partEnd"/> is not in them.</precondition>
    private static bool AreValidInterfacePartsTo(int maxNestingDepth, int remaining, string text, int index, int partEnd)
        => IsValidInterfacePartIn(maxNestingDepth, remaining, text, index, partEnd, FirstIndexIn(partEnd - index, text, index, TypeArgumentsStart));

    /// <summary>
    /// Checks whether the first part of an interface name in characters of a string is valid, and the parts that follow it.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="partEnd">The index where the first part ends.</param>
    /// <param name="argumentsStart">The index of the first left brace in the first part, or -1 if there is none.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; partEnd &gt;= index &amp;&amp; partEnd - index &lt;= remaining &amp;&amp; (argumentsStart == -1 || (argumentsStart &gt;= index &amp;&amp; argumentsStart &lt; partEnd))"><paramref name="index"/> or <paramref name="remaining"/> is negative, the characters to check end after the end of <paramref name="text"/>, or <paramref name="partEnd"/> or <paramref name="argumentsStart"/> is not in them.</precondition>
    private static bool IsValidInterfacePartIn(int maxNestingDepth, int remaining, string text, int index, int partEnd, int argumentsStart)
        => (!argumentsStart.IsFound
               ? IdentifierHelper.IsValidIdentifierIn(partEnd - index, text, index)
               : text[partEnd - 1] == TypeArgumentsEnd &&
                 IdentifierHelper.IsValidIdentifierIn(argumentsStart - index, text, index) &&
                 maxNestingDepth > 0 &&
                 AreValidInterfaceTypeArgumentsIn(maxNestingDepth, partEnd - argumentsStart - 2, text, argumentsStart + 1)) &&
           (partEnd - index == remaining ||
            AreValidInterfacePartsIn(maxNestingDepth, remaining - (partEnd - index) - 1, text, partEnd + 1));

    /// <summary>
    /// Checks whether characters of a string are valid interface types separated by commas, each one at a nesting depth one level lower.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted for the type that has the type arguments.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="maxNestingDepth &gt; 0 &amp;&amp; index &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index"><paramref name="maxNestingDepth"/> is not positive, <paramref name="index"/> is negative, or the characters to check end after the end of <paramref name="text"/>.</precondition>
    private static bool AreValidInterfaceTypeArgumentsIn(int maxNestingDepth, int remaining, string text, int index)
        => remaining.IsNonZero &&
           AreValidInterfaceTypeArgumentsTo(maxNestingDepth, remaining, text, index, ItemEndIn(remaining, text, index, ListSeparator, 0));

    /// <summary>
    /// Checks whether characters of a string are valid interface types separated by commas, the first type ending at a known index.
    /// </summary>
    /// <param name="maxNestingDepth">The greatest nesting depth accepted for the type that has the type arguments.</param>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="argumentEnd">The index where the first type ends.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="maxNestingDepth &gt; 0 &amp;&amp; index &gt;= 0 &amp;&amp; remaining &gt; 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; argumentEnd &gt;= index &amp;&amp; argumentEnd - index &lt;= remaining"><paramref name="maxNestingDepth"/> or <paramref name="remaining"/> is not positive, <paramref name="index"/> is negative, the characters to check end after the end of <paramref name="text"/>, or <paramref name="argumentEnd"/> is not in them.</precondition>
    private static bool AreValidInterfaceTypeArgumentsTo(int maxNestingDepth, int remaining, string text, int index, int argumentEnd)
        => IsValidInterfaceTypeIn(maxNestingDepth - 1, argumentEnd - index, text, index) &&
           (argumentEnd - index == remaining ||
            AreValidInterfaceTypeArgumentsIn(maxNestingDepth, remaining - (argumentEnd - index) - 1, text, argumentEnd + 1));
}
