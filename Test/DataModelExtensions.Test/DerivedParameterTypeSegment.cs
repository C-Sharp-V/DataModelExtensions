namespace CSharpV.Models.Test;

using System.Collections.Immutable;
using System.Diagnostics;

[DebuggerDisplay("{Identifier,nq}")]
internal record DerivedParameterTypeSegment(string Identifier, ImmutableArray<string> TypeArguments) : ParameterTypeSegment(Identifier, TypeArguments);
