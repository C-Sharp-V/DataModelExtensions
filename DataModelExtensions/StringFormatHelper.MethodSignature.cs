namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <content>
/// Contains the methods for method signatures.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a method signature built from an identifier, a number of type parameters and parameter types.
    /// </summary>
    /// <param name="identifier">The identifier, or <c>#ctor</c> for a constructor.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parameters">The parameter types.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    public static string ToMethodSignature(string identifier,
                                           int methodGenericParameterCount,
                                           IEnumerable<string> parameters,
                                           int declaringTypeGenericParameterCount)
        => throw new NotImplementedException();

    /// <summary>
    /// Returns a method signature built from an identifier, a number of type parameters and parameter types.
    /// </summary>
    /// <param name="parts">The identifier, the number of type parameters of the method and the parameter types.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    public static string ToMethodSignature((string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) parts,
                                           int declaringTypeGenericParameterCount)
        => throw new NotImplementedException();

    /// <summary>
    /// Gets the identifier, the number of type parameters and the parameter types of a method signature.
    /// </summary>
    /// <param name="methodSignature">The method signature.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="parts">The identifier, the number of type parameters of the method and the parameter types upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="methodSignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseMethodSignature(string methodSignature,
                                               int declaringTypeGenericParameterCount,
                                               out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) parts)
        => throw new NotImplementedException();
}
