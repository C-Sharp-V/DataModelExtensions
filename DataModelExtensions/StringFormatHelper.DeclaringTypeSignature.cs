namespace CSharpV.Models;

using System;
using System.Collections.Immutable;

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
    /// <precondition cref="ArgumentException" condition="Proof.Split(namespaceQualifiedName, '.').All(x =&gt; IdentifierHelper.IsValidIdentifier(x))"><paramref name="namespaceQualifiedName"/> is not a valid namespace qualified name.</precondition>
    /// <precondition cref="ArgumentException" condition="segments.Length &gt; 0 &amp;&amp; segments.Content.All(x =&gt; x is not null &amp;&amp; x.Identifier is not null &amp;&amp; IdentifierHelper.IsValidIdentifier(x.Identifier) &amp;&amp; x.GenericParameterCount &gt;= 0) &amp;&amp; (segments.Length == 1 || segments[0].GenericParameterCount &gt; 0) &amp;&amp; Proof.Fits(segments.Content.Sum(x =&gt; x.GenericParameterCount))"><paramref name="segments"/> is not valid for <see cref="ToTypeName(ReadOnlySpan{TypeSegment})"/>.</precondition>
    /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> is <see langword="null"/>.</exception>
    public static string ToDeclaringTypeSignature(string namespaceQualifiedName, params ReadOnlySpan<TypeSegment> segments)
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
                                                      out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) parts)
    {
        ArgumentNullException.ThrowIfNull(declaringTypeSignature);

        if (!TrySplitNamespace(declaringTypeSignature, Backtick, out string NamespaceQualifiedName, out string TypeName))
        {
            parts = (string.Empty, [], 0);
            return false;
        }

        if (!TryParseTypeName(TypeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) TypeNameParts))
        {
            parts = (string.Empty, [], 0);
            return false;
        }

        parts = (NamespaceQualifiedName, TypeNameParts.Segments, TypeNameParts.GenericParameterCount);
        return true;
    }
}
