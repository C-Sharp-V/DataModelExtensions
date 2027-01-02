namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using CSharpV.StrykerTools;

/// <content>
/// Contains the methods for explicit implementation names.
/// </content>
public static partial class StringFormatHelper
{
    private const char InterfaceSeparator = '#';
    private const char NullableSuffix = '?';

    /// <summary>
    /// Checks whether a string is a valid interface name, in the encoding of explicit implementation names.
    /// </summary>
    /// <param name="interfaceName">The interface name.</param>
    /// <returns><see langword="true"/> if <paramref name="interfaceName"/> is a valid interface name; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="interfaceName"/> is <see langword="null"/>.</exception>
    public static bool IsValidInterfaceName(string interfaceName)
    {
        ArgumentNullException.ThrowIfNull(interfaceName);

        return IsValidInterfaceNamedType(interfaceName, MaxNestingDepth);
    }

    /// <summary>
    /// Returns an explicit implementation name built from an interface name and a method identifier.
    /// </summary>
    /// <param name="interfaceName">The interface name.</param>
    /// <param name="identifier">The identifier of the implemented method.</param>
    /// <precondition cref="ArgumentException" condition="Proof.Succeeds(StringFormatHelper.IsValidInterfaceName(interfaceName))"><paramref name="interfaceName"/> is not a valid interface name.</precondition>
    /// <precondition cref="ArgumentException" condition="IdentifierHelper.IsValidIdentifier(identifier)"><paramref name="identifier"/> is not a valid identifier.</precondition>
    /// <exception cref="ArgumentNullException"><paramref name="interfaceName"/> or <paramref name="identifier"/> is <see langword="null"/>.</exception>
    public static string ToExplicitImplementationName(string interfaceName, string identifier)
    {
        if (!IsValidInterfaceName(interfaceName))
            throw new ArgumentException($"'{interfaceName}' is not a valid interface name, or is nested too deeply.", nameof(interfaceName));

        ThrowIfInvalidIdentifier(identifier);

        return $"{interfaceName}{InterfaceSeparator}{identifier}";
    }

    /// <summary>
    /// Returns an explicit implementation name built from an interface name and a method identifier.
    /// </summary>
    /// <param name="parts">The interface name and the identifier of the implemented method.</param>
    /// <precondition cref="ArgumentException" condition="Proof.Succeeds(StringFormatHelper.IsValidInterfaceName(parts.InterfaceName))">The interface name in <paramref name="parts"/> is not a valid interface name.</precondition>
    /// <precondition cref="ArgumentException" condition="IdentifierHelper.IsValidIdentifier(parts.Identifier)">The identifier in <paramref name="parts"/> is not a valid identifier.</precondition>
    /// <exception cref="ArgumentNullException">The interface name or the identifier in <paramref name="parts"/> is <see langword="null"/>.</exception>
    public static string ToExplicitImplementationName((string InterfaceName, string Identifier) parts)
        => ToExplicitImplementationName(parts.InterfaceName, parts.Identifier);

    /// <summary>
    /// Gets the interface name and the method identifier of an explicit implementation name.
    /// </summary>
    /// <param name="explicitImplementationName">The explicit implementation name.</param>
    /// <param name="parts">The interface name and the identifier of the implemented method upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="explicitImplementationName"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="explicitImplementationName"/> is <see langword="null"/>.</exception>
    public static bool TryParseExplicitImplementationName(string explicitImplementationName, out (string InterfaceName, string Identifier) parts)
    {
        ArgumentNullException.ThrowIfNull(explicitImplementationName);

        // The identifier contains no number sign, and the number signs of the interface name all come before it.
        int SeparatorIndex = explicitImplementationName.LastIndexOf(InterfaceSeparator);

        if (SeparatorIndex.IsFound)
        {
            string InterfaceName = explicitImplementationName[..SeparatorIndex];
            string Identifier = explicitImplementationName[(SeparatorIndex + 1)..];

            if (IdentifierHelper.IsValidIdentifier(Identifier) && IsValidInterfaceNamedType(InterfaceName, MaxNestingDepth))
            {
                parts = (InterfaceName, Identifier);
                return true;
            }
        }

        parts = (string.Empty, string.Empty);
        return false;
    }

    // A suffix adds one level to the nesting depth of the type that contains it, as for parameter types.
    private static bool IsValidInterfaceType(string type, int maxNestingDepth)
    {
        if (type.EndsWith(NullableSuffix))
            return maxNestingDepth > 0 && IsValidInterfaceType(type[..^1], maxNestingDepth - 1);

        if (type.EndsWith(ArraySuffixEnd))
        {
            return TryParseInterfaceArrayElementType(type, out string ElementType) &&
                maxNestingDepth > 0 &&
                IsValidInterfaceType(ElementType, maxNestingDepth - 1);
        }

        // A type parameter is written with its name, which cannot be checked against the declaring type.
        return IdentifierHelper.IsValidIdentifier(type) || IsValidInterfaceNamedType(type, maxNestingDepth);
    }

    // An array suffix is written with commas only, [] for rank one or [,] for rank two, and contains no left square bracket.
    private static bool TryParseInterfaceArrayElementType(string type, out string elementType)
    {
        int SuffixStartIndex = type.LastIndexOf(ArraySuffixStart);

        if (SuffixStartIndex.IsFound)
        {
            string Commas = type[(SuffixStartIndex + 1)..^1];

            if (Commas.All(p => p == ListSeparator) && Commas.Length < MaxArrayRank)
            {
                elementType = type[..SuffixStartIndex];
                return true;
            }
        }

        elementType = Always.EmptyString;

        // Returning true with an empty output would be rejected later.
        return Always.False;
    }

    // As in documentation IDs, the type segments start at the first part that has type arguments, and the parts before it make the namespace.
    private static bool IsValidInterfaceNamedType(string type, int maxNestingDepth)
    {
        List<string> PartList = SplitList(type, InterfaceSeparator);
        int TypeStartIndex = PartList.FindIndex(p => p.Contains(TypeArgumentsStart, StringComparison.Ordinal));

        if (TypeStartIndex < 0)
            TypeStartIndex = PartList.Count - 1;

        if (TypeStartIndex == 0)
            return false;

        for (int i = 0; i < PartList.Count; i++)
        {
            SplitArguments(PartList[i], TypeArgumentsStart, TypeArgumentsEnd, out string Identifier, out List<string> TypeArgumentList);

            if (!IdentifierHelper.IsValidIdentifier(Identifier) || !IsValidInterfaceTypeArgumentList(TypeArgumentList, maxNestingDepth))
                return false;
        }

        return true;
    }

    // Type arguments add one level to the nesting depth of the type that contains them.
    private static bool IsValidInterfaceTypeArgumentList(List<string> typeArgumentList, int maxNestingDepth)
    {
        if (typeArgumentList.Count == 0)
            return true;

        if (maxNestingDepth <= 0)
            return false;

        foreach (string TypeArgument in typeArgumentList)
            if (!IsValidInterfaceType(TypeArgument, maxNestingDepth - 1))
                return false;

        return true;
    }
}
