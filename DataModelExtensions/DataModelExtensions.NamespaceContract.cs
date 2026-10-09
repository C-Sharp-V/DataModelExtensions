namespace CSharpV.Models;

/// <content>
/// Contains the extension for <see cref="NamespaceContract"/>.
/// </content>
public static partial class DataModelExtensions
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="NamespaceContract"/>.
    /// </summary>
    /// <param name="namespaceContract">The instance to validate.</param>
    extension(NamespaceContract namespaceContract)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="NamespaceContract.Namespace"/> member is valid.
        /// </summary>
        public bool IsNamespaceValid
            => NotImplemented(namespaceContract);

        /// <summary>
        /// Gets a value indicating whether the <see cref="NamespaceContract.Types"/> member is valid.
        /// </summary>
        public bool IsTypesValid
            => NotImplemented(namespaceContract);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => NotImplemented(namespaceContract);
    }
#pragma warning restore CA1034
}
