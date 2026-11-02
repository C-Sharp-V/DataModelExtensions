namespace CSharpV.Models;

using System;

/// <content>
/// Contains the extension for <see cref="Postcondition"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="Postcondition"/>.
    /// </summary>
    /// <param name="postcondition">The instance to validate.</param>
    extension(Postcondition postcondition)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="Postcondition.Condition"/> member is the empty string.
        /// </summary>
        public bool IsConditionEmpty
            => postcondition.Condition.Length == 0;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Postcondition.Source"/> member is valid.
        /// </summary>
        /// <nothrow/>
        public bool IsSourceValid
            => Enum.IsDefined(postcondition.Source);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => !postcondition.IsConditionEmpty && postcondition.IsSourceValid;
    }
#pragma warning restore CA1034
}
