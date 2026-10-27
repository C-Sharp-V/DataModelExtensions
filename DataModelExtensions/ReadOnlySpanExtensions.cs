#if !NET
namespace CSharpV.Models;

using System;

/// <summary>
/// Provides the members of <see cref="ReadOnlySpan{T}"/> of <see cref="char"/> that .NET Standard 2.0 lacks.
/// </summary>
internal static class ReadOnlySpanExtensions
{
    extension(ReadOnlySpan<char> span)
    {
        /// <summary>
        /// Checks whether the span contains a character other than the specified one.
        /// </summary>
        /// <param name="value">The character to exclude from the search.</param>
        public bool ContainsAnyExcept(char value)
        {
            foreach (char Character in span)
                if (Character != value)
                    return true;

            return false;
        }

        /// <summary>
        /// Checks whether the span contains a character outside the specified range.
        /// </summary>
        /// <param name="lowInclusive">The lower bound, inclusive, of the excluded range.</param>
        /// <param name="highInclusive">The upper bound, inclusive, of the excluded range.</param>
        public bool ContainsAnyExceptInRange(char lowInclusive, char highInclusive)
        {
            foreach (char Character in span)
                if (Character < lowInclusive || Character > highInclusive)
                    return true;

            return false;
        }
    }
}
#endif
