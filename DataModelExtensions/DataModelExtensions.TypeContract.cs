namespace CSharpV.Models;

using System;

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
            => NotImplemented(typeContract);

        /// <summary>
        /// Gets a value indicating whether the <see cref="TypeContract.Methods"/> member is valid.
        /// </summary>
        public bool IsMethodsValid
            => NotImplemented(typeContract);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid, when the namespace that contains the type is not known.
        /// </summary>
        public bool IsValid
            => NotImplemented(typeContract);

        /// <summary>
        /// Checks whether the <see cref="TypeContract.Signature"/> member is valid for a type in the specified namespace.
        /// </summary>
        /// <param name="namespaceQualifiedName">The qualified name of the namespace that contains the type.</param>
        public bool IsSignatureValidForNamespace(string namespaceQualifiedName)
            => throw new NotImplementedException();

        /// <summary>
        /// Checks whether the entire instance is valid for a type in the specified namespace.
        /// </summary>
        /// <param name="namespaceQualifiedName">The qualified name of the namespace that contains the type.</param>
        public bool IsValidForNamespace(string namespaceQualifiedName)
            => throw new NotImplementedException();
    }
#pragma warning restore CA1034
}
