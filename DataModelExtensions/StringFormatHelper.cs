namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <summary>
/// Provides methods to validate the format of the strings used in the data model, and to build these strings from parts.
/// </summary>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a namespace qualified name built from identifiers.
    /// </summary>
    /// <param name="parts">The identifiers.</param>
    public static string ToNamespaceQualifiedName(IEnumerable<string> parts)
        => throw new NotImplementedException();

    /// <summary>
    /// Gets the identifiers of a namespace qualified name.
    /// </summary>
    /// <param name="namespaceQualifiedName">The namespace qualified name.</param>
    /// <param name="parts">The identifiers upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="namespaceQualifiedName"/> is valid; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseNamespaceQualifiedName(string namespaceQualifiedName, out IEnumerable<string> parts)
        => throw new NotImplementedException();
}
