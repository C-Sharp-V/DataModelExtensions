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
    public static string ToDeclaringTypeSignature(string namespaceQualifiedName, string identifier, int genericParameterCount)
        => throw new NotImplementedException();

    /// <summary>
    /// Returns a declaring type signature built from a namespace qualified name, an identifier and a number of type parameters.
    /// </summary>
    /// <param name="parts">The namespace qualified name, the identifier and the number of type parameters.</param>
    public static string ToDeclaringTypeSignature((string NamespaceQualifiedName, string Identifier, int GenericParameterCount) parts)
        => throw new NotImplementedException();

    /// <summary>
    /// Gets the namespace qualified name, the identifier and the number of type parameters of a declaring type signature.
    /// </summary>
    /// <param name="declaringTypeSignature">The declaring type signature.</param>
    /// <param name="parts">The namespace qualified name, the identifier and the number of type parameters upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="declaringTypeSignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseDeclaringTypeSignature(string declaringTypeSignature,
                                                      out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) parts)
        => throw new NotImplementedException();
}
