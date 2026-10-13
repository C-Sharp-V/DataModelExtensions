namespace CSharpV.Models;

using System;

/// <content>
/// Contains the methods for full type names.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a full type name built from a <see cref="FullTypeName"/> object.
    /// </summary>
    /// <param name="fullTypeName">The object that contains the namespace and the type name.</param>
    /// <exception cref="ArgumentNullException"><paramref name="fullTypeName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="fullTypeName"/> is not valid.</exception>
    public static string ToFullTypeName(FullTypeName fullTypeName)
    {
        ArgumentNullException.ThrowIfNull(fullTypeName);

        return fullTypeName.IsValid
            ? $"{fullTypeName.Namespace}{Separator}{fullTypeName.TypeName}"
            : throw new ArgumentException("The full type name is not valid.", nameof(fullTypeName));
    }

    /// <summary>
    /// Gets a <see cref="FullTypeName"/> object from a full type name.
    /// </summary>
    /// <param name="fullTypeNameText">The full type name.</param>
    /// <param name="fullTypeName">The object that contains the namespace and the type name upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="fullTypeNameText"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fullTypeNameText"/> is <see langword="null"/>.</exception>
    public static bool TryParseFullTypeName(string fullTypeNameText, out FullTypeName fullTypeName)
    {
        ArgumentNullException.ThrowIfNull(fullTypeNameText);

        if (TrySplitNamespace(fullTypeNameText, out string Namespace, out string TypeName) &&
            TryParseTypeName(TypeName, out _))
        {
            fullTypeName = new(Namespace, TypeName);
            return true;
        }

        fullTypeName = new(string.Empty, string.Empty);
        return false;
    }
}
