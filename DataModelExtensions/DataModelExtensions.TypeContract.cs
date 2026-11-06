namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

/// <content>
/// Contains the extension for <see cref="TypeContract"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="TypeContract"/>.
    /// </summary>
    /// <param name="typeContract">The instance to validate.</param>
    extension(TypeContract typeContract)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="TypeContract.Signature"/> member is valid, when the namespace that contains the type is not known.
        /// </summary>
        public bool IsSignatureValid
            => StringFormatHelper.TryParseDeclaringTypeSignature(typeContract.Signature, out _);

        /// <summary>
        /// Gets a value indicating whether the <see cref="TypeContract.Invariants"/> member is valid.
        /// </summary>
        public bool IsInvariantsValid
            => typeContract.Invariants.All(p => p.IsValid);

        /// <summary>
        /// Gets a value indicating whether the <see cref="TypeContract.Methods"/> member is valid.
        /// </summary>
        public bool IsMethodsValid
            => (StringFormatHelper.TryParseDeclaringTypeSignature(typeContract.Signature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts)
                   ? IsMethodsValidForDeclaringType(typeContract, Parts.GenericParameterCount)
                   : typeContract.Methods.All(p => p.IsValid)) &&
               HasNoDuplicateMethods(typeContract);

        /// <summary>
        /// Gets a value indicating whether the <see cref="TypeContract.Properties"/> member is valid.
        /// </summary>
        public bool IsPropertiesValid
            => (StringFormatHelper.TryParseDeclaringTypeSignature(typeContract.Signature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts)
                   ? IsPropertiesValidForDeclaringType(typeContract, Parts.GenericParameterCount)
                   : typeContract.Properties.All(p => p.IsValid)) &&
               HasNoDuplicateProperties(typeContract) &&
               HasNoPropertyNameConflict(typeContract);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid, when the namespace that contains the type is not known.
        /// </summary>
        public bool IsValid
            => StringFormatHelper.TryParseDeclaringTypeSignature(typeContract.Signature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts) &&
               typeContract.IsInvariantsValid &&
               IsMethodsValidForDeclaringType(typeContract, Parts.GenericParameterCount) &&
               HasNoDuplicateMethods(typeContract) &&
               IsPropertiesValidForDeclaringType(typeContract, Parts.GenericParameterCount) &&
               HasNoDuplicateProperties(typeContract) &&
               HasNoPropertyNameConflict(typeContract) &&
               HasNoMethodPropertyNameConflict(typeContract);

        /// <summary>
        /// Checks whether the <see cref="TypeContract.Signature"/> member is valid for a type in the specified namespace.
        /// </summary>
        /// <param name="namespaceQualifiedName">The qualified name of the namespace that contains the type.</param>
        /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> is <see langword="null"/>.</exception>
        public bool IsSignatureValidForNamespace(string namespaceQualifiedName)
        {
            ArgumentNullException.ThrowIfNull(namespaceQualifiedName);

            return StringFormatHelper.TryParseDeclaringTypeSignature(typeContract.Signature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts) &&
                   string.Equals(Parts.NamespaceQualifiedName, namespaceQualifiedName, StringComparison.Ordinal);
        }

        /// <summary>
        /// Checks whether the entire instance is valid for a type in the specified namespace.
        /// </summary>
        /// <param name="namespaceQualifiedName">The qualified name of the namespace that contains the type.</param>
        /// <exception cref="ArgumentNullException"><paramref name="namespaceQualifiedName"/> is <see langword="null"/>.</exception>
        public bool IsValidForNamespace(string namespaceQualifiedName)
            => typeContract.IsSignatureValidForNamespace(namespaceQualifiedName) && typeContract.IsValid;
    }
#pragma warning restore CA1034

    private static bool IsMethodsValidForDeclaringType(TypeContract typeContract, int declaringTypeGenericParameterCount)
        => typeContract.Methods.All(p => p.IsValidForDeclaringType(declaringTypeGenericParameterCount));

    private static bool HasNoDuplicateMethods(TypeContract typeContract)
        => HasNoDuplicates(typeContract.Methods.Select(p => p.Signature));

    private static bool IsPropertiesValidForDeclaringType(TypeContract typeContract, int declaringTypeGenericParameterCount)
        => typeContract.Properties.All(p => p.IsValidForDeclaringType(declaringTypeGenericParameterCount));

    private static bool HasNoDuplicateProperties(TypeContract typeContract)
        => HasNoDuplicates(typeContract.Properties.Select(p => p.Signature));

    // C# allows several indexers with the same name, but not a property and another property or an indexer with the same name.
    private static bool HasNoPropertyNameConflict(TypeContract typeContract)
        => GetPropertyNames(typeContract).GroupBy(p => p.Identifier, StringComparer.Ordinal)
                                         .All(p => p.Count() == 1 || p.All(item => item.IsIndexer));

    // C# does not allow a method and a property to have the same name, and a full member name relies on it to identify a member.
    private static bool HasNoMethodPropertyNameConflict(TypeContract typeContract)
    {
        HashSet<string> MethodNameSet = new(GetMethodNames(typeContract), StringComparer.Ordinal);

        return !GetPropertyNames(typeContract).Any(p => MethodNameSet.Contains(p.Identifier));
    }

    // Identifiers do not depend on the number of type parameters of the declaring type, so the largest one is used.
    private static IEnumerable<string> GetMethodNames(TypeContract typeContract)
    {
        foreach (MethodContract Method in typeContract.Methods)
            if (StringFormatHelper.TryParseMethodSignature(Method.Signature, int.MaxValue, out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) Parts))
                yield return Parts.Identifier;
    }

    private static IEnumerable<(string Identifier, bool IsIndexer)> GetPropertyNames(TypeContract typeContract)
    {
        foreach (PropertyContract Property in typeContract.Properties)
            if (StringFormatHelper.TryParsePropertySignature(Property.Signature, int.MaxValue, out (string Identifier, ImmutableArray<string> Parameters) Parts))
                yield return (Parts.Identifier, Parts.Parameters.Length > 0);
    }
}
