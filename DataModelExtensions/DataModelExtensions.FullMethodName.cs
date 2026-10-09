namespace CSharpV.Models;

using System;

/// <content>
/// Contains the extension for <see cref="FullMethodName"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="FullMethodName"/>.
    /// </summary>
    /// <param name="fullMethodName">The instance to validate.</param>
    extension(FullMethodName fullMethodName)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="FullMethodName.Namespace"/> member is valid.
        /// </summary>
        public bool IsNamespaceValid
            => NotImplemented(fullMethodName);

        /// <summary>
        /// Gets a value indicating whether the <see cref="FullMethodName.TypeName"/> member is valid.
        /// </summary>
        public bool IsTypeNameValid
            => NotImplemented(fullMethodName);

        /// <summary>
        /// Gets a value indicating whether the <see cref="FullMethodName.Signature"/> member is valid, when the number of type parameters of the declaring type is not known.
        /// </summary>
        public bool IsSignatureValid
            => NotImplemented(fullMethodName);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => NotImplemented(fullMethodName);

        /// <summary>
        /// Checks whether the <see cref="FullMethodName.Signature"/> member is valid for a declaring type with the specified number of type parameters.
        /// </summary>
        /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
        public bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)
            => throw new NotImplementedException();
    }
#pragma warning restore CA1034
}
