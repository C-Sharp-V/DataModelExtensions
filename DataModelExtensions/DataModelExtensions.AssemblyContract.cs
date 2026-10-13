namespace CSharpV.Models;

using System.Linq;

/// <content>
/// Contains the extension for <see cref="AssemblyContract"/>.
/// </content>
#pragma warning disable CA1708 // Identifiers should differ by more than case: the analyzer mistakes the extension blocks of this class for members with the same name.
public static partial class DataModelExtensions
#pragma warning restore CA1708
{
#pragma warning disable CA1034 // Nested types should not be visible: the analyzer mistakes an extension block for a nested type.
    /// <summary>
    /// Provides validation members for <see cref="AssemblyContract"/>.
    /// </summary>
    /// <param name="assemblyContract">The instance to validate.</param>
    extension(AssemblyContract assemblyContract)
    {
        /// <summary>
        /// Gets a value indicating whether the <see cref="AssemblyContract.Namespaces"/> member is valid.
        /// </summary>
        public bool IsNamespacesValid
            => assemblyContract.Namespaces.All(p => p.IsValid) &&
               HasNoDuplicates(assemblyContract.Namespaces.Select(p => p.Namespace));

        /// <summary>
        /// Gets a value indicating whether the entire instance is valid.
        /// </summary>
        public bool IsValid
            => assemblyContract.IsNamespacesValid;
    }
#pragma warning restore CA1034
}
