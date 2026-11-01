namespace CSharpV.Models;

using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

/// <summary>
/// Represents the part of a parameter type that names one type, with its type arguments: the type itself, or one of the types that contain it.
/// </summary>
/// <param name="Identifier">The identifier of the type.</param>
/// <param name="TypeArguments">The type arguments of the type parameters that the type declares, each one a parameter type.</param>
[DebuggerDisplay("{Identifier,nq}")]
public record ParameterTypeSegment(string Identifier, ImmutableArray<string> TypeArguments)
{
    #region Properties
    /// <summary>
    /// Gets the type arguments of the type parameters that the type declares, each one a parameter type. Empty if the type declares no type parameters.
    /// </summary>
    public ImmutableArray<string> TypeArguments { get; init => field = value.IsDefault ? [] : value; } = TypeArguments.IsDefault ? [] : TypeArguments;
    #endregion

    #region Equality
    /// <inheritdoc/>
    public virtual bool Equals(ParameterTypeSegment? other)
        => other is not null &&
           EqualityContract == other.EqualityContract &&
           string.Equals(Identifier, other.Identifier, StringComparison.Ordinal) &&
           TypeArguments.SequenceEqual(other.TypeArguments, StringComparer.Ordinal);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        HashCode Hash = default;
        Hash.Add(EqualityContract);
        Hash.Add(Identifier, StringComparer.Ordinal);

        foreach (string TypeArgument in TypeArguments)
            Hash.Add(TypeArgument, StringComparer.Ordinal);

        return Hash.ToHashCode();
    }
    #endregion
}
