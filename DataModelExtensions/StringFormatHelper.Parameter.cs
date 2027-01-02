namespace CSharpV.Models;

using System;

/// <content>
/// Contains the methods for parameters.
/// </content>
public static partial class StringFormatHelper
{
    private const char ByReferenceSuffix = '@';

    /// <summary>
    /// Returns a parameter built from its type and an indication of whether it is passed by reference.
    /// </summary>
    /// <param name="parameterType">The parameter type.</param>
    /// <param name="isByReference"><see langword="true"/> if the parameter is passed by reference; otherwise, <see langword="false"/>.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <precondition cref="ArgumentException" condition="!parameterType.EndsWith(&quot;@&quot;, StringComparison.Ordinal) &amp;&amp; Proof.Succeeds(StringFormatHelper.TryParseParameter(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, out _))"><paramref name="parameterType"/> is not a valid parameter type.</precondition>
    /// <exception cref="ArgumentNullException"><paramref name="parameterType"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static string ToParameter(string parameterType, bool isByReference, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(parameterType);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        string Suffix = isByReference ? $"{ByReferenceSuffix}" : string.Empty;

        return IsValidParameterType(parameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth)
            ? $"{parameterType}{Suffix}"
            : throw new ArgumentException($"'{parameterType}' is not a valid parameter type.", nameof(parameterType));
    }

    /// <summary>
    /// Returns a parameter built from its type and an indication of whether it is passed by reference.
    /// </summary>
    /// <param name="parts">The parameter type and an indication of whether the parameter is passed by reference.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <precondition cref="ArgumentException" condition="!parts.ParameterType.EndsWith(&quot;@&quot;, StringComparison.Ordinal) &amp;&amp; Proof.Succeeds(StringFormatHelper.TryParseParameter(parts.ParameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, out _))">The parameter type in <paramref name="parts"/> is not a valid parameter type.</precondition>
    /// <exception cref="ArgumentNullException">The parameter type in <paramref name="parts"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static string ToParameter((string ParameterType, bool IsByReference) parts, int declaringTypeGenericParameterCount, int methodGenericParameterCount)
        => ToParameter(parts.ParameterType, parts.IsByReference, declaringTypeGenericParameterCount, methodGenericParameterCount);

    /// <summary>
    /// Gets the parameter type and an indication of whether the parameter is passed by reference from a parameter.
    /// </summary>
    /// <param name="parameter">The parameter.</param>
    /// <param name="declaringTypeGenericParameterCount">The number of type parameters of the declaring type.</param>
    /// <param name="methodGenericParameterCount">The number of type parameters of the method.</param>
    /// <param name="parts">The parameter type and an indication of whether the parameter is passed by reference upon return.</param>
    /// <returns><see langword="true"/> if <paramref name="parameter"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="parameter"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> or <paramref name="methodGenericParameterCount"/> is negative.</exception>
    public static bool TryParseParameter(string parameter,
                                         int declaringTypeGenericParameterCount,
                                         int methodGenericParameterCount,
                                         out (string ParameterType, bool IsByReference) parts)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);
        ArgumentOutOfRangeException.ThrowIfNegative(methodGenericParameterCount);

        bool IsByReference = parameter.EndsWith(ByReferenceSuffix);
        string ParameterType = IsByReference ? parameter[..^1] : parameter;

        if (IsValidParameterType(ParameterType, declaringTypeGenericParameterCount, methodGenericParameterCount, MaxNestingDepth))
        {
            parts = (ParameterType, IsByReference);
            return true;
        }

        parts = (string.Empty, false);
        return false;
    }
}
