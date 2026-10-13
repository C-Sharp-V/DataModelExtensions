namespace CSharpV.Models;

using System.Linq;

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
            => StringFormatHelper.TryParseNamespaceQualifiedName(namespaceContract.Namespace, out _);

        /// <summary>
        /// Gets a value indicating whether the <see cref="NamespaceContract.Types"/> member is valid.
        /// </summary>
        public bool IsTypesValid
            => (namespaceContract.IsNamespaceValid
                   ? namespaceContract.Types.All(p => p.IsValidForNamespace(namespaceContract.Namespace))
                   : namespaceContract.Types.All(p => p.IsValid)) &&
               HasNoDuplicates(namespaceContract.Types.Select(p => p.Signature));

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => namespaceContract.IsNamespaceValid && namespaceContract.IsTypesValid;
    }
#pragma warning restore CA1034
}
