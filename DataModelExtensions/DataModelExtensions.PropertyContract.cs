namespace CSharpV.Models;

using System;

/// <content>
/// Contains the extension for <see cref="PropertyContract"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="PropertyContract"/>.
    /// </summary>
    /// <param name="propertyContract">The instance to validate.</param>
    extension(PropertyContract propertyContract)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="PropertyContract.Signature"/> member is valid, when the number of type parameters of the declaring type is not known.
        /// </summary>
        public bool IsSignatureValid
            => propertyContract.IsSignatureValidForDeclaringType(int.MaxValue);

        /// <summary>
        /// Gets a value indicating whether the <see cref="PropertyContract.InheritDoc"/> member is valid.
        /// The member is valid if it is <see langword="null"/>, equal to <see cref="FullMemberName.Empty"/>, or a valid <see cref="FullMemberName"/> object.
        /// </summary>
        public bool IsInheritDocValid
            => IsValidInheritDoc(propertyContract.InheritDoc);

        /// <summary>
        /// Gets a value indicating whether the <see cref="PropertyContract.GetterContract"/> member is valid.
        /// The member is valid if it is <see langword="null"/>, for a property without a <c>get</c> accessor, or a valid <see cref="MemberContract"/> object.
        /// </summary>
        public bool IsGetterContractValid
            => propertyContract.GetterContract is null || propertyContract.GetterContract.IsValid;

        /// <summary>
        /// Gets a value indicating whether the <see cref="PropertyContract.SetterContract"/> member is valid.
        /// The member is valid if it is <see langword="null"/>, for a property without a <c>set</c> or <c>init</c> accessor, or a valid <see cref="MemberContract"/> object.
        /// </summary>
        public bool IsSetterContractValid
            => propertyContract.SetterContract is null || propertyContract.SetterContract.IsValid;

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid, when the number of type parameters of the declaring type is not known.
        /// </summary>
        public bool IsValid
            => propertyContract.IsValidForDeclaringType(int.MaxValue);

        /// <summary>
        /// Checks whether the <see cref="PropertyContract.Signature"/> member is valid for a declaring type with the specified number of type parameters.
        /// </summary>
        /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
        public bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)
            => StringFormatHelper.TryParsePropertySignature(propertyContract.Signature, declaringTypeGenericParameterCount, out _);

        /// <summary>
        /// Checks whether the entire instance is valid for a declaring type with the specified number of type parameters.
        /// </summary>
        /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
        public bool IsValidForDeclaringType(int declaringTypeGenericParameterCount)
        {
            return propertyContract.IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount) &&
                   propertyContract.IsInheritDocValid &&
                   propertyContract.IsGetterContractValid &&
                   propertyContract.IsSetterContractValid &&
                   HasAccessor(propertyContract) &&
                   IsConsistentWithInheritDoc(propertyContract.InheritDoc, propertyContract.GetterContract) &&
                   IsConsistentWithInheritDoc(propertyContract.InheritDoc, propertyContract.SetterContract);
        }
    }
#pragma warning restore CA1034

    private static bool HasAccessor(PropertyContract propertyContract)
        => propertyContract.GetterContract is not null || propertyContract.SetterContract is not null;
}
