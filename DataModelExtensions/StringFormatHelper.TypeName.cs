namespace CSharpV.Models;

using System;
using System.Collections.Generic;

/// <content>
/// Contains the methods for type names.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a type name built from type segments, from the outermost containing type to the type itself.
    /// </summary>
    /// <param name="segments">The type segments.</param>
    /// <exception cref="ArgumentNullException"><paramref name="segments"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="segments"/> is empty, contains a <see langword="null"/> element, an element whose identifier is not a valid identifier or whose number of type parameters is negative, has more than one element and a first element with no type parameters, or the total number of type parameters exceeds <see cref="int.MaxValue"/>.</exception>
    public static string ToTypeName(IEnumerable<TypeSegment> segments)
    {
        ArgumentNullException.ThrowIfNull(segments);

        List<TypeSegment> SegmentList = [.. segments];

        if (SegmentList.Count == 0)
            throw new ArgumentException("A type name contains at least one type segment.", nameof(segments));

        List<string> SegmentTextList = [];
        long TotalGenericParameterCount = 0;

        foreach (TypeSegment Segment in SegmentList)
        {
            SegmentTextList.Add(ToTypeSegment(Segment, nameof(segments)));
            TotalGenericParameterCount += Segment.GenericParameterCount;
        }

        ThrowIfInvalidSegmentCounts(SegmentList, TotalGenericParameterCount, nameof(segments));

        return string.Join(Separator, SegmentTextList);
    }

    /// <summary>
    /// Gets the type segments and the total number of type parameters of a type name.
    /// </summary>
    /// <param name="typeName">The type name.</param>
    /// <param name="parts">The type segments and the total number of type parameters upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="typeName"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="typeName"/> is <see langword="null"/>.</exception>
    public static bool TryParseTypeName(string typeName, out (IEnumerable<TypeSegment> Segments, int GenericParameterCount) parts)
    {
        ArgumentNullException.ThrowIfNull(typeName);

        List<TypeSegment> SegmentList = [];
        long TotalGenericParameterCount = 0;

        foreach (string SegmentText in typeName.Split(Separator))
        {
            if (!TryParseTypeSegment(SegmentText, out TypeSegment Segment))
            {
                parts = ([], 0);
                return false;
            }

            SegmentList.Add(Segment);
            TotalGenericParameterCount += Segment.GenericParameterCount;
        }

        if ((SegmentList.Count > 1 && SegmentList[0].GenericParameterCount == 0) || TotalGenericParameterCount > int.MaxValue)
        {
            parts = ([], 0);
            return false;
        }

        parts = (SegmentList, (int)TotalGenericParameterCount);
        return true;
    }

    private static string ToTypeSegment(TypeSegment segment, string parameterName)
    {
        TypeSegment Segment = segment ?? throw new ArgumentException("The collection contains a null element.", parameterName);
        string Identifier = Segment.Identifier ?? throw new ArgumentException("The identifier of a type segment is null.", parameterName);
        ThrowIfInvalidIdentifier(Identifier, parameterName);

        return Segment.GenericParameterCount switch
        {
            < 0 => throw new ArgumentException("The number of type parameters of a type segment is negative.", parameterName),
            0 => Identifier,
            _ => $"{Identifier}{Backtick}{Segment.GenericParameterCount}",
        };
    }

    private static void ThrowIfInvalidSegmentCounts(List<TypeSegment> segmentList, long totalGenericParameterCount, string parameterName)
    {
        if (segmentList.Count > 1 && segmentList[0].GenericParameterCount == 0)
            throw new ArgumentException("A type name with several type segments starts with a type segment that declares type parameters.", parameterName);

        if (totalGenericParameterCount > int.MaxValue)
            throw new ArgumentException("The total number of type parameters exceeds int.MaxValue.", parameterName);
    }

    private static bool TryParseTypeSegment(string text, out TypeSegment segment)
    {
        int BacktickIndex = text.IndexOf(Backtick, StringComparison.Ordinal);
        bool IsGeneric = HasIndex(BacktickIndex);

        string Identifier = IsGeneric ? text[..BacktickIndex] : text;
        int GenericParameterCount = 0;
        bool IsCountValid = !IsGeneric || TryParseNumber(text[(BacktickIndex + 1)..], minimum: 1, out GenericParameterCount);

        segment = new(Identifier, GenericParameterCount);
        return IsCountValid && IdentifierHelper.IsValidIdentifier(Identifier);
    }
}
