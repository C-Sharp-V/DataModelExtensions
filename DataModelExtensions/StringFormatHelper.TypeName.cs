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
    public static string ToTypeName(string identifier, int genericParameterCount)
        => throw new NotImplementedException();

    /// <summary>
    /// Returns a type name built from an identifier and a number of type parameters.
    /// </summary>
    /// <param name="parts">The identifier and the number of type parameters.</param>
    public static string ToTypeName((string Identifier, int GenericParameterCount) parts)
        => throw new NotImplementedException();

    /// <summary>
    /// Gets the identifier and the number of type parameters of a type name.
    /// </summary>
    /// <param name="typeName">The type name.</param>
    /// <param name="parts">The identifier and the number of type parameters upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="typeName"/> is valid; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseTypeName(string typeName, out (string Identifier, int GenericParameterCount) parts)
        => throw new NotImplementedException();
}
