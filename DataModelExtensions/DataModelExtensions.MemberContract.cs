namespace CSharpV.Models;

using System;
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
        /// Gets a value indicating whether the <see cref="MemberContract.ThrowBehavior"/> member is valid.
        /// </summary>
        /// <nothrow/>
        public bool IsThrowBehaviorValid
            => Enum.IsDefined(memberContract.ThrowBehavior);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => memberContract.IsPreconditionsValid &&
               memberContract.IsPostconditionsValid &&
               memberContract.IsExceptionsValid &&
               memberContract.IsThrowBehaviorValid &&
               (memberContract.ThrowBehavior != ThrowBehavior.NoThrow || memberContract.Exceptions.IsEmpty);

        /// <summary>
        /// Checks whether the entire instance is valid, and whether the effective contract obtained when the instance completes the specified inherited contract is valid.
        /// </summary>
        /// <param name="inheritedContract">The effective contract of the inherited member, or <see cref="MemberContract.Empty"/> if that member has no contract.</param>
        /// <exception cref="ArgumentNullException"><paramref name="inheritedContract"/> is <see langword="null"/>.</exception>
        public bool IsValidWithInheritedContract(MemberContract inheritedContract)
        {
            ArgumentNullException.ThrowIfNull(inheritedContract);

            return memberContract.IsValid && GetEffectiveContract(memberContract, inheritedContract).IsValid;
        }
    }
#pragma warning restore CA1034

    // The rules are those of the Inherited Contracts section of the data model specification.
    private static MemberContract GetEffectiveContract(MemberContract localContract, MemberContract inheritedContract)
        => new(localContract.Preconditions.IsEmpty ? inheritedContract.Preconditions : localContract.Preconditions,
               inheritedContract.Postconditions.AddRange(localContract.Postconditions),
               localContract.ThrowBehavior == ThrowBehavior.NoThrow ? localContract.Exceptions : inheritedContract.Exceptions.AddRange(localContract.Exceptions),
               localContract.ThrowBehavior == ThrowBehavior.Unspecified ? inheritedContract.ThrowBehavior : localContract.ThrowBehavior);
}
