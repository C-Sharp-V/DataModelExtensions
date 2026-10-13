namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using System.Linq;

/// <content>
/// Contains the detection of duplicates in collections.
/// </content>
public static partial class DataModelExtensions
{
    private static bool HasNoDuplicates(IEnumerable<string> keys)
    {
        HashSet<string> KeySet = new(StringComparer.Ordinal);

        return keys.All(KeySet.Add);
    }
}
