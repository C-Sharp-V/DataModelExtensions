namespace CSharpV.Models;

using System;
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
        /// Gets a value indicating whether the <see cref="TypeContract.Methods"/> member is valid.
        /// </summary>
        public bool IsMethodsValid
            => (StringFormatHelper.TryParseDeclaringTypeSignature(typeContract.Signature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts)
                   ? IsMethodsValidForDeclaringType(typeContract, Parts.GenericParameterCount)
                   : typeContract.Methods.All(p => p.IsValid)) &&
               HasNoDuplicateMethods(typeContract);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid, when the namespace that contains the type is not known.
        /// </summary>
        public bool IsValid
            => StringFormatHelper.TryParseDeclaringTypeSignature(typeContract.Signature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts) &&
               IsMethodsValidForDeclaringType(typeContract, Parts.GenericParameterCount) &&
               HasNoDuplicateMethods(typeContract);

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
}
