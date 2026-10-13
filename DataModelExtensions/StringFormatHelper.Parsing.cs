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

    private static bool TrySplitNamespace(string text, out string namespaceQualifiedName, out string name)
    {
        int SeparatorIndex = text.LastIndexOf(Separator);

        // Stryker disable once Equality : an index of zero leaves an empty identifier, which is rejected either way.
        if (SeparatorIndex >= 0 && TryParseNamespaceQualifiedName(text[..SeparatorIndex], out _))
        {
            namespaceQualifiedName = text[..SeparatorIndex];
            name = text[(SeparatorIndex + 1)..];
            return true;
        }

        namespaceQualifiedName = string.Empty;
        name = text;
        return false;
    }

    private static void SplitArguments(string text, char start, char end, out string head, out List<string> argumentList)
    {
        int StartIndex = text.IndexOf(start, StringComparison.Ordinal);

        // Stryker disable once Equality : an index of zero leaves an empty list, which is rejected either way.
        if (StartIndex < 0)
        {
            head = text;
            argumentList = [];
        }
        else if (text[^1] == end)
        {
            head = text[..StartIndex];
            argumentList = SplitList(text[(StartIndex + 1)..^1]);
        }
        else
        {
            head = text;
            argumentList = [];
        }
    }

    // Separators inside type arguments belong to a nested list. Items are not validated here: each one is parsed as a parameter type by the caller, and this rejects any item with unbalanced brackets.
    private static List<string> SplitList(string list)
    {
        List<string> ItemList = [];
        int Depth = 0;
        int ItemStart = 0;

        for (int i = 0; i < list.Length; i++)
        {
            char Character = list[i];

            if (Character == TypeArgumentsStart)
            {
                Depth++;
            }
            else if (Character == TypeArgumentsEnd)
            {
                Depth--;
            }
            else if (Character == ListSeparator && Depth == 0)
            {
                ItemList.Add(list[ItemStart..i]);
                ItemStart = i + 1;
            }
        }

        ItemList.Add(list[ItemStart..]);

        return ItemList;
    }

    private static bool IsValidParameterTypeList(List<string> parameterTypeList, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => parameterTypeList.TrueForAll(p => TryParseParameterType(p, declaringTypeGenericParameterCount, methodGenericParameterCount, out _));

    private static void ThrowIfContainsNull(List<string> itemList, string parameterName)
    {
        if (itemList.Exists(p => p is null))
            throw new ArgumentException("The collection contains a null element.", parameterName);
    }

    private static void ThrowIfInvalidIdentifier(string identifier, [CallerArgumentExpression(nameof(identifier))] string? parameterName = null)
    {
        if (!IdentifierHelper.IsValidIdentifier(identifier))
            throw new ArgumentException($"'{identifier}' is not a valid identifier.", parameterName);
    }

    private static void ThrowIfInvalidNamespace(string namespaceQualifiedName, [CallerArgumentExpression(nameof(namespaceQualifiedName))] string? parameterName = null)
    {
        if (!TryParseNamespaceQualifiedName(namespaceQualifiedName, out _))
            throw new ArgumentException($"'{namespaceQualifiedName}' is not a valid namespace qualified name.", parameterName);
    }

    private static void ThrowIfInvalidParameterTypeList(List<string> parameterTypeList,
                                                        int declaringTypeGenericParameterCount,
                                                        int methodGenericParameterCount,
                                                        string parameterName)
    {
        if (!IsValidParameterTypeList(parameterTypeList, declaringTypeGenericParameterCount, methodGenericParameterCount))
            throw new ArgumentException($"'{string.Join(ListSeparator, parameterTypeList)}' contains an invalid parameter type.", parameterName);
    }
}
