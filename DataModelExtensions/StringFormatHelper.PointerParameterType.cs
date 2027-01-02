namespace CSharpV.Models;

using System;

/// <content>
/// Contains the methods for pointer types.
/// </content>
public static partial class StringFormatHelper
{
    private const char PointerSuffix = '*';

    /// <summary>
    /// Returns a pointer type built from the type it points to.
    /// </summary>
    /// <param name="elementType">The type the pointer points to.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <precondition cref="ArgumentException" condition="Proof.Succeeds(StringFormatHelper.IsValidElementType(elementType, declaringTypeGenericParameterCount, methodGenericParameterCount))"><paramref name="elementType"/> is not a valid parameter type, or the nesting depth of the result exceeds <see cref="MaxNestingDepth"/>.</precondition>
    /// <exception cref="ArgumentNullException"><paramref name="elementType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static string ToPointerParameterType(string elementType, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(elementType);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);
        ThrowIfInvalidElementType(elementType, declaringTypeGenericParameterCount, methodGenericParameterCount);

        return $"{elementType}{PointerSuffix}";
    }

    /// <summary>
    /// Gets the type that a pointer type points to.
    /// </summary>
    /// <param name="parameterType">The parameter type.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="elementType">The type the pointer points to upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="parameterType"/> is a valid pointer type; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="parameterType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static bool TryParsePointerParameterType(string parameterType,
                                                    int declaringTypeGenericParameterCount,
                                                    int methodGenericParameterCount,
                                                    out string elementType)
    {
        ArgumentNullException.ThrowIfNull(parameterType);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        return TryParsePointerParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth, out elementType);
    }

    private static bool TryParsePointerParameterType(string parameterType,
                                                     int declaringTypeGenericParameterCount,
                                                     int methodGenericParameterCount,
                                                     int maxNestingDepth,
                                                     out string elementType)
    {
        if (parameterType.EndsWith(PointerSuffix) &&
            IsValidElementType(parameterType[..^1], declaringTypeGenericParameterCount, methodGenericParameterCount, maxNestingDepth))
        {
            elementType = parameterType[..^1];
            return true;
        }

        elementType = string.Empty;
        return false;
    }
}
