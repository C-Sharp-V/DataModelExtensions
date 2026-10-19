namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <content>
/// Contains the methods for declaring type signatures.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a declaring type signature built from a namespace qualified name and type segments, from the outermost containing type to the declaring type itself.
    /// </summary>
    /// <param name="namespaceQualifiedName">The namespace qualified name.</param>
    /// <param name="segments">The type segments.</param>
    /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> or <paramref name="segments"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="namespaceQualifiedName"/> is not a valid namespace qualified name, or <paramref name="segments"/> is not valid for <see cref="ToTypeName(IEnumerable{TypeSegment})"/>.</exception>
    public static string ToDeclaringTypeSignature(string namespaceQualifiedName, IEnumerable<TypeSegment> segments)
    {
        ThrowIfInvalidNamespace(namespaceQualifiedName);

        return $"{namespaceQualifiedName}{Separator}{ToTypeName(segments)}";
    }

    /// <summary>
    /// Gets the namespace qualified name, the type segments and the total number of type parameters of a declaring type signature.
    /// </summary>
    /// <param name="declaringTypeSignature">The declaring type signature.</param>
    /// <param name="parts">The namespace qualified name, the type segments and the total number of type parameters upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="declaringTypeSignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="declaringTypeSignature"/> is <see langword="null"/>.</exception>
    public static bool TryParseDeclaringTypeSignature(string declaringTypeSignature,
                                                      out (string NamespaceQualifiedName, IEnumerable<TypeSegment> Segments, int GenericParameterCount) parts)
    {
        ArgumentNullException.ThrowIfNull(declaringTypeSignature);

        if (!TrySplitNamespace(declaringTypeSignature, Backtick, out string NamespaceQualifiedName, out string TypeName))
        {
            parts = (string.Empty, [], 0);
            return false;
        }

        if (!TryParseTypeName(TypeName, out (IEnumerable<TypeSegment> Segments, int GenericParameterCount) TypeNameParts))
        {
            parts = (string.Empty, [], 0);
            return false;
        }

        parts = (NamespaceQualifiedName, TypeNameParts.Segments, TypeNameParts.GenericParameterCount);
        return true;
    }
}
