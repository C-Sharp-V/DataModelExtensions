namespace CSharpV.Models;

using System;

/// <summary>
/// Provides validation extensions for the classes of the data model.
/// </summary>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="FullTypeName"/>.
    /// </summary>
    /// <param name="fullTypeName">The instance to validate.</param>
    extension(FullTypeName fullTypeName)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="FullTypeName.Namespace"/> member is valid.
        /// </summary>
        public bool IsNamespaceValid
            => NotImplemented(fullTypeName);

        /// <summary>
        /// Gets a value indicating whether the <see cref="FullTypeName.TypeName"/> member is valid.
        /// </summary>
        public bool IsTypeNameValid
            => NotImplemented(fullTypeName);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => NotImplemented(fullTypeName);
    }
#pragma warning restore CA1034

    // A property stub cannot throw NotImplementedException itself: the analyzers reject it in a getter (CA1065), and require the getter to use its instance (CA1822).
    private static bool NotImplemented(object instance)
        => throw new NotImplementedException();
}
