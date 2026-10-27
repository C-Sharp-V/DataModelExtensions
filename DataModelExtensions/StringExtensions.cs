#if !NET
namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <summary>
/// Provides the members of <see cref="string"/> that take a <see cref="char"/> and that .NET Standard 2.0 lacks.
/// </summary>
internal static class StringExtensions
{
    extension(string)
    {
        /// <summary>
        /// Concatenates the members of a collection, using the specified separator between each member.
        /// </summary>
        /// <typeparam name="T">The type of the members of <paramref name="values"/>.</typeparam>
        /// <param name="separator">The character to use as a separator.</param>
        /// <param name="values">The collection that contains the objects to concatenate.</param>
        /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
        public static string Join<T>(char separator, IEnumerable<T> values)
            => string.Join(new string(separator, 1), values);
    }

    extension(string text)
    {
        /// <summary>
        /// Checks whether the string starts with the specified character.
        /// </summary>
        /// <param name="value">The character to compare.</param>
        public bool StartsWith(char value)
            => text.Length > 0 && text[0] == value;

        /// <summary>
        /// Checks whether the string ends with the specified character.
        /// </summary>
        /// <param name="value">The character to compare.</param>
        public bool EndsWith(char value)
            => text.Length > 0 && text[^1] == value;

        /// <summary>
        /// Checks whether the string contains the specified character, using the specified comparison rules.
        /// </summary>
        /// <param name="value">The character to seek.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use in the comparison.</param>
        /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a <see cref="StringComparison"/> value.</exception>
        public bool Contains(char value, StringComparison comparisonType)
            => text.IndexOf(value, comparisonType) >= 0;

        /// <summary>
        /// Gets the index of the first occurrence of the specified character, using the specified comparison rules.
        /// </summary>
        /// <param name="value">The character to seek.</param>
        /// <param name="comparisonType">One of the enumeration values that specifies the rules to use in the comparison.</param>
        /// <returns>The zero-based index of <paramref name="value"/> if it is found, otherwise -1.</returns>
        /// <exception cref="ArgumentException"><paramref name="comparisonType"/> is not a <see cref="StringComparison"/> value.</exception>
        public int IndexOf(char value, StringComparison comparisonType)
            => text.IndexOf(new string(value, 1), comparisonType);
    }
}
#endif
