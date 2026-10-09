namespace CSharpV.Models;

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
            => StringFormatHelper.TryParseNamespaceQualifiedName(fullTypeName.Namespace, out _);

        /// <summary>
        /// Gets a value indicating whether the <see cref="FullTypeName.TypeName"/> member is valid.
        /// </summary>
        public bool IsTypeNameValid
            => StringFormatHelper.TryParseTypeName(fullTypeName.TypeName, out _);

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => fullTypeName.IsNamespaceValid && fullTypeName.IsTypeNameValid;
    }
#pragma warning restore CA1034
}
