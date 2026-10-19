namespace CSharpV.Models;

using System.Diagnostics;

/// <summary>
/// Represents the part of a type name that names one type: the type itself, or one of the types that contain it.
/// </summary>
/// <param name="Identifier">The identifier of the type.</param>
/// <param name="GenericParameterCount">The number of type parameters that the type declares, not including those of the types that contain it.</param>
[DebuggerDisplay("{Identifier,nq}`{GenericParameterCount}")]
public record TypeSegment(string Identifier, int GenericParameterCount);
