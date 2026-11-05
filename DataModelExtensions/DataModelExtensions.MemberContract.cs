namespace CSharpV.Models;

using System.Linq;

/// <content>
/// Contains the extension for <see cref="MemberContract"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="MemberContract"/>.
    /// </summary>
    /// <param name="memberContract">The instance to validate.</param>
    extension(MemberContract memberContract)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="MemberContract.Preconditions"/> member is valid.
        /// </summary>
        public bool IsPreconditionsValid
            => memberContract.Preconditions.All(p => p.IsValid);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MemberContract.Postconditions"/> member is valid.
        /// </summary>
        public bool IsPostconditionsValid
            => memberContract.Postconditions.All(p => p.IsValid);

        /// <summary>
        /// Gets a value indicating whether the <see cref="MemberContract.Exceptions"/> member is valid.
        /// </summary>
        public bool IsExceptionsValid
            => memberContract.Exceptions.All(p => p.IsValid);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => memberContract.IsPreconditionsValid &&
               memberContract.IsPostconditionsValid &&
               memberContract.IsExceptionsValid &&
               (!memberContract.NoThrow || memberContract.Exceptions.IsEmpty);
    }
#pragma warning restore CA1034
}
