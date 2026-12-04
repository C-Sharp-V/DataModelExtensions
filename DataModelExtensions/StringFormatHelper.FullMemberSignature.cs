namespace CSharpV.Models;

using System;
using System.Collections.Immutable;
using CSharpV.StrykerTools;

/// <content>
/// Contains the methods for full member signatures.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a full member signature built from the full name of a method or property.
    /// </summary>
    /// <param name="fullMemberName">The full name of the member.</param>
    /// <exception cref="ArgumentNullException"><paramref name="fullMemberName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="fullMemberName"/> is not valid.</exception>
    public static string ToFullMemberSignature(FullMemberName fullMemberName)
    {
        ArgumentNullException.ThrowIfNull(fullMemberName);

        return fullMemberName.IsValid
            ? $"{fullMemberName.Namespace}{Separator}{fullMemberName.TypeName}{Separator}{fullMemberName.Signature}"
            : throw new ArgumentException("The full name of the member is not valid.", nameof(fullMemberName));
    }

    /// <summary>
    /// Gets the full name of a method or property from a full member signature.
    /// </summary>
    /// <param name="fullMemberSignature">The full member signature.</param>
    /// <param name="fullMemberName">The full name of the member upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="fullMemberSignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fullMemberSignature"/> is <see langword="null"/>.</exception>
    public static bool TryParseFullMemberSignature(string fullMemberSignature, out FullMemberName fullMemberName)
    {
        ArgumentNullException.ThrowIfNull(fullMemberSignature);

        if (!TrySplitMemberSignature(fullMemberSignature, out string FullTypeName, out string MemberSignature) ||
            !TrySplitNamespace(FullTypeName, Backtick, out string Namespace, out string TypeName) ||
            !TryParseTypeName(TypeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) TypeNameParts) ||
            !IsValidMemberSignature(MemberSignature, TypeNameParts.GenericParameterCount))
        {
            fullMemberName = FullMemberName.Empty;
            return false;
        }

        fullMemberName = new(Namespace, TypeName, MemberSignature);
        return true;
    }

    /// <summary>
    /// Checks whether a string is a valid method signature or a valid property signature.
    /// </summary>
    /// <param name="memberSignature">The string to check.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <exception cref="ArgumentNullException"><paramref name="memberSignature"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    internal static bool IsValidMemberSignature(string memberSignature, int declaringTypeGenericParameterCount)
        => TryParseMethodSignature(memberSignature, declaringTypeGenericParameterCount, out _) ||
           TryParsePropertySignature(memberSignature, declaringTypeGenericParameterCount, out _);

    private static bool TrySplitMemberSignature(string text, out string fullTypeName, out string memberSignature)
    {
        if (HasParameterStart(text, out int SeparatorIndex))
        {
            fullTypeName = text[..SeparatorIndex];
            memberSignature = text[(SeparatorIndex + 1)..];
            return true;
        }

        // Stryker disable String,Boolean : the outputs are not read when the method returns false, and returning true with empty outputs is rejected later.
        fullTypeName = string.Empty;
        memberSignature = string.Empty;
        return false;

        // Stryker restore String,Boolean
    }

    // Parameter types and return types contain separators too, so the search stops at the start of the parameters or of the return type.
    private static bool HasParameterStart(string text, out int separatorIndex)
    {
        int ParametersIndex = text.IndexOfAny([ParametersStart, ReturnTypeStart]);
        string Head = ParametersIndex.IsFound ? text[..ParametersIndex] : text;
        separatorIndex = Head.LastIndexOf(Separator);

        return separatorIndex.IsFound;
    }
}
