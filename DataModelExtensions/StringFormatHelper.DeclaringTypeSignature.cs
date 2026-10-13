namespace CSharpV.Models;

using System;

/// <content>
/// Contains the methods for declaring type signatures.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a declaring type signature built from a namespace qualified name, an identifier and a number of type parameters.
    /// </summary>
    /// <param name="namespaceQualifiedName">The namespace qualified name.</param>
    /// <param name="identifier">The identifier.</param>
    /// <param name="genericParameterCount">The number of type parameters.</param>
    /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> or <paramref name="identifier"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="namespaceQualifiedName"/> is not a valid namespace qualified name, or <paramref name="identifier"/> is not a valid identifier.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="genericParameterCount"/> is negative.</exception>
    public static string ToDeclaringTypeSignature(string namespaceQualifiedName, string identifier, int genericParameterCount)
    {
        ThrowIfInvalidNamespace(namespaceQualifiedName);

        return $"{namespaceQualifiedName}{Separator}{ToTypeName(identifier, genericParameterCount)}";
    }

    /// <summary>
    /// Returns a declaring type signature built from a namespace qualified name, an identifier and a number of type parameters.
    /// </summary>
    /// <param name="parts">The namespace qualified name, the identifier and the number of type parameters.</param>
    /// <exception cref="ArgumentNullException">The namespace qualified name or the identifier in <paramref name="parts"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The namespace qualified name or the identifier in <paramref name="parts"/> is not valid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The number of type parameters in <paramref name="parts"/> is negative.</exception>
    public static string ToDeclaringTypeSignature((string NamespaceQualifiedName, string Identifier, int GenericParameterCount) parts)
        => ToDeclaringTypeSignature(parts.NamespaceQualifiedName, parts.Identifier, parts.GenericParameterCount);

    /// <summary>
    /// Gets the namespace qualified name, the identifier and the number of type parameters of a declaring type signature.
    /// </summary>
    /// <param name="declaringTypeSignature">The declaring type signature.</param>
    /// <param name="parts">The namespace qualified name, the identifier and the number of type parameters upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="declaringTypeSignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="declaringTypeSignature"/> is <see langword="null"/>.</exception>
    public static bool TryParseDeclaringTypeSignature(string declaringTypeSignature,
                                                      out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) parts)
    {
        ArgumentNullException.ThrowIfNull(declaringTypeSignature);

        if (!TrySplitNamespace(declaringTypeSignature, out string NamespaceQualifiedName, out string TypeName))
        {
            parts = (NamespaceQualifiedName, string.Empty, 0);
            return false;
        }

        if (!TryParseTypeName(TypeName, out (string Identifier, int GenericParameterCount) TypeNameParts))
        {
            parts = (string.Empty, string.Empty, 0);
            return false;
        }

        parts = (NamespaceQualifiedName, TypeNameParts.Identifier, TypeNameParts.GenericParameterCount);
        return true;
    }
}
