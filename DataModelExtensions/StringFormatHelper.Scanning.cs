namespace CSharpV.Models;

using System;

/// <content>
/// Contains the methods that search a part of a string, used by the validation methods.
/// </content>
public static partial class StringFormatHelper
{
    // As the validation methods, these methods are recursive expressions, so that conditions can call them, and their first parameter is the number of characters
    // left to search, which decreases at each call.

    /// <summary>
    /// Gets the index of the first occurrence of a character in a part of a string.
    /// </summary>
    /// <param name="remaining">The number of characters to search.</param>
    /// <param name="text">The string to search.</param>
    /// <param name="index">The index of the first character to search.</param>
    /// <param name="character">The character to find.</param>
    /// <returns>The index of the first occurrence of <paramref name="character"/>, or -1 if it is not found.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index"><paramref name="index"/> is negative, or the characters to search end after the end of <paramref name="text"/>.</precondition>
    /// <postcondition condition="result == -1 || (result &gt;= index &amp;&amp; result - index &lt; remaining)"/>
    private static int FirstIndexIn(int remaining, string text, int index, char character)
        => remaining <= 0
            ? -1
            : text[index] == character
                ? index
                : FirstIndexIn(remaining - 1, text, index + 1, character);

    /// <summary>
    /// Gets the index of the last occurrence of a character in a part of a string.
    /// </summary>
    /// <param name="remaining">The number of characters to search, from the start of the part.</param>
    /// <param name="text">The string to search.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="character">The character to find.</param>
    /// <returns>The index of the last occurrence of <paramref name="character"/>, or -1 if it is not found.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; remaining &lt;= text.Length - start"><paramref name="start"/> is negative, or the characters to search end after the end of <paramref name="text"/>.</precondition>
    /// <postcondition condition="result == -1 || (result &gt;= start &amp;&amp; result - start &lt; remaining)"/>
    private static int LastIndexIn(int remaining, string text, int start, char character)
        => remaining <= 0
            ? -1
            : text[start + remaining - 1] == character
                ? start + remaining - 1
                : LastIndexIn(remaining - 1, text, start, character);

    /// <summary>
    /// Gets the end of the first item of a list in a part of a string, where a separator outside type arguments and array suffixes ends an item, as
    /// <see cref="SplitList(string, char)"/> splits the list.
    /// </summary>
    /// <param name="remaining">The number of characters to search.</param>
    /// <param name="text">The string to search.</param>
    /// <param name="index">The index of the first character to search.</param>
    /// <param name="separator">The separator.</param>
    /// <param name="level">The nesting level of type arguments and array suffixes at <paramref name="index"/>.</param>
    /// <returns>The index of the separator that ends the item, or the index after the last character searched if no separator ends it.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; level &gt;= -index &amp;&amp; level &lt;= index"><paramref name="index"/> or <paramref name="remaining"/> is negative, the characters to search end after the end of <paramref name="text"/>, or <paramref name="level"/> is not a level that the characters before <paramref name="index"/> can reach.</precondition>
    /// <postcondition condition="result &gt;= index &amp;&amp; result - index &lt;= remaining"/>
    private static int ItemEndIn(int remaining, string text, int index, char separator, int level)
        => remaining == 0 || (text[index] == separator && level == 0)
            ? index
            : ItemEndIn(remaining - 1, text, index + 1, separator, NextLevel(text[index], level));

    /// <summary>
    /// Gets the nesting level of type arguments and array suffixes after a character.
    /// </summary>
    /// <param name="character">The character.</param>
    /// <param name="level">The nesting level before <paramref name="character"/>.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="level &gt; int.MinValue &amp;&amp; level &lt; int.MaxValue"><paramref name="level"/> is <see cref="int.MinValue"/> or <see cref="int.MaxValue"/>.</precondition>
    private static int NextLevel(char character, int level)
        => character is TypeArgumentsStart or ArraySuffixStart
            ? level + 1
            : character is TypeArgumentsEnd or ArraySuffixEnd
                ? level - 1
                : level;

    /// <summary>
    /// Checks whether a part of a string is a number written with decimal digits only, without leading zero, and less than a limit.
    /// </summary>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="limit">The limit.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &lt;= text.Length - start"><paramref name="start"/> is negative, or the part ends after the end of <paramref name="text"/>.</precondition>
    private static bool IsNumberBelowIn(int length, string text, int start, int limit)
        => length > 0 && (length == 1 || text[start] != '0') && AreDigitsBelow(length, text, start, 0, limit);

    /// <summary>
    /// Checks whether characters of a string are decimal digits that complete a number less than a limit.
    /// </summary>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="value">The value of the digits before <paramref name="index"/>.</param>
    /// <param name="limit">The limit.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index &amp;&amp; value &gt;= 0"><paramref name="index"/> or <paramref name="value"/> is negative, or the characters to check end after the end of <paramref name="text"/>.</precondition>
    private static bool AreDigitsBelow(int remaining, string text, int index, long value, int limit)
        => remaining <= 0
            ? value < limit
            : IsDigit(text[index]) &&

              // Stryker disable once Equality : the value never decreases and the last call compares it with the limit, so continuing while it equals the limit gives the same result. Stopping as soon as it reaches the limit keeps the next value within the range of a long.
              value < limit &&
              AreDigitsBelow(remaining - 1, text, index + 1, (value * 10) + (text[index] - '0'), limit);

    private static bool IsDigit(char character)
        => character is >= '0' and <= '9';
}
