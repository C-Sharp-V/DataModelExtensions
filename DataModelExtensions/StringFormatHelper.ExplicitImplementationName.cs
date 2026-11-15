namespace CSharpV.Models;

using System;

/// <content>
/// Contains the methods for explicit implementation names.
/// </content>
public static partial class StringFormatHelper
{
    private const char InterfaceSeparator = '#';
    private const char NullableSuffix = '?';

    /// <summary>
    /// Checks whether a string is a valid interface name, in the encoding of explicit implementation names.
    /// </summary>
    /// <param name="interfaceName">The interface name.</param>
    /// <returns><see langword="true"/> if <paramref name="interfaceName"/> is a valid interface name; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="interfaceName"/> is <see langword="null"/>.</exception>
    public static bool IsValidInterfaceName(string interfaceName)
    {
        ArgumentNullException.ThrowIfNull(interfaceName);

        return IsValidInterfaceNamedTypeIn(MaxNestingDepth, interfaceName.Length, interfaceName, 0);
    }

    /// <summary>
    /// Returns an explicit implementation name built from an interface name and a method identifier.
    /// </summary>
    /// <param name="interfaceName">The interface name.</param>
    /// <param name="identifier">The identifier of the implemented method.</param>
    /// <exception cref="ArgumentNullException"><paramref name="interfaceName"/> or <paramref name="identifier"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="interfaceName"/> is not a valid interface name, or <paramref name="identifier"/> is not a valid identifier.</exception>
    public static string ToExplicitImplementationName(string interfaceName, string identifier)
    {
        if (!IsValidInterfaceName(interfaceName))
            throw new ArgumentException($"'{interfaceName}' is not a valid interface name, or is nested too deeply.", nameof(interfaceName));

        ThrowIfInvalidIdentifier(identifier);

        return $"{interfaceName}{InterfaceSeparator}{identifier}";
    }

    /// <summary>
    /// Returns an explicit implementation name built from an interface name and a method identifier.
    /// </summary>
    /// <param name="parts">The interface name and the identifier of the implemented method.</param>
    /// <exception cref="ArgumentNullException">The interface name or the identifier in <paramref name="parts"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The interface name in <paramref name="parts"/> is not a valid interface name, or the identifier is not a valid identifier.</exception>
    public static string ToExplicitImplementationName((string InterfaceName, string Identifier) parts)
        => ToExplicitImplementationName(parts.InterfaceName, parts.Identifier);

    /// <summary>
    /// Gets the interface name and the method identifier of an explicit implementation name.
    /// </summary>
    /// <param name="explicitImplementationName">The explicit implementation name.</param>
    /// <param name="parts">The interface name and the identifier of the implemented method upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="explicitImplementationName"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="explicitImplementationName"/> is <see langword="null"/>.</exception>
    public static bool TryParseExplicitImplementationName(string explicitImplementationName, out (string InterfaceName, string Identifier) parts)
    {
        ArgumentNullException.ThrowIfNull(explicitImplementationName);

        if (!IsValidNonNullExplicitImplementationName(explicitImplementationName))
        {
            parts = (string.Empty, string.Empty);
            return false;
        }

        int SeparatorIndex = explicitImplementationName.LastIndexOf(InterfaceSeparator);

        parts = (explicitImplementationName[..SeparatorIndex], explicitImplementationName[(SeparatorIndex + 1)..]);
        return true;
    }
}
