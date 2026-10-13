namespace CSharpV.Models;

using System;

/// <content>
/// Contains the methods for type names.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a type name built from an identifier and a number of type parameters.
    /// </summary>
    /// <param name="identifier">The identifier.</param>
    /// <param name="genericParameterCount">The number of type parameters.</param>
    /// <exception cref="ArgumentNullException"><paramref name="identifier"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="identifier"/> is not a valid identifier.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="genericParameterCount"/> is negative.</exception>
    public static string ToTypeName(string identifier, int genericParameterCount)
    {
        ThrowIfInvalidIdentifier(identifier);
        ArgumentOutOfRangeException.ThrowIfNegative(genericParameterCount);

        return genericParameterCount > 0 ? $"{identifier}{Backtick}{genericParameterCount}" : identifier;
    }

    /// <summary>
    /// Returns a type name built from an identifier and a number of type parameters.
    /// </summary>
    /// <param name="parts">The identifier and the number of type parameters.</param>
    /// <exception cref="ArgumentNullException">The identifier in <paramref name="parts"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The identifier in <paramref name="parts"/> is not a valid identifier.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The number of type parameters in <paramref name="parts"/> is negative.</exception>
    public static string ToTypeName((string Identifier, int GenericParameterCount) parts)
        => ToTypeName(parts.Identifier, parts.GenericParameterCount);

    /// <summary>
    /// Gets the identifier and the number of type parameters of a type name.
    /// </summary>
    /// <param name="typeName">The type name.</param>
    /// <param name="parts">The identifier and the number of type parameters upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="typeName"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="typeName"/> is <see langword="null"/>.</exception>
    public static bool TryParseTypeName(string typeName, out (string Identifier, int GenericParameterCount) parts)
    {
        ArgumentNullException.ThrowIfNull(typeName);

        bool IsGeneric = IsGenericTypeName(typeName, out int BacktickIndex);

        string Identifier = IsGeneric ? typeName[..BacktickIndex] : typeName;
        int GenericParameterCount = 0;
        bool IsCountValid = !IsGeneric || TryParseNumber(typeName[(BacktickIndex + 1)..], minimum: 1, out GenericParameterCount);

        if (IsCountValid && IdentifierHelper.IsValidIdentifier(Identifier))
        {
            parts = (Identifier, GenericParameterCount);
            return true;
        }

        parts = (string.Empty, 0);
        return false;
    }

    private static bool IsGenericTypeName(string typeName, out int backtickIndex)
    {
        backtickIndex = typeName.IndexOf(Backtick, StringComparison.Ordinal);

        // Stryker disable once Equality : an index of zero leaves an empty identifier, which is rejected either way.
        return backtickIndex >= 0;
    }
}
