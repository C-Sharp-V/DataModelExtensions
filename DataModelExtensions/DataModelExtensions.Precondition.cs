namespace CSharpV.Models;

using System;

/// <content>
/// Contains the extension for <see cref="Precondition"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="Precondition"/>.
    /// </summary>
    /// <param name="precondition">The instance to validate.</param>
    extension(Precondition precondition)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="Precondition.Condition"/> member is the empty string.
        /// </summary>
        public bool IsConditionEmpty
            => precondition.Condition.Length == 0;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Precondition.Exception"/> member is valid.
        /// </summary>
        public bool IsExceptionValid
            => precondition.Exception.IsValid;

        /// <summary>
        /// Gets a value indicating whether the <see cref="Precondition.Source"/> member is valid.
        /// </summary>
        /// <nothrow/>
        public bool IsSourceValid
            => Enum.IsDefined(precondition.Source);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => !precondition.IsConditionEmpty && precondition.IsExceptionValid && precondition.IsSourceValid;
    }
#pragma warning restore CA1034
}
