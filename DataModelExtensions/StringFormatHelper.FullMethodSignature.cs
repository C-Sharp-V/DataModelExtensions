namespace CSharpV.Models;

using System;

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

        TrySplitMethodSignature(fullMethodSignature, out string FullTypeName, out string MethodSignature);

        if (TrySplitNamespace(FullTypeName, out string Namespace, out string TypeName) &&
            TryParseTypeName(TypeName, out (string Identifier, int GenericParameterCount) TypeNameParts) &&
            TryParseMethodSignature(MethodSignature, TypeNameParts.GenericParameterCount, out _))
        {
            fullMethodName = new(Namespace, TypeName, MethodSignature);
            return true;
        }

        fullMethodName = new(string.Empty, string.Empty, string.Empty);
        return false;
    }

    private static void TrySplitMethodSignature(string text, out string fullTypeName, out string methodSignature)
    {
        if (HasParameterStart(text, out int SeparatorIndex))
        {
            fullTypeName = text[..SeparatorIndex];
            methodSignature = text[(SeparatorIndex + 1)..];
        }
        else
        {
            fullTypeName = text;
            methodSignature = text;
        }
    }

    // Parameter types contain separators too, so the search stops at the start of the parameters.
    private static bool HasParameterStart(string text, out int separatorIndex)
    {
        int ParametersIndex = text.IndexOf(ParametersStart, StringComparison.Ordinal);

        // Stryker disable once Equality : an index of zero leaves an empty full type name, which is rejected either way.
        string Head = ParametersIndex < 0 ? text : text[..ParametersIndex];
        separatorIndex = Head.LastIndexOf(Separator);

        // Stryker disable once Equality : an index of zero leaves an empty namespace, which is rejected either way.
        return separatorIndex >= 0;
    }
}
