namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

/// <content>
/// Contains the parsing and validation methods shared by all formats.
/// </content>
public static partial class StringFormatHelper
{
    private const char Separator = '.';
    private const char ListSeparator = ',';
    private const char Backtick = '`';
    private const string DoubleBacktick = "``";
    private const char TypeArgumentsStart = '{';
    private const char TypeArgumentsEnd = '}';
    private const int IgnoredValue = -1;

    private static bool TryParseNumber(string text, int minimum, out int value)
    {
        bool IsCanonical = text.Length > 0 &&
                           !text.AsSpan().ContainsAnyExceptInRange('0', '9') &&
                           (text.Length == 1 || text[0] != '0');

        if (IsCanonical && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value) && value >= minimum)
            return true;

        value = 0;
        return false;
    }

    // A doc ID does not tell a containing type that declares no type parameters from a namespace, so the name starts at the first part that has the marker, or is the last part.
    private static bool TrySplitNamespace(string text, char marker, out string namespaceQualifiedName, out string name)
    {
        int SeparatorIndex = GetNamespaceEnd(text, marker);

        if (HasIndex(SeparatorIndex) && IsValidNamespaceQualifiedName(text[..SeparatorIndex]))
        {
            namespaceQualifiedName = text[..SeparatorIndex];
            name = text[(SeparatorIndex + 1)..];
            return true;
        }

        // Stryker disable String,Boolean : the outputs are not read when the method returns false, and returning true with empty outputs is rejected later.
        namespaceQualifiedName = string.Empty;
        name = string.Empty;
        return false;

        // Stryker restore String,Boolean
    }

    // The index of the last dot before the first occurrence of the marker, or -1 if there is none.
    private static int GetNamespaceEnd(string text, char marker)
    {
        int MarkerIndex = text.IndexOf(marker, StringComparison.Ordinal);
        string Head = HasIndex(MarkerIndex) ? text[..MarkerIndex] : text;

        return Head.LastIndexOf(Separator);
    }

    private static void SplitArguments(string text, char start, char end, out string head, out List<string> argumentList)
    {
        int StartIndex = text.IndexOf(start, StringComparison.Ordinal);

        if (!HasIndex(StartIndex))
        {
            head = text;
            argumentList = [];
        }
        else if (text[^1] == end)
        {
            head = text[..StartIndex];
            argumentList = SplitList(text[(StartIndex + 1)..^1], ListSeparator);
        }
        else
        {
            head = text;
            argumentList = [];
        }
    }

    // Separators inside type arguments or array suffixes belong to a nested list or to the bounds of an array. Items are not validated here: each one is parsed by the caller, and this rejects any item with unbalanced brackets.
    private static List<string> SplitList(string list, char separator)
    {
        List<string> ItemList = [];
        int Depth = 0;
        int ItemStart = 0;

        for (int i = 0; i < list.Length; i++)
        {
            char Character = list[i];

            if (Character is TypeArgumentsStart or ArraySuffixStart)
            {
                Depth++;
            }
            else if (Character is TypeArgumentsEnd or ArraySuffixEnd)
            {
                Depth--;
            }
            else if (Character == separator && Depth == 0)
            {
                ItemList.Add(list[ItemStart..i]);
                ItemStart = i + 1;
            }
        }

        ItemList.Add(list[ItemStart..]);

        return ItemList;
    }

    private static bool IsValidParameterList(ReadOnlySpan<string> parameters, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => AreValidLastParameters(parameters.Length, parameters, declaringTypeGenericParameterCount, methodGenericParameterCount);

    private static bool ContainsNull(ReadOnlySpan<string> items)
    {
        foreach (string Item in items)
            if (Item is null)
                return true;

        return false;
    }

    private static void ThrowIfContainsNull(ReadOnlySpan<string> items, string parameterName)
    {
        if (ContainsNull(items))
            throw new ArgumentException("The collection contains a null element.", parameterName);
    }

    private static void ThrowIfInvalidIdentifier(string identifier, [CallerArgumentExpression(nameof(identifier))] string? parameterName = null)
    {
        if (!IdentifierHelper.IsValidIdentifier(identifier))
            throw new ArgumentException($"'{identifier}' is not a valid identifier.", parameterName);
    }

    private static void ThrowIfInvalidNamespace(string namespaceQualifiedName, [CallerArgumentExpression(nameof(namespaceQualifiedName))] string? parameterName = null)
    {
        if (!IsValidNamespaceQualifiedName(namespaceQualifiedName))
            throw new ArgumentException($"'{namespaceQualifiedName}' is not a valid namespace qualified name.", parameterName);
    }

    private static void ThrowIfInvalidParameterList(ReadOnlySpan<string> parameters,
                                                    int declaringTypeGenericParameterCount,
                                                    int methodGenericParameterCount,
                                                    string parameterName)
    {
        if (!IsValidParameterList(parameters, declaringTypeGenericParameterCount, methodGenericParameterCount))
            throw new ArgumentException($"'{string.Join(ListSeparator, parameters.ToArray())}' contains an invalid parameter.", parameterName);
    }

    // Stryker disable once Equality : an index of zero leaves an empty string, which is rejected later.
    private static bool HasIndex(int index)
        => index >= 0;

    // Stryker disable once Equality : an index of zero leaves an empty string, which is rejected later.
    private static bool HasLength(int length)
        => length > 0;
}
