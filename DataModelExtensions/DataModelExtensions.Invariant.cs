namespace CSharpV.Models;

using System;

/// <content>
/// Contains the extension for <see cref="Invariant"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="Invariant"/>.
    /// </summary>
    /// <param name="invariant">The instance to validate.</param>
    extension(Invariant invariant)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="Invariant.Condition"/> member is the empty string.
        /// </summary>
        public bool IsConditionEmpty
            => invariant.Condition.Length == 0;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Invariant.Source"/> member is valid.
        /// </summary>
        /// <nothrow/>
        public bool IsSourceValid
            => Enum.IsDefined(invariant.Source);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => !invariant.IsConditionEmpty && invariant.IsSourceValid;
    }
#pragma warning restore CA1034
}
