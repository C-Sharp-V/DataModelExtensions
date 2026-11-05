namespace CSharpV.Models;

using System;
using System.Collections.Immutable;

/// <content>
/// Contains the extension for <see cref="FullMemberName"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="FullMemberName"/>.
    /// </summary>
    /// <param name="fullMemberName">The instance to validate.</param>
    extension(FullMemberName fullMemberName)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="FullMemberName.Namespace"/> member is valid.
        /// </summary>
        public bool IsNamespaceValid
            => StringFormatHelper.TryParseNamespaceQualifiedName(fullMemberName.Namespace, out _);

        /// <summary>
        /// Gets a value indicating whether the <see cref="FullMemberName.TypeName"/> member is valid.
        /// </summary>
        public bool IsTypeNameValid
            => StringFormatHelper.TryParseTypeName(fullMemberName.TypeName, out _);

        /// <summary>
        /// Gets a value indicating whether the <see cref="FullMemberName.Signature"/> member is a valid method or property signature, when the number of type parameters of the declaring type is not known.
        /// </summary>
        public bool IsSignatureValid
            => fullMemberName.IsSignatureValidForDeclaringType(int.MaxValue);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => fullMemberName.IsNamespaceValid &&
               StringFormatHelper.TryParseTypeName(fullMemberName.TypeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) Parts) &&
               fullMemberName.IsSignatureValidForDeclaringType(Parts.GenericParameterCount);

        /// <summary>
        /// Checks whether the <see cref="FullMemberName.Signature"/> member is a valid method or property signature for a declaring type with the specified number of type parameters.
        /// </summary>
        /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
        public bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)
            => StringFormatHelper.IsValidMemberSignature(fullMemberName.Signature, declaringTypeGenericParameterCount);
    }
#pragma warning restore CA1034
}
