namespace CSharpV.Models;

using System;
using System.Globalization;

/// <summary>
/// Provides methods to check that strings are valid identifiers.
/// </summary>
public static class IdentifierHelper
{
    /// <summary>
    /// Checks whether a string is a valid identifier.
    /// </summary>
    /// <param name="identifier">The string to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="identifier"/> is <see langword="null"/>.</exception>
    public static bool IsValidIdentifier(string identifier)
    {
        ArgumentNullException.ThrowIfNull(identifier);

        return IsValidNonNullIdentifier(identifier);
    }

    /// <summary>
    /// Checks whether all strings in a collection are valid identifiers.
    /// </summary>
    /// <param name="identifiers">The strings to check.</param>
    /// <returns><see langword="true"/> if no element of <paramref name="identifiers"/> is <see langword="null"/> and all are valid identifiers, including when the collection is empty; otherwise, <see langword="false"/>.</returns>
    /// <nothrow/>
    public static bool AreValidIdentifiers(ReadOnlySpan<string> identifiers)
        => AreValidLastIdentifiers(identifiers.Length, identifiers);

    /// <summary>
    /// Checks whether a string that is not <see langword="null"/> is a valid identifier.
    /// </summary>
    /// <param name="identifier">The string to check.</param>
    /// <nothrow/>
    internal static bool IsValidNonNullIdentifier(string identifier)
        => IsValidIdentifierIn(identifier.Length, identifier, 0);

    /// <summary>
    /// Checks whether a string that is not <see langword="null"/> is a list of valid identifiers separated by a character, the same result as checking each
    /// string that <see cref="string.Split(char[])"/> returns, but without creating them.
    /// </summary>
    /// <param name="text">The string to check.</param>
    /// <param name="separator">The separator, which is not a character of an identifier.</param>
    /// <nothrow/>
    internal static bool IsValidNonNullIdentifierList(string text, char separator)
        => IsValidIdentifierListIn(text.Length, text, 0, separator);

    // The methods below are expressions, and recursive rather than loops, so that the translation to Dafny gives functions, which conditions can call. Their first
    // parameter is the number of elements left to check: it decreases at each call, which proves termination. The methods that check a part of a string take the
    // index where it starts, rather than a substring that they would have to create.

    /// <summary>
    /// Checks whether a part of a string is a valid identifier.
    /// </summary>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <returns><see langword="true"/> if the part is not empty and is a valid identifier; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &lt;= text.Length - start"><paramref name="start"/> is negative, or the part ends after the end of <paramref name="text"/>.</precondition>
    internal static bool IsValidIdentifierIn(int length, string text, int start)
        => length > 0 && IsStartCharacter(text[start]) && ArePartCharactersIn(length - 1, text, start + 1);

    /// <summary>
    /// Checks whether a part of a string is a list of valid identifiers separated by a character.
    /// </summary>
    /// <param name="length">The length of the part.</param>
    /// <param name="text">The string that contains the part.</param>
    /// <param name="start">The index where the part starts.</param>
    /// <param name="separator">The separator, which is not a character of an identifier.</param>
    /// <returns><see langword="true"/> if the part is a list of valid identifiers separated by <paramref name="separator"/>; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="start &gt;= 0 &amp;&amp; length &lt;= text.Length - start"><paramref name="start"/> is negative, or the part ends after the end of <paramref name="text"/>.</precondition>
    internal static bool IsValidIdentifierListIn(int length, string text, int start, char separator)
        => AreIdentifierListCharacters(length, text, start, separator, isIdentifierStart: true);

    /// <summary>
    /// Checks whether the last elements of a collection of strings are all valid identifiers.
    /// </summary>
    /// <param name="remaining">The number of elements to check, at the end of <paramref name="identifiers"/>.</param>
    /// <param name="identifiers">The strings to check.</param>
    /// <returns><see langword="true"/> if no element checked is <see langword="null"/> and all are valid identifiers, including when <paramref name="remaining"/> is zero or negative; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="remaining &lt;= identifiers.Length"><paramref name="remaining"/> is greater than the number of elements in <paramref name="identifiers"/>.</precondition>
    private static bool AreValidLastIdentifiers(int remaining, ReadOnlySpan<string> identifiers)
        => remaining <= 0 ||
           (identifiers[^remaining] is not null &&
            IsValidNonNullIdentifier(identifiers[^remaining]) &&
            AreValidLastIdentifiers(remaining - 1, identifiers));

    /// <summary>
    /// Checks whether characters of a string are all characters that can be part of an identifier.
    /// </summary>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <returns><see langword="true"/> if all characters checked can be part of an identifier, including when <paramref name="remaining"/> is zero or negative; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index"><paramref name="index"/> is negative, or the characters to check end after the end of <paramref name="text"/>.</precondition>
    private static bool ArePartCharactersIn(int remaining, string text, int index)
        => remaining <= 0 || (IsPartCharacter(text[index]) && ArePartCharactersIn(remaining - 1, text, index + 1));

    /// <summary>
    /// Checks whether characters of a string continue a list of valid identifiers separated by a character, up to the last character checked.
    /// </summary>
    /// <param name="remaining">The number of characters to check.</param>
    /// <param name="text">The string to check.</param>
    /// <param name="index">The index of the first character to check.</param>
    /// <param name="separator">The separator, which is not a character of an identifier.</param>
    /// <param name="isIdentifierStart">Whether an identifier must start at the first character checked, as at the start of the list and after a separator. The list cannot be empty, nor end there.</param>
    /// <precondition cref="ArgumentOutOfRangeException" condition="index &gt;= 0 &amp;&amp; remaining &lt;= text.Length - index"><paramref name="index"/> is negative, or the characters to check end after the end of <paramref name="text"/>.</precondition>
    private static bool AreIdentifierListCharacters(int remaining, string text, int index, char separator, bool isIdentifierStart)
        => remaining <= 0
            ? !isIdentifierStart
            : isIdentifierStart
                  ? IsStartCharacter(text[index]) && AreIdentifierListCharacters(remaining - 1, text, index + 1, separator, isIdentifierStart: false)
                  : text[index] == separator
                      ? AreIdentifierListCharacters(remaining - 1, text, index + 1, separator, isIdentifierStart: true)
                      : IsPartCharacter(text[index]) && AreIdentifierListCharacters(remaining - 1, text, index + 1, separator, isIdentifierStart: false);

    private static bool IsStartCharacter(char character)
        => character == '_' ||
           char.GetUnicodeCategory(character) is UnicodeCategory.UppercaseLetter
                                              or UnicodeCategory.LowercaseLetter
                                              or UnicodeCategory.TitlecaseLetter
                                              or UnicodeCategory.ModifierLetter
                                              or UnicodeCategory.OtherLetter
                                              or UnicodeCategory.LetterNumber;

    // DecimalDigitNumber is checked separately only to work around a limitation of the code coverage tool, which reports an uncovered branch when all categories are in a single pattern.
    private static bool IsPartCharacter(char character)
        => IsStartCharacter(character) ||
           char.GetUnicodeCategory(character) is UnicodeCategory.DecimalDigitNumber ||
           char.GetUnicodeCategory(character) is UnicodeCategory.ConnectorPunctuation
                                              or UnicodeCategory.NonSpacingMark
                                              or UnicodeCategory.SpacingCombiningMark
                                              or UnicodeCategory.Format;
}
