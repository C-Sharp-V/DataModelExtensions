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

        if (identifier.Length == 0 || !IsStartCharacter(identifier[0]))
            return false;

        for (int i = 1; i < identifier.Length; i++)
            if (!IsPartCharacter(identifier[i]))
                return false;

        return true;
    }

    /// <summary>
    /// Checks whether all strings in a collection are valid identifiers.
    /// </summary>
    /// <param name="identifiers">The strings to check.</param>
    /// <returns><see langword="true"/> if no element of <paramref name="identifiers"/> is <see langword="null"/> and all are valid identifiers, including when the collection is empty; otherwise, <see langword="false"/>.</returns>
    /// <nothrow/>
    public static bool AreValidIdentifiers(ReadOnlySpan<string> identifiers)
    {
        foreach (string Identifier in identifiers)
            if (Identifier is null || !IsValidIdentifier(Identifier))
                return false;

        return true;
    }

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
