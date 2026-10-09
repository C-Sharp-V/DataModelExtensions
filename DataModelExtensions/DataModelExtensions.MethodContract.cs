namespace CSharpV.Models;

using System;

/// <content>
/// Contains the extension for <see cref="MethodContract"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="MethodContract"/>.
    /// </summary>
    /// <param name="methodContract">The instance to validate.</param>
    extension(MethodContract methodContract)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.Signature"/> member is valid, when the number of type parameters of the declaring type is not known.
        /// </summary>
        public bool IsSignatureValid
            => NotImplemented(methodContract);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.InheritDoc"/> member is valid.
        /// </summary>
        public bool IsInheritDocValid
            => NotImplemented(methodContract);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.Preconditions"/> member is valid.
        /// </summary>
        public bool IsPreconditionsValid
            => NotImplemented(methodContract);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.Postconditions"/> member is valid.
        /// </summary>
        public bool IsPostconditionsValid
            => NotImplemented(methodContract);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.Exceptions"/> member is valid.
        /// </summary>
        public bool IsExceptionsValid
            => NotImplemented(methodContract);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid, when the number of type parameters of the declaring type is not known.
        /// </summary>
        public bool IsValid
            => NotImplemented(methodContract);

        /// <summary>
        /// Checks whether the <see cref="MethodContract.Signature"/> member is valid for a declaring type with the specified number of type parameters.
        /// </summary>
        /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
        public bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)
            => throw new NotImplementedException();

        /// <summary>
        /// Checks whether the entire instance is valid for a declaring type with the specified number of type parameters.
        /// </summary>
        /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
        public bool IsValidForDeclaringType(int declaringTypeGenericParameterCount)
            => throw new NotImplementedException();
    }
#pragma warning restore CA1034
}
