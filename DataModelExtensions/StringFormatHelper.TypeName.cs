namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using CSharpV.StrykerTools;

/// <content>
/// Contains the methods for type names.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a type name built from type segments, from the outermost containing type to the type itself.
    /// </summary>
    /// <param name="segments">The type segments.</param>
    /// <precondition cref="ArgumentException" condition="StringFormatHelper.AreValidTypeSegments(segments)"><paramref name="segments"/> is empty, contains a <see langword="null"/> element, an element whose identifier is not a valid identifier or whose number of type parameters is negative, has more than one element and a first element with no type parameters, or the total number of type parameters exceeds <see cref="int.MaxValue"/>.</precondition>
    /// <nothrow/>
    public static string ToTypeName(params ReadOnlySpan<TypeSegment> segments)
    {
        if (segments.Length == 0)
            throw new ArgumentException("A type name contains at least one type segment.", nameof(segments));

        List<string> SegmentTextList = [];
        long TotalGenericParameterCount = 0;

        foreach (TypeSegment Segment in segments)
        {
            SegmentTextList.Add(ToTypeSegment(Segment, nameof(segments)));
            TotalGenericParameterCount += Segment.GenericParameterCount;
        }

        ThrowIfInvalidSegmentCounts(segments, TotalGenericParameterCount, nameof(segments));

        return string.Join(Separator, SegmentTextList);
    }

    /// <summary>
    /// Checks whether type segments are valid for <see cref="ToTypeName(ReadOnlySpan{TypeSegment})"/>.
    /// </summary>
    /// <param name="segments">The type segments.</param>
    /// <returns><see langword="true"/> if <paramref name="segments"/> is not empty, contains no <see langword="null"/> element, only elements whose identifier is a valid identifier and whose number of type parameters is not negative, has a first element with type parameters if it has more than one element, and a total number of type parameters that does not exceed <see cref="int.MaxValue"/>; otherwise, <see langword="false"/>.</returns>
    /// <nothrow/>
    public static bool AreValidTypeSegments(ReadOnlySpan<TypeSegment> segments)
        => segments.Length > 0 &&
           AreValidLastTypeSegments(segments.Length, segments, totalGenericParameterCount: 0) &&
           IsValidFirstTypeSegment(segments);

    // An expression, and recursive rather than a loop, so that the translation to Dafny gives a function, which conditions can call. The first parameter is the
    // number of segments left to check, at the end of the span: it decreases at each call, which proves termination.
    /// <summary>
    /// Checks whether the last type segments of a span are valid, and whether the total number of type parameters does not exceed <see cref="int.MaxValue"/>.
    /// </summary>
    /// <param name="remaining">The number of segments to check, at the end of <paramref name="segments"/>.</param>
    /// <param name="segments">The type segments.</param>
    /// <param name="totalGenericParameterCount">The number of type parameters of the segments already checked, which never exceeds <see cref="int.MaxValue"/>, so that adding the number of a segment cannot overflow.</param>
    /// <returns><see langword="true"/> if all segments checked are valid and the total number of type parameters does not exceed <see cref="int.MaxValue"/>, including when <paramref name="remaining"/> is zero or negative; otherwise, <see langword="false"/>.</returns>
    /// <precondition cref="ArgumentOutOfRangeException" condition="remaining &lt;= segments.Length &amp;&amp; totalGenericParameterCount &lt;= int.MaxValue"><paramref name="remaining"/> is greater than the number of elements in <paramref name="segments"/>, or <paramref name="totalGenericParameterCount"/> is greater than <see cref="int.MaxValue"/>.</precondition>
    private static bool AreValidLastTypeSegments(int remaining, ReadOnlySpan<TypeSegment> segments, long totalGenericParameterCount)
        => remaining <= 0 ||
           (IsValidTypeSegment(segments[^remaining]) &&
            totalGenericParameterCount + segments[^remaining].GenericParameterCount <= int.MaxValue &&
            AreValidLastTypeSegments(remaining - 1, segments, totalGenericParameterCount + segments[^remaining].GenericParameterCount));

    /// <summary>
    /// Gets the type segments and the total number of type parameters of a type name.
    /// </summary>
    /// <param name="typeName">The type name.</param>
    /// <param name="parts">The type segments and the total number of type parameters upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="typeName"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="typeName"/> is <see langword="null"/>.</exception>
    public static bool TryParseTypeName(string typeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) parts)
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

        ImmutableArray<TypeSegment> Segments = [.. SegmentList];

        if (!AreValidSegmentCounts(Segments.AsSpan(), TotalGenericParameterCount))
        {
            parts = ([], 0);
            return false;
        }

        parts = (Segments, (int)TotalGenericParameterCount);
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

    private static bool IsValidTypeSegment(TypeSegment segment)
        => segment is not null &&
           segment.Identifier is not null &&
           IdentifierHelper.IsValidNonNullIdentifier(segment.Identifier) &&
           segment.GenericParameterCount >= 0;

    private static bool IsValidFirstTypeSegment(ReadOnlySpan<TypeSegment> segments)
        => segments.Length == 1 || segments[0].GenericParameterCount > 0;

    private static bool AreValidSegmentCounts(ReadOnlySpan<TypeSegment> segments, long totalGenericParameterCount)
        => IsValidFirstTypeSegment(segments) && totalGenericParameterCount <= int.MaxValue;

    private static void ThrowIfInvalidSegmentCounts(ReadOnlySpan<TypeSegment> segments, long totalGenericParameterCount, string parameterName)
    {
        if (!IsValidFirstTypeSegment(segments))
            throw new ArgumentException("A type name with several type segments starts with a type segment that declares type parameters.", parameterName);

        if (totalGenericParameterCount > int.MaxValue)
            throw new ArgumentException("The total number of type parameters exceeds int.MaxValue.", parameterName);
    }

    private static bool TryParseTypeSegment(string text, out TypeSegment segment)
    {
        int BacktickIndex = text.IndexOf(Backtick, StringComparison.Ordinal);
        bool IsGeneric = BacktickIndex.IsFound;

        string Identifier = IsGeneric ? text[..BacktickIndex] : text;
        int GenericParameterCount = 0;
        bool IsCountValid = !IsGeneric || TryParseNumber(text[(BacktickIndex + 1)..], minimum: 1, out GenericParameterCount);

        segment = new(Identifier, GenericParameterCount);
        return IsCountValid && IdentifierHelper.IsValidIdentifier(Identifier);
    }
}
