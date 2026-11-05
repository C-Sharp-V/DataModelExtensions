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
            => methodContract.IsSignatureValidForDeclaringType(int.MaxValue);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.InheritDoc"/> member is valid.
        /// The member is valid if it is <see langword="null"/>, equal to <see cref="FullMemberName.Empty"/>, or a valid <see cref="FullMemberName"/> object.
        /// </summary>
        public bool IsInheritDocValid
            => IsValidInheritDoc(methodContract.InheritDoc);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.Contract"/> member is valid.
        /// </summary>
        public bool IsContractValid
            => methodContract.Contract.IsValid;

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid, when the number of type parameters of the declaring type is not known.
        /// </summary>
        public bool IsValid
            => methodContract.IsValidForDeclaringType(int.MaxValue);

        /// <summary>
        /// Checks whether the <see cref="MethodContract.Signature"/> member is valid for a declaring type with the specified number of type parameters.
        /// </summary>
        /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
        public bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)
            => StringFormatHelper.TryParseMethodSignature(methodContract.Signature, declaringTypeGenericParameterCount, out _);

        /// <summary>
        /// Checks whether the entire instance is valid for a declaring type with the specified number of type parameters.
        /// </summary>
        /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
        public bool IsValidForDeclaringType(int declaringTypeGenericParameterCount)
        {
            return methodContract.IsSignatureValidForDeclaringType(declaringTypeGenericParameterCount) &&
                   methodContract.IsInheritDocValid &&
                   methodContract.IsContractValid &&
                   IsConsistentWithInheritDoc(methodContract.InheritDoc, methodContract.Contract);
        }
    }
#pragma warning restore CA1034

    private static bool IsValidInheritDoc(FullMemberName? inheritDoc)
        => inheritDoc is null ||
           inheritDoc == FullMemberName.Empty ||
           inheritDoc.IsValid;

    // An inherited contract is not stated, so a member that inherits its documentation has an empty contract, or no contract for a missing accessor.
    private static bool IsConsistentWithInheritDoc(FullMemberName? inheritDoc, MemberContract? contract)
        => inheritDoc is null || contract is null || contract == MemberContract.Empty;
}
