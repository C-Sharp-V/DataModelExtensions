namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <content>
/// Contains the detection of duplicates in collections.
/// </content>
public static partial class DataModelExtensions
{
    // A loop rather than keys.All(KeySet.Add), since the translation to Dafny accepts a method group only for a function that has no effect.
    private static bool HasNoDuplicates(IEnumerable<string> keys)
    {
        HashSet<string> KeySet = new(StringComparer.Ordinal);

        foreach (string Key in keys)
            if (!KeySet.Add(Key))
                return false;

        return true;
    }
}
