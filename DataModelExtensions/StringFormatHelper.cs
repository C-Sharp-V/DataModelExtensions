namespace CSharpV.Models;

using System;
using System.Collections.Immutable;

/// <summary>
/// Provides methods to validate the format of the strings used in the data model, and to build these strings from parts or from objects of the data model.
/// </summary>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a namespace qualified name built from identifiers.
    /// </summary>
    /// <param name="parts">The identifiers.</param>
    /// <precondition cref="ArgumentException" condition="parts.Length > 0 &amp;&amp; IdentifierHelper.AreValidIdentifiers(parts)"><paramref name="parts"/> is empty, contains a <see langword="null"/> element, or contains a string that is not a valid identifier.</precondition>
    /// <nothrow/>
    public static string ToNamespaceQualifiedName(params ReadOnlySpan<string> parts)
    {
        if (parts.Length == 0)
            throw new ArgumentException("A namespace qualified name contains at least one identifier.", nameof(parts));

        ThrowIfContainsNull(parts, nameof(parts));

        foreach (string Identifier in parts)
            ThrowIfInvalidIdentifier(Identifier, nameof(parts));

        return string.Join(Separator, parts.ToArray());
    }

    /// <summary>
    /// Checks whether a string is a valid namespace qualified name.
    /// </summary>
    /// <param name="namespaceQualifiedName">The string to check.</param>
    /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> is <see langword="null"/>.</exception>
    public static bool IsValidNamespaceQualifiedName(string namespaceQualifiedName)
    {
        ArgumentNullException.ThrowIfNull(namespaceQualifiedName);

        return IsValidNonNullNamespaceQualifiedName(namespaceQualifiedName);
    }

    /// <summary>
    /// Checks whether a string is a valid namespace qualified name, without throwing for <see langword="null"/>.
    /// </summary>
    /// <param name="namespaceQualifiedName">The string to check.</param>
    /// <returns><see langword="true"/> if <paramref name="namespaceQualifiedName"/> is not <see langword="null"/> and is a valid namespace qualified name; otherwise, <see langword="false"/>.</returns>
    /// <nothrow/>
    public static bool IsValidNonNullNamespaceQualifiedName(string namespaceQualifiedName)
        => namespaceQualifiedName is not null && IdentifierHelper.IsValidNonNullIdentifierList(namespaceQualifiedName, Separator);

    /// <summary>
    /// Gets the identifiers of a namespace qualified name.
    /// </summary>
    /// <param name="namespaceQualifiedName">The namespace qualified name.</param>
    /// <param name="parts">The identifiers upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="namespaceQualifiedName"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> is <see langword="null"/>.</exception>
    public static bool TryParseNamespaceQualifiedName(string namespaceQualifiedName, out ImmutableArray<string> parts)
    {
        ArgumentNullException.ThrowIfNull(namespaceQualifiedName);

        parts = ParseNonNullNamespaceQualifiedName(namespaceQualifiedName);
        return !parts.IsEmpty;
    }

    // The identifiers of a namespace qualified name that is not null, or an empty array if it is not valid. Split returns at least one string, so the identifiers
    // of a valid name are never empty.
    private static ImmutableArray<string> ParseNonNullNamespaceQualifiedName(string namespaceQualifiedName)
        => ToValidIdentifiers(namespaceQualifiedName.Split(Separator));

    private static ImmutableArray<string> ToValidIdentifiers(string[] identifierList)
        => IdentifierHelper.AreValidIdentifiers(identifierList) ? [.. identifierList] : [];
}
