namespace CSharpV.Models.Test;

using System.Collections.Generic;
using System.Diagnostics;

[DebuggerDisplay("{Identifier,nq}")]
internal record DerivedParameterTypeSegment(string Identifier, IEnumerable<string> TypeArguments) : ParameterTypeSegment(Identifier, TypeArguments);
