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

        return identifier.Length > 0 && IsStartCharacter(identifier[0]) && identifier.All(IsPartCharacter);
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
