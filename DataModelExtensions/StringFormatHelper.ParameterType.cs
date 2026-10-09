namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <content>
/// Contains the methods for parameter types.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns the parameter type that refers to a type parameter of the declaring type.
    /// </summary>
    /// <param name="typeParameterIndex">The index of the type parameter.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    public static string ToDeclaringTypeParameterType(int typeParameterIndex, int declaringTypeGenericParameterCount)
        => throw new NotImplementedException();

    /// <summary>
    /// Returns the parameter type that refers to a type parameter of the method.
    /// </summary>
    /// <param name="typeParameterIndex">The index of the type parameter.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    public static string ToMethodParameterType(int typeParameterIndex, int methodGenericParameterCount)
        => throw new NotImplementedException();

    /// <summary>
    /// Returns a parameter type built from a namespace qualified name, an identifier and type arguments.
    /// </summary>
    /// <param name="namespaceQualifiedName">The namespace qualified name.</param>
    /// <param name="identifier">The identifier.</param>
    /// <param name="parameters">The type arguments.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    public static string ToParameterType(string namespaceQualifiedName,
                                         string identifier,
                                         IEnumerable<string> parameters,
                                         int declaringTypeGenericParameterCount,
                                         int methodGenericParameterCount)
        => throw new NotImplementedException();

    /// <summary>
    /// Returns a parameter type built from either a type parameter index, or a namespace qualified name, an identifier and type arguments.
    /// </summary>
    /// <param name="parts">The type parameter index, the numbers of type parameters of the declaring type and of the method, the namespace qualified name, the identifier and the type arguments.</param>
    public static string ToParameterType((int TypeParameterIndex,
                                          int DeclaringTypeGenericParameterCount,
                                          int MethodGenericParameterCount,
                                          string NamespaceQualifiedName,
                                          string Identifier,
                                          IEnumerable<string> Parameters) parts)
        => throw new NotImplementedException();

    /// <summary>
    /// Gets either the type parameter index, or the namespace qualified name, the identifier and the type arguments of a parameter type.
    /// </summary>
    /// <param name="parameterType">The parameter type.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parts">The type parameter indexes, the namespace qualified name, the identifier and the type arguments upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="parameterType"/> is valid; otherwise, <see langword="false"/>.</returns>
    public static bool TryParseParameterType(string parameterType,
                                             int declaringTypeGenericParameterCount,
                                             int methodGenericParameterCount,
                                             out (int DeclaringTypeParameterIndex,
                                                  int MethodTypeParameterIndex,
                                                  string NamespaceQualifiedName,
                                                  string Identifier,
                                                  IEnumerable<string> Parameters) parts)
        => throw new NotImplementedException();
}
