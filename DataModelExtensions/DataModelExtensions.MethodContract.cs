namespace CSharpV.Models;

using System;
using System.Linq;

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
        /// The member is valid if it is <see langword="null"/>, equal to <see cref="FullMethodName.Empty"/>, or a valid <see cref="FullMethodName"/> object.
        /// </summary>
        public bool IsInheritDocValid
            => methodContract.InheritDoc is null ||
               methodContract.InheritDoc == FullMethodName.Empty ||
               methodContract.InheritDoc.IsValid;

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.Preconditions"/> member is valid.
        /// </summary>
        public bool IsPreconditionsValid
            => methodContract.Preconditions.All(p => p.IsValid);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.Postconditions"/> member is valid.
        /// </summary>
        public bool IsPostconditionsValid
            => methodContract.Postconditions.All(p => p.IsValid);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MethodContract.Exceptions"/> member is valid.
        /// </summary>
        public bool IsExceptionsValid
            => methodContract.Exceptions.All(p => p.IsValid);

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
                   methodContract.IsPreconditionsValid &&
                   methodContract.IsPostconditionsValid &&
                   methodContract.IsExceptionsValid &&
                   IsConsistent(methodContract);
        }
    }
#pragma warning restore CA1034

    private static bool IsConsistent(MethodContract methodContract)
        => methodContract.InheritDoc is null
            ? !methodContract.NoThrow || methodContract.Exceptions.IsEmpty
            : methodContract.Preconditions.IsEmpty &&
              methodContract.Postconditions.IsEmpty &&
              methodContract.Exceptions.IsEmpty &&
              !methodContract.NoThrow;
}
