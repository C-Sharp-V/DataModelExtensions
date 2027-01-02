namespace CSharpV.Models;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;

/// <content>
/// Contains the methods for property signatures.
/// </content>
public static partial class StringFormatHelper
{
    // Properties and indexers have no type parameters, so their parameters cannot refer to type parameters of a method.
    private const int PropertyGenericParameterCount = 0;

    /// <summary>
    /// Returns a property signature built from an identifier and, for an indexer, parameters.
    /// </summary>
    /// <param name="identifier">The identifier, or an explicit implementation name.</param>
    /// <param name="parameters">The parameters of an indexer, or an empty collection for a property that is not an indexer.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <precondition cref="ArgumentException" condition="IdentifierHelper.IsValidIdentifier(identifier) || Proof.Succeeds(StringFormatHelper.TryParseExplicitImplementationName(identifier, out _))"><paramref name="identifier"/> is not valid.</precondition>
    /// <precondition cref="ArgumentException" condition="parameters.Content.All(x =&gt; x is not null &amp;&amp; Proof.Succeeds(StringFormatHelper.TryParseParameter(x, declaringTypeGenericParameterCount, 0, out _)))"><paramref name="parameters"/> contains a <see langword="null"/> element or a string that is not a valid parameter.</precondition>
    /// <exception cref="ArgumentNullException"><paramref name="identifier"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    public static string ToPropertySignature(string identifier, ReadOnlySpan<string> parameters, int declaringTypeGenericParameterCount)
    {
        ArgumentNullException.ThrowIfNull(identifier);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        if (!IsValidMemberIdentifier(identifier))
            throw new ArgumentException($"'{identifier}' is not a valid identifier.", nameof(identifier));

        ThrowIfContainsNull(parameters, nameof(parameters));
        ThrowIfInvalidParameterList(parameters, declaringTypeGenericParameterCount, PropertyGenericParameterCount, nameof(parameters));

        string Parameters = parameters.Length > 0 ? $"{ParametersStart}{string.Join(ListSeparator, parameters.ToArray())}{ParametersEnd}" : string.Empty;

        return $"{identifier}{Parameters}";
    }

    /// <summary>
    /// Returns a property signature built from an identifier and, for an indexer, parameters.
    /// </summary>
    /// <param name="parts">The identifier and the parameters.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <precondition cref="ArgumentException" condition="IdentifierHelper.IsValidIdentifier(parts.Identifier) || Proof.Succeeds(StringFormatHelper.TryParseExplicitImplementationName(parts.Identifier, out _))">The identifier in <paramref name="parts"/> is not valid.</precondition>
    /// <precondition cref="ArgumentException" condition="parts.Parameters.All(x =&gt; x is not null &amp;&amp; Proof.Succeeds(StringFormatHelper.TryParseParameter(x, declaringTypeGenericParameterCount, 0, out _)))">The collection of parameters in <paramref name="parts"/> contains a <see langword="null"/> element or a string that is not a valid parameter.</precondition>
    /// <exception cref="ArgumentNullException">The identifier in <paramref name="parts"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    public static string ToPropertySignature((string Identifier, ImmutableArray<string> Parameters) parts, int declaringTypeGenericParameterCount)
        => ToPropertySignature(parts.Identifier, parts.Parameters.AsSpan(), declaringTypeGenericParameterCount);

    /// <summary>
    /// Gets the identifier and the parameters of a property signature.
    /// </summary>
    /// <param name="propertySignature">The property signature.</param>
    /// <param name="declaringTypeGenericParameterCount">The total number of type parameters of the declaring type and of the types that contain it.</param>
    /// <param name="parts">The identifier and the parameters upon return. The parameters are empty for a property that is not an indexer.</param>
    /// <returns><see langword="true"/> if <paramref name="propertySignature"/> is valid; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="propertySignature"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="declaringTypeGenericParameterCount"/> is negative.</exception>
    public static bool TryParsePropertySignature(string propertySignature,
                                                 int declaringTypeGenericParameterCount,
                                                 out (string Identifier, ImmutableArray<string> Parameters) parts)
    {
        ArgumentNullException.ThrowIfNull(propertySignature);
        ArgumentOutOfRangeException.ThrowIfNegative(declaringTypeGenericParameterCount);

        SplitArguments(propertySignature, ParametersStart, ParametersEnd, out string Identifier, out List<string> ParameterList);
        ImmutableArray<string> Parameters = [.. ParameterList];

        if (IsValidMemberIdentifier(Identifier) &&
            IsValidParameterList(Parameters.AsSpan(), declaringTypeGenericParameterCount, PropertyGenericParameterCount))
        {
            parts = (Identifier, Parameters);
            return true;
        }

        parts = (string.Empty, []);
        return false;
    }
}
