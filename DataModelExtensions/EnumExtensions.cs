#if !NET
namespace CSharpV.Models;

using System;

/// <summary>
/// Provides the members of <see cref="Enum"/> that .NET Standard 2.0 lacks.
/// </summary>
internal static class EnumExtensions
{
    extension(Enum)
    {
        /// <summary>
        /// Checks whether a value is one of the named constants of its enumeration.
        /// </summary>
        /// <typeparam name="TEnum">The type of the enumeration.</typeparam>
        /// <param name="value">The value to check.</param>
        public static bool IsDefined<TEnum>(TEnum value)
            where TEnum : struct, Enum
            => Enum.IsDefined(typeof(TEnum), value);
    }
}
#endif
