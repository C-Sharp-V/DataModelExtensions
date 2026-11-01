namespace CSharpV.Models;

using System;
using System.Collections.Immutable;

/// <content>
/// Contains the methods for full method signatures.
/// </content>
public static partial class StringFormatHelper
{
    /// <summary>
    /// Returns a full method signature built from the full name of a method.
    /// </summary>
    /// <param name="fullMethodName">The full name of the method.</param>
    /// <exception cref="ArgumentNullException"><paramref name="fullMethodName"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="fullMethodName"/> is not valid.</exception>
    public static string ToFullMethodSignature(FullMethodName fullMethodName)
    {
        ArgumentNullException.ThrowIfNull(fullMethodName);

        return fullMethodName.IsValid
            ? $"{fullMethodName.Namespace}{Separator}{fullMethodName.TypeName}{Separator}{fullMethodName.Signature}"
            : throw new ArgumentException("The full name of the method is not valid.", nameof(fullMethodName));
    }

    /// <summary>
    /// Gets the full name of a method from a full method signature.
    /// </summary>
    /// <param name="fullMethodSignature">The full method signature.</param>
    /// <param name="fullMethodName">The full name of the method upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="fullMethodSignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fullMethodSignature"/> is <see langword="null"/>.</exception>
    public static bool TryParseFullMethodSignature(string fullMethodSignature, out FullMethodName fullMethodName)
    {
        ArgumentNullException.ThrowIfNull(fullMethodSignature);

        if (!TrySplitMethodSignature(fullMethodSignature, out string FullTypeName, out string MethodSignature) ||
            !TrySplitNamespace(FullTypeName, Backtick, out string Namespace, out string TypeName) ||
            !TryParseTypeName(TypeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) TypeNameParts) ||
            !TryParseMethodSignature(MethodSignature, TypeNameParts.GenericParameterCount, out _))
        {
            fullMethodName = FullMethodName.Empty;
            return false;
        }

        fullMethodName = new(Namespace, TypeName, MethodSignature);
        return true;
    }

    private static bool TrySplitMethodSignature(string text, out string fullTypeName, out string methodSignature)
    {
        if (HasParameterStart(text, out int SeparatorIndex))
        {
            fullTypeName = text[..SeparatorIndex];
            methodSignature = text[(SeparatorIndex + 1)..];
            return true;
        }

        // Stryker disable String,Boolean : the outputs are not read when the method returns false, and returning true with empty outputs is rejected later.
        fullTypeName = string.Empty;
        methodSignature = string.Empty;
        return false;

        // Stryker restore String,Boolean
    }

    // Parameter types and return types contain separators too, so the search stops at the start of the parameters or of the return type.
    private static bool HasParameterStart(string text, out int separatorIndex)
    {
        int ParametersIndex = text.IndexOfAny([ParametersStart, ReturnTypeStart]);
        string Head = HasIndex(ParametersIndex) ? text[..ParametersIndex] : text;
        separatorIndex = Head.LastIndexOf(Separator);

        return HasIndex(separatorIndex);
    }
}
