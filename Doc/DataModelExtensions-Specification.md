# Data Model Extensions - Specification

This is the specification document for the data model extensions used in C#V components.

## Summary

This section is informative only. It provides some context.

The data model described in [this specification][data-model-spec] defines a set of classes that only contain properties. For some of them, only a subset of values is valid -- for example a string that can only be a qualified name. To help developers validate instances of these classes, such as checking that a string expected to contain a qualified name actually does, we define extensions containing the validation code.

## Architecture

The data model extensions are provided as a .NET assembly targeting .NET 10 and .NET Standard 2.0. The .NET Standard 2.0 target allows the assembly to be loaded by components that cannot reference a .NET 10 assembly, such as a Roslyn analyzer or source generator. Both targets expose the same public classes and members, and behave as specified in this document, except for the Unicode caveat of the [Identifier Helper](#identifier-helper) section.

The assembly contains extension blocks, a C# 14 feature, that hold validation properties and methods, and static classes of helper methods.

This assembly references the data model assembly as an ordinary package. Each target of this assembly uses the data model assembly of the same target.

Each class from the data model has a corresponding extension block.

All extensions are grouped in the `DataModelExtensions` static class, in the `CSharpV.Models` namespace.

Extension properties that start with `Is` and end with `Valid` return a boolean indicating whether the value of the corresponding member is valid. Extension properties that start with `Is` and end with `Empty` return a boolean indicating whether the value of the corresponding member is the empty string (this is useful when the empty string is not valid). If the extension property name is simply `IsValid` then it validates the entire instance: all members must be valid, and they must contain consistent values, as described in the data model specification.

When an instance cannot be fully validated in isolation, its properties perform the checks that are possible, and the extension also provides methods that take the missing information as arguments.

The assembly also contains methods to validate the format of various strings, or to build these strings from parts or from objects of the data model. These methods are grouped in the `StringFormatHelper` static class, in the `CSharpV.Models` namespace.

Another helper class in the `CSharpV.Models` namespace, `IdentifierHelper`, is dedicated to validating identifiers.

Unless specified otherwise, all reference types, including `String`, are non-nullable.

## Data Model Extensions

In each extension below, for a `String` member the expression *validates member* means that the corresponding helper method whose name begins with `TryParse` is called on the string, and the member is considered valid if the helper method returns `true`. Parsed values are discarded.

Strings are validated according to the data model specification in the *String Format Descriptions* section, using `TryParse...` methods specified for each member.

Members that are a reference to another class of the data model are validated using the corresponding `IsValid` extension property, unless specified otherwise.

Collections are valid if all items are valid, and for those that disallow duplicates, if there are no duplicates, otherwise they are not. Unless specified otherwise, an empty collection is valid in itself. For instance, for a `MemberContract` instance with no precondition `IsPreconditionsValid` returns `true`, but this does not imply that `IsValid` returns `true` for the instance.

To implement these extensions, refer to the data model specification document, which defines what is valid and what is not.

### Versioning

This is the specification of version 5.0 of the data model extensions. It references version 7.0 of the [data model][data-model-spec].

Version 1.2 extends `MethodContract.IsInheritDocValid`, which now also accepts `FullMethodName.Empty` as the value of `InheritDoc` (see the [`MethodContract` Extension](#methodcontract-extension) section). Objects that were valid in version 1.1 are still valid.

Version 1.3 supports the method signatures of version 1.2 of the data model, whose parameters can be arrays, pointers and parameters passed by reference. It adds the methods of the [Parameter](#parameter) section, and the methods for array and pointer types of the [Parameter Type](#parameter-type) section. Existing methods accept the new formats wherever the data model allows them, the nesting depth limit also counts array and pointer suffixes (see the [Nesting Depth Limit](#nesting-depth-limit) section), and the rank of arrays is limited to that of .NET (see the [Array Rank Limit](#array-rank-limit) section). Strings and objects that were valid in version 1.2 are still valid, and existing methods return the same results for them.

Version 2.0 supports version 2.0 of the data model: nested types, conversion operators, static constructors, explicit implementations of interface methods, and the `Source` member of preconditions and postconditions. It adds:
+ The `TypeSegment` and `ParameterTypeSegment` records (see the [Type Segment](#type-segment) and [Parameter Type](#parameter-type) sections).
+ The methods of the [Explicit Implementation Name](#explicit-implementation-name) section.
+ The `IsSourceValid` properties of the [`Precondition` Extension](#precondition-extension) and [`Postcondition` Extension](#postcondition-extension), which `IsValid` now also checks.

It changes the following methods, which breaks compatibility:
+ `TryParseTypeName` and `TryParseDeclaringTypeSignature` return a collection of type segments and the total number of type parameters, instead of an identifier and a number of type parameters.
+ `ToTypeName` and `ToDeclaringTypeSignature` take a collection of type segments instead of an identifier and a number of type parameters. The overloads that take a tuple are removed.
+ `TryParseParameterType` returns a collection of type segments instead of an identifier and a collection of type arguments. `ToParameterType` and its tuple overload take the same values.
+ `ToMethodSignature` takes a return type, and `TryParseMethodSignature` returns one. Both accept `#cctor` and explicit implementation names as identifiers.
+ `TryParseFullTypeName`, `TryParseDeclaringTypeSignature` and `TryParseFullMethodSignature` split the namespace qualified name from the type name according to the rule of the data model, instead of at the last dot.
+ The number of type parameters of a declaring type, passed as `declaringTypeGenericParameterCount` or used by the extensions, is the total number of type parameters of the declaring type and of the types that contain it.

Strings that were valid in version 1.3 are still valid, and represent the same namespace, type or method. A `Precondition` or `Postcondition` object that was valid in version 1.3 is still valid, since its `Source` member is `Manual`.

Version 3.0 takes collections as `ReadOnlySpan<T>` or `ImmutableArray<T>` instead of `IEnumerable<T>`, so that no method of the string format helper runs code supplied by the caller to enumerate a collection (see [Collections and Predicates](#collections-and-predicates)). It adds the predicates `IdentifierHelper.AreValidIdentifiers`, `AreValidTypeSegments`, `IsValidNamespaceQualifiedName`, `AreValidParameterTypeSegments`, `IsValidParameterTypeParts` and `IsValidMethodSignature`, which return `false` for the arguments for which the corresponding methods throw `ArgumentException`.

It changes the following members, which breaks compatibility:
+ `ToNamespaceQualifiedName`, `ToTypeName` and `ToDeclaringTypeSignature` take a `params ReadOnlySpan<T>`, and `ToMethodSignature` and `ToParameterType` take a `ReadOnlySpan<T>`, instead of an `IEnumerable<T>`. They no longer throw `ArgumentNullException` for these parameters, since a span cannot be `null`.
+ The tuple overloads of `ToMethodSignature` and `ToParameterType` take an `ImmutableArray<T>` in the tuple.
+ `TryParseNamespaceQualifiedName`, `TryParseTypeName`, `TryParseDeclaringTypeSignature`, `TryParseMethodSignature` and `TryParseParameterType` return an `ImmutableArray<T>`.
+ `ParameterTypeSegment.TypeArguments` is an `ImmutableArray<String>`.

Strings that were valid in version 2.0 are still valid, and methods return the same results for them.

Version 4.0 supports version 3.0 of the data model: properties and indexers, and the contract of a method or accessor held in a `MemberContract` object. It adds:
+ The [`MemberContract` Extension](#membercontract-extension) and the [`PropertyContract` Extension](#propertycontract-extension).
+ The `IsContractValid` property of the [`MethodContract` Extension](#methodcontract-extension).
+ The `IsPropertiesValid` property of the [`TypeContract` Extension](#typecontract-extension).
+ The methods of the [Property Signature](#property-signature) section.

It changes the following members, which breaks compatibility:
+ The `FullMethodName` extension becomes the [`FullMemberName` Extension](#fullmembername-extension), following the renaming of the class in the data model. Its `IsSignatureValid` and `IsValid` properties, and its `IsSignatureValidForDeclaringType` method, also accept a property signature.
+ The `IsPreconditionsValid`, `IsPostconditionsValid` and `IsExceptionsValid` properties of the `MethodContract` extension move to the `MemberContract` extension, with the members they validate. `MethodContract.IsValid` checks that `InheritDoc` and `Contract` are consistent, instead of `InheritDoc`, `NoThrow` and the collections.
+ `ToFullMethodSignature` and `TryParseFullMethodSignature` are renamed `ToFullMemberSignature` and `TryParseFullMemberSignature`. They take and return a `FullMemberName` object, and also accept a property signature. See the [Full Member Signature](#full-member-signature) section.
+ `TypeContract.IsValid` and `TypeContract.IsValidForNamespace` also check the `Properties` member, and return `false` if two members of the type have the same name where C# does not allow it (see the [`TypeContract` Extension](#typecontract-extension) section).

Strings that were valid in version 3.0 are still valid, and methods return the same results for them. A `TypeContract` object that was valid in version 3.0 is still valid, since its `Properties` member is empty.

Version 4.1 supports version 4.0 of the data model: type invariants, held in the `Invariants` member of a `TypeContract` object. It adds:
+ The [`Invariant` Extension](#invariant-extension).
+ The `IsInvariantsValid` property of the [`TypeContract` Extension](#typecontract-extension). `TypeContract.IsValid` and `TypeContract.IsValidForNamespace` now also check it, and so does the validation of the `NamespaceContract` and `AssemblyContract` objects that contain the type.

Existing members keep their signature. Strings and objects that were valid in version 4.0 are still valid, and methods return the same results for them. In particular, a `TypeContract` object that was valid in version 4.0 is still valid, since its `Invariants` member is empty.

Version 5.0 supports version 7.0 of the data model: the `ThrowBehavior` member of a `MemberContract` object, which replaces `NoThrow`, and a non-empty contract in a member that inherits its documentation. It adds:
+ The `IsThrowBehaviorValid` property of the [`MemberContract` Extension](#membercontract-extension), which `IsValid` now also checks.
+ The `IsValidWithInheritedContract` method of the same extension, which validates a contract together with the contract it completes.

It changes the following members, which breaks compatibility:
+ `MemberContract.IsValid` checks that `ThrowBehavior` and `Exceptions` are consistent, instead of `NoThrow` and `Exceptions`.
+ `MethodContract.IsValid` and `MethodContract.IsValidForDeclaringType`, and the same members of the `PropertyContract` extension, no longer require the contracts of a member whose `InheritDoc` member is not `null` to be equal to `MemberContract.Empty`. This also changes the result of `TypeContract.IsMethodsValid`, `TypeContract.IsPropertiesValid`, `TypeContract.IsValid` and `TypeContract.IsValidForNamespace`, and of the validation of the `NamespaceContract` and `AssemblyContract` objects that contain the type.

Objects that were valid in version 4.1 are still valid, with their `NoThrow` member mapped to `ThrowBehavior` as described in the data model: `true` becomes `ThrowBehavior.NoThrow`, and `false` becomes `ThrowBehavior.Unspecified` or `ThrowBehavior.MayThrow`. Some objects that were not valid are now valid.

The version number of this specification isn't tied to the version number of the data model. If the data model changes, but the result is not observable as a change in extensions, the version number of the data model extensions stays the same. Updating the referenced version alone does not change the version of this specification.

Future versions of the specification must update the version number as follows:
+ If features are added, only the minor version number is incremented.
+ If existing features are modified or removed, the major version number is incremented, and the minor version number is reset to zero.

### `FullTypeName` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsNamespaceValid` | `Boolean` | Validates member `Namespace` of the `FullTypeName` class using the `TryParseNamespaceQualifiedName` method. |
| `IsTypeNameValid` | `Boolean` | Validates member `TypeName` of the `FullTypeName` class using the `TryParseTypeName` method. |
| `IsValid` | `Boolean` | Validates the entire instance of the `FullTypeName` class. |

### `FullMemberName` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsNamespaceValid` | `Boolean` | Validates member `Namespace` of the `FullMemberName` class using the `TryParseNamespaceQualifiedName` method. |
| `IsTypeNameValid` | `Boolean` | Validates member `TypeName` of the `FullMemberName` class using the `TryParseTypeName` method. |
| `IsSignatureValid` | `Boolean` | Validates member `Signature` of the `FullMemberName` class using the `TryParseMethodSignature` and `TryParsePropertySignature` methods (see notes below). |
| `IsValid` | `Boolean` | Validates the entire instance of the `FullMemberName` class. |

Note: the `Signature` member is valid if it is a valid method signature or a valid property signature, since a `FullMemberName` object can name a method or a property (including an indexer). The member is valid if `TryParseMethodSignature` returns `true` for it, or otherwise if `TryParsePropertySignature` returns `true` for it. Most valid property signatures are also valid method signatures, but not all: a property whose identifier is a conversion operator identifier, such as `op_Implicit`, has no return type, which `TryParseMethodSignature` requires. See the [Property Signature](#property-signature) section.

Note: a member signature cannot be validated in isolation because it may refer to type parameters of the declaring type, or of the types that contain it. Therefore, this property uses `int.MaxValue` as the number of type parameters for the declaring type, and a method is provided for when this count is known:
+ `bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)` calls `TryParseMethodSignature` and, if it returns `false`, `TryParsePropertySignature`, with the provided `declaringTypeGenericParameterCount`, and returns `true` if one of them returns `true`.
+ This method does not test `declaringTypeGenericParameterCount` itself: if it is less than zero, `TryParseMethodSignature` throws `ArgumentOutOfRangeException`.
+ `IsValid` returns `true` only if `IsNamespaceValid` and `IsTypeNameValid` are `true`, and `IsSignatureValidForDeclaringType` returns `true` for the total number of type parameters, `GenericParameterCount`, that `TryParseTypeName` gets from `TypeName`. As a result, `IsSignatureValid` can be `true` while `IsValid` is `false`, even though `IsNamespaceValid` and `IsTypeNameValid` are also `true`.

### `Precondition` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsConditionEmpty` | `Boolean` | Checks whether member `Condition` of the `Precondition` class is the empty string. |
| `IsExceptionValid` | `Boolean` | Validates member `Exception` of the `Precondition` class. |
| `IsSourceValid` | `Boolean` | Validates member `Source` of the `Precondition` class (see note below). |
| `IsValid` | `Boolean` | Validates the entire instance of the `Precondition` class. |

Note: `IsSourceValid` returns `true` if the number of `Source` is that of a value of the `ConditionSource` enum, `Manual`, `Declared` or `Inferred`, otherwise it returns `false`. Such a value can be obtained by deserializing a JSON number, or by a conversion in code. How the source of a condition is used is outside the scope of these extensions.

Note: the condition can only be validated in the more general context of the program that uses it. Instead of trying to validate only part of it -- whether it is syntactically correct for instance -- we leave that to analyzers and compilers. However, if `IsConditionEmpty` is `true`, then the instance is invalid.

Note: a precondition whose `Condition` member is `true`, which a method or property that inherits its documentation states to remove all inherited preconditions (see the *Inherited Contracts* section of the [data model specification][data-model-spec]), is valid like any other precondition.

Note: since there is no requirement on the content of the `Description` member, there is no associated validation property.

### `Postcondition` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsConditionEmpty` | `Boolean` | Checks whether member `Condition` of the `Postcondition` class is the empty string. |
| `IsSourceValid` | `Boolean` | Validates member `Source` of the `Postcondition` class, as for the `Precondition` class. |
| `IsValid` | `Boolean` | Validates the entire instance of the `Postcondition` class. |

Note: `IsSourceValid` returns `true` for `ConditionSource.Inferred`, which the data model considers valid for a postcondition even though it does not occur in practice.

Note: the condition can only be validated in the more general context of the program that uses it. Instead of trying to validate only part of it -- whether it is syntactically correct for instance -- we leave that to analyzers and compilers. However, if `IsConditionEmpty` is `true`, then the instance is invalid.

Note: since there is no requirement on the content of the `Description` member, there is no associated validation property.

### `Invariant` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsConditionEmpty` | `Boolean` | Checks whether member `Condition` of the `Invariant` class is the empty string. |
| `IsSourceValid` | `Boolean` | Validates member `Source` of the `Invariant` class, as for the `Precondition` class. |
| `IsValid` | `Boolean` | Validates the entire instance of the `Invariant` class. |

Note: `IsSourceValid` returns `true` for any value of the `ConditionSource` enum, including `Inferred`: the data model does not restrict the source of an invariant.

Note: the condition can only be validated in the more general context of the program that uses it, such as the members of the declaring type it refers to. Instead of trying to validate only part of it -- whether it is syntactically correct for instance -- we leave that to analyzers and compilers. However, if `IsConditionEmpty` is `true`, then the instance is invalid. As a result, `IsValid` returns `false` for `Invariant.Empty`.

Note: since there is no requirement on the content of the `Description` member, there is no associated validation property.

### `MemberContract` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsPreconditionsValid` | `Boolean` | Validates member `Preconditions` of the `MemberContract` class. The empty list is valid. |
| `IsPostconditionsValid` | `Boolean` | Validates member `Postconditions` of the `MemberContract` class. The empty list is valid. |
| `IsExceptionsValid` | `Boolean` | Validates member `Exceptions` of the `MemberContract` class. The empty list is valid. |
| `IsThrowBehaviorValid` | `Boolean` | Validates member `ThrowBehavior` of the `MemberContract` class (see note below). |
| `IsValid` | `Boolean` | Validates the entire instance of the `MemberContract` class (see note below). |

Note: `IsThrowBehaviorValid` returns `true` if the number of `ThrowBehavior` is that of a value of the `ThrowBehavior` enum, `Unspecified`, `NoThrow` or `MayThrow`, otherwise it returns `false`, as for the `Source` member of the `Precondition` class.

Note: `IsValid` checks that `ThrowBehavior` and `Exceptions` are consistent: it returns `false` if `ThrowBehavior` is `ThrowBehavior.NoThrow` and `Exceptions` is not empty. `ThrowBehavior.Unspecified` is valid whether or not the method or property that contains the contract inherits its documentation: the data model gives it a meaning in both cases.

Note: it is not an error for `Exceptions` to declare exceptions that are also listed in `Preconditions`. Sometimes an argument that is a candidate for a precondition cannot be verified as such, in which case `Exceptions` contains `ArgumentException`.

Note: `IsValid` returns `true` for `MemberContract.Empty`.

Note: the contract of a method or property that inherits its documentation completes the inherited contract, as described in the *Inherited Contracts* section of the [data model specification][data-model-spec]. The resulting effective contract can be invalid even if both contracts are valid, for example if the inherited contract has a `ThrowBehavior` member equal to `ThrowBehavior.NoThrow` and the local contract has exceptions and a `ThrowBehavior` member equal to `ThrowBehavior.Unspecified`. A local contract whose `ThrowBehavior` member is `ThrowBehavior.NoThrow`, on the other hand, removes the inherited exceptions, and is valid with an inherited contract that has exceptions. Therefore, a method is provided for when the inherited contract is known:
+ `bool IsValidWithInheritedContract(MemberContract inheritedContract)` returns `true` if `IsValid` is `true` for the instance and for the effective contract obtained from the instance, as the local contract, and from `inheritedContract`, according to the rules of the data model. Otherwise, it returns `false`.
+ `inheritedContract` is the effective contract of the inherited member, or `MemberContract.Empty` if that member has no contract. It must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `inheritedContract` is not validated on its own: an invalid precondition of `inheritedContract` does not make the result `false` if the instance has at least one precondition, since the preconditions of the instance then replace the inherited ones. Likewise, an invalid `ThrowBehavior` member of `inheritedContract` does not make the result `false` if the `ThrowBehavior` member of the instance is not `ThrowBehavior.Unspecified`, and invalid exceptions of `inheritedContract` do not make it `false` if the `ThrowBehavior` member of the instance is `ThrowBehavior.NoThrow`. Any other invalid member of `inheritedContract` makes the result `false`.
+ Finding the inherited member and obtaining its effective contract require knowledge of other `AssemblyContract` objects, which is outside the scope of these extensions.

Note about duplicates: they are allowed in the `Preconditions`, `Postconditions` and `Exceptions` members.

### `MethodContract` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsSignatureValid` | `Boolean` | Validates member `Signature` of the `MethodContract` class using the `TryParseMethodSignature` method (see note below). |
| `IsInheritDocValid` | `Boolean` | Validates member `InheritDoc` of the `MethodContract` class (see note below). |
| `IsContractValid` | `Boolean` | Validates member `Contract` of the `MethodContract` class. |
| `IsValid` | `Boolean` | Validates the entire instance of the `MethodContract` class (see note below). |

Note: a method signature cannot be validated in isolation because it may refer to type parameters of the declaring type, or of the types that contain it. The same goes for `IsValid` when validating the entire `MethodContract` object. Therefore, these properties use `int.MaxValue` as the number of type parameters for the declaring type, and two methods are provided for when this count is known (when validating a `TypeContract` object, for instance):
+ `bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)` transfers the call to `TryParseMethodSignature` with the provided `declaringTypeGenericParameterCount`.
+ `bool IsValidForDeclaringType(int declaringTypeGenericParameterCount)` performs the same checks as the `IsValid` property except for using `IsSignatureValidForDeclaringType` to validate the `Signature` member.
+ `IsSignatureValidForDeclaringType` does not test `declaringTypeGenericParameterCount` itself: if it is less than zero, `TryParseMethodSignature` throws `ArgumentOutOfRangeException`.
+ `IsValidForDeclaringType` performs other checks and may not reach that call, so it tests `declaringTypeGenericParameterCount` first and throws `ArgumentOutOfRangeException` if it is less than zero.

Note: `IsInheritDocValid` returns `true` if `InheritDoc` is `null`, or if it is equal to `FullMemberName.Empty` (its `Namespace`, `TypeName` and `Signature` members are all the empty string), the value that represents an empty `<inheritdoc/>` element. Otherwise, it only checks whether its content, a `FullMemberName` object, is valid. As a result, `IsInheritDocValid` returns `true` for `FullMemberName.Empty` even though `IsValid` returns `false` for this object, and returns `false` for any other `FullMemberName` object with an empty member. The member that `InheritDoc` names can be a method or a property. Checking whether `InheritDoc` matches an existing member, or finding the member that an empty `<inheritdoc/>` element refers to, requires knowledge of other `AssemblyContract` objects, which is outside the scope of these extensions.

Note: if `InheritDoc` is not `null`, `Contract` completes the inherited contract, as described in the *Inherited Contracts* section of the [data model specification][data-model-spec]. It is validated as any other contract, and `IsValid` does not check how it combines with the inherited contract, which is not known. When it is, the `MemberContract.IsValidWithInheritedContract` method performs this check (see the [`MemberContract` Extension](#membercontract-extension) section).

### `PropertyContract` Extension

In this section, "property" includes indexers.

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsSignatureValid` | `Boolean` | Validates member `Signature` of the `PropertyContract` class using the `TryParsePropertySignature` method (see note below). |
| `IsInheritDocValid` | `Boolean` | Validates member `InheritDoc` of the `PropertyContract` class, as for the `MethodContract` class. |
| `IsGetterContractValid` | `Boolean` | Validates member `GetterContract` of the `PropertyContract` class. `null` is valid. |
| `IsSetterContractValid` | `Boolean` | Validates member `SetterContract` of the `PropertyContract` class. `null` is valid. |
| `IsValid` | `Boolean` | Validates the entire instance of the `PropertyContract` class (see notes below). |

Note: a property signature cannot be validated in isolation because the parameters of an indexer may refer to type parameters of the declaring type, or of the types that contain it. The same goes for `IsValid` when validating the entire `PropertyContract` object. Therefore, these properties use `int.MaxValue` as the number of type parameters for the declaring type, and two methods are provided for when this count is known, with the same rules as for the `MethodContract` class:
+ `bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)` transfers the call to `TryParsePropertySignature` with the provided `declaringTypeGenericParameterCount`. It does not test `declaringTypeGenericParameterCount` itself: if it is less than zero, `TryParsePropertySignature` throws `ArgumentOutOfRangeException`.
+ `bool IsValidForDeclaringType(int declaringTypeGenericParameterCount)` performs the same checks as the `IsValid` property except for using `IsSignatureValidForDeclaringType` to validate the `Signature` member. It tests `declaringTypeGenericParameterCount` first and throws `ArgumentOutOfRangeException` if it is less than zero.

Note: a `null` value of `GetterContract` or `SetterContract` means that there is no contract for this accessor, so `IsGetterContractValid` and `IsSetterContractValid` return `true` for it. Otherwise, they validate the `MemberContract` object. Whether the property has the accessor is not known, and not checked. A property contract has at least one accessor contract: `IsValid` returns `false` if both `GetterContract` and `SetterContract` are `null`.

Note: if `InheritDoc` is not `null`, each of `GetterContract` and `SetterContract` that is not `null` completes the contract of the same accessor in the inherited contract, and is validated as any other contract, as for the `MethodContract` class. To check the combination with `MemberContract.IsValidWithInheritedContract`, a `null` accessor contract is handled as `MemberContract.Empty`, as in the data model.

Note: whether the property has a `set` or an `init` accessor is not represented in the data model, so there is nothing to validate.

### `TypeContract` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsSignatureValid` | `Boolean` | Validates member `Signature` of the `TypeContract` class using the `TryParseDeclaringTypeSignature` method. |
| `IsInvariantsValid` | `Boolean` | Validates member `Invariants` of the `TypeContract` class. The empty list is valid. |
| `IsMethodsValid` | `Boolean` | Validates member `Methods` of the `TypeContract` class (see note below). The empty list is valid. |
| `IsPropertiesValid` | `Boolean` | Validates member `Properties` of the `TypeContract` class (see note below). The empty list is valid. |
| `IsValid` | `Boolean` | Validates the entire instance of the `TypeContract` class (see note below). |

Note: `IsMethodsValid` and `IsPropertiesValid` are special cases. They call `TryParseDeclaringTypeSignature` on the `Signature` member to obtain the total number of type parameters of the declaring type and of the types that contain it, `GenericParameterCount`. If `Signature` is valid, each item in `Methods` is validated using the `MethodContract.IsValidForDeclaringType` method with this number, and each item in `Properties` using the `PropertyContract.IsValidForDeclaringType` method. Otherwise, each item is validated without this information, using the `MethodContract.IsValid` or `PropertyContract.IsValid` property. `TypeContract.IsValid` returns `false` if `Signature` is invalid, and therefore always validates items using `MethodContract.IsValidForDeclaringType` and `PropertyContract.IsValidForDeclaringType`.

Note: C# does not allow a method and a property, including an indexer, to have the same name in the same type, and the data model relies on this to identify a member with a `FullMemberName` object. Therefore, `IsValid` returns `false` if the identifier of a valid item of `Methods`, as returned by `TryParseMethodSignature`, is equal to the identifier of a valid item of `Properties`, as returned by `TryParsePropertySignature`, using ordinal string comparison. An explicit implementation name includes the name of the interface, so it is only equal to the identifier of an explicit implementation of a member of the same interface. Members whose names C# reserves for accessors, such as a method `get_Count` in a type with a property `Count`, are not checked.

Note: `IsSignatureValid` can be used to check an instance of `TypeContract` in isolation, but, when part of a namespace contract, the namespace qualified name in the namespace contract and in the type signature must match. For this purpose two dedicated methods are provided:
+ `bool IsSignatureValidForNamespace(string namespaceQualifiedName)` calls `TryParseDeclaringTypeSignature`. It returns `false` if the call returns `false`, or if the provided namespace qualified name and the one parsed do not match, using ordinal string comparison. Otherwise it returns `true`. The method does not check if the `namespaceQualifiedName` parameter is a valid name.
+ `bool IsValidForNamespace(string namespaceQualifiedName)` performs the same checks as the `IsValid` property except for using `IsSignatureValidForNamespace` to validate the `Signature` member.
+ In both methods, `namespaceQualifiedName` must not be `null`, otherwise the method throws `ArgumentNullException`.

Note about duplicates: they are allowed in the `Invariants` member, as in the `Preconditions` and `Postconditions` members of a `MemberContract` object. The `Methods` collection must not contain two valid items with the same value (using ordinal string comparison) in the `Signature` member, otherwise the collection is invalid and `IsMethodsValid` returns `false`. The same applies to the `Properties` collection and `IsPropertiesValid`. In addition, the `Properties` collection must not contain two valid items with the same identifier, as returned by `TryParsePropertySignature`, unless both are indexers, otherwise `IsPropertiesValid` returns `false`: C# allows several indexers with the same name and different parameters, but not a property and another property or an indexer with the same name.

### `NamespaceContract` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsNamespaceValid` | `Boolean` | Validates member `Namespace` of the `NamespaceContract` class using the `TryParseNamespaceQualifiedName` method. |
| `IsTypesValid` | `Boolean` | Validates member `Types` of the `NamespaceContract` class (see note below). The empty list is valid. |
| `IsValid` | `Boolean` | Validates the entire instance of the `NamespaceContract` class. |

Note: `IsTypesValid` is a special case. It calls `TryParseNamespaceQualifiedName` on the `Namespace` member to check that it is valid. If `Namespace` is valid, each item in `Types` is validated using the `TypeContract.IsValidForNamespace` method with this name. Otherwise, each item is validated without this information, using the `TypeContract.IsValid` property. `NamespaceContract.IsValid` returns `false` if `Namespace` is invalid, and therefore always validates items using `TypeContract.IsValidForNamespace`.

Note about duplicates: the `Types` collection must not contain two valid items with the same value (using ordinal string comparison) in the `Signature` member, otherwise the collection is invalid and `IsTypesValid` returns `false`.

### `AssemblyContract` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsNamespacesValid` | `Boolean` | Validates member `Namespaces` of the `AssemblyContract` class (see note below). The empty list is valid. |
| `IsValid` | `Boolean` | Validates the entire instance of the `AssemblyContract` class. |

Note: since there is no requirement on the content of the `Hash`, `Name` and `Version` members, there are no associated validation properties.

Note about duplicates: the `Namespaces` collection must not contain two valid items with the same value (using ordinal string comparison) in the `Namespace` member, otherwise the collection is invalid and `IsNamespacesValid` returns `false`.

## String Format Helper

The string format helper contains methods to validate the format of various strings, or to build these strings from parts or from objects of the data model.

For methods with an `out` parameter, if the method returns `false`, the parameter is populated with the empty string for a `String`, zero for an `int`, `false` for a `Boolean` and an empty collection for collection types. If the `out` parameter is an object of the data model the object's content is specified case by case. If the `out` parameter is a tuple then the same rules apply for its members.

If a method returns `true` and an `out` value must be ignored by the caller then it is set to `-1` for an `int`, to the empty string for a `String` and to an empty collection for a collection type.

When parsing a number of type parameters, or the index of a type parameter, after one or two backticks, the rules of the *Type Parameter Counts and Indexes* section of the [data model specification][data-model-spec] apply.

Note: these rules give each count or index a single representation, which ensures that building a string and parsing it are inverse operations.

In every method of the string format helper, `declaringTypeGenericParameterCount` is the total number of type parameters of the declaring type and of all the types that contain it, as defined in the same section of the data model specification. An index after one backtick is valid only if it is less than this total. For a declaring type whose type name is parsed with `TryParseTypeName` or `TryParseDeclaringTypeSignature`, this total is the `GenericParameterCount` value that these methods return.

The total number of type parameters of a type name is limited to `int.MaxValue`, so that it can be passed as `declaringTypeGenericParameterCount`. A type name whose total exceeds this value is not valid, even though each of its counts fits in a C# `int` as required by the data model.

### Collections and Predicates

A collection passed as a parameter is a `ReadOnlySpan<T>`, which runs no code of the caller when it is enumerated, and accepts an array or an `ImmutableArray<T>` (with `AsSpan()`) without copying. A span cannot be `null`, and a `default` span is empty.

Where a span is not allowed, in a tuple, in an `out` parameter or in a record, a collection is an `ImmutableArray<T>`. A `default` `ImmutableArray<T>` in a tuple argument is handled as an empty collection. A collection returned by a method whose name begins with `TryParse` is never a `default` `ImmutableArray<T>`, and can be passed back to the corresponding method whose name begins with `To` without copying.

Each method whose `ArgumentException` depends on the values of its arguments has a public predicate, which returns `false` for those values instead of throwing, so that the exception can be written as a precondition. For arguments that cause no other exception, the method throws `ArgumentException` if and only if the condition given in its section is `false`. The documentation of the method declares this condition in a `<precondition>` tag, which replaces the `<exception>` tag of `ArgumentException`:

`<precondition cref="ArgumentException" condition="StringFormatHelper.AreValidTypeSegments(segments)">...</precondition>`

The predicates follow these rules:
+ A `null` argument of type `String` makes the predicate throw `ArgumentNullException`, as for `IsValidIdentifier` and `IsValidInterfaceName`.
+ A `null` element in a span, a `null` type segment, or a `null` identifier or type argument in a type segment, makes the predicate return `false`.
+ A negative number of type parameters makes the predicate throw `ArgumentOutOfRangeException`, as for the methods whose name begins with `TryParse`, unless specified otherwise.
+ The predicate throws no other exception.

### Namespace Qualified Name

`string ToNamespaceQualifiedName(params ReadOnlySpan<string> parts)` returns a namespace qualified name from a collection of strings.
+ The collection must contain at least one element, otherwise the method throws `ArgumentException`.
+ No element in the collection can be `null`, otherwise the method throws `ArgumentException`.
+ All elements must be valid identifiers (validated using the `IsValidIdentifier` method), otherwise the method throws `ArgumentException`.
+ Condition: `parts.Length > 0 && IdentifierHelper.AreValidIdentifiers(parts)`. See the [Identifier Helper](#identifier-helper) section.

`bool IsValidNamespaceQualifiedName(string namespaceQualifiedName)` returns `true` if the string is a valid namespace qualified name, otherwise it returns `false`.
+ `namespaceQualifiedName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The method returns `true` if and only if `TryParseNamespaceQualifiedName` returns `true` for the string.

`bool TryParseNamespaceQualifiedName(string namespaceQualifiedName, out ImmutableArray<string> parts)` gets a collection of strings from a namespace qualified name.
+ `namespaceQualifiedName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The method returns `false` if the string is not a valid namespace qualified name, otherwise it returns `true` and sets the `parts` output parameter to the collection of strings.

Methods `ToNamespaceQualifiedName` and `TryParseNamespaceQualifiedName` are inverses of each other. Calling both methods in sequence for a valid namespace qualified name returns the original value.

### Type Segment

A type segment, as defined in the *Type Name* section of the [data model specification][data-model-spec], is the part of a type name that names one type: the type itself, or one of the types that contain it. It is represented by the `TypeSegment` record, in the `CSharpV.Models` namespace:

`public record TypeSegment(string Identifier, int GenericParameterCount)`

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `Identifier` | `String` | The identifier of the type. |
| `GenericParameterCount` | `Int32` | The number of type parameters that the type declares, not including those of the types that contain it. Zero if the type declares no type parameters. |

The record does not validate its values. The methods that take type segments as arguments validate them, as specified for each method.

### Type Name

`string ToTypeName(params ReadOnlySpan<TypeSegment> segments)` returns a type name from a collection of type segments, from the outermost containing type to the type itself.
+ The collection must contain at least one element, otherwise the method throws `ArgumentException`.
+ No element in the collection can be `null`, otherwise the method throws `ArgumentException`.
+ The `Identifier` of each element must not be `null` and must be a valid identifier (validated using the `IsValidIdentifier` method), otherwise the method throws `ArgumentException`.
+ The `GenericParameterCount` of each element must be greater than or equal to zero, otherwise the method throws `ArgumentException`.
+ If the collection contains more than one element, the `GenericParameterCount` of the first element must be greater than zero, otherwise the method throws `ArgumentException`.
+ The sum of the `GenericParameterCount` values must not exceed `int.MaxValue`, otherwise the method throws `ArgumentException`.
+ Condition: `StringFormatHelper.AreValidTypeSegments(segments)`.
+ The type name is the type segments, separated by dots. Each type segment is its `Identifier`, followed, if its `GenericParameterCount` is greater than zero, by a backtick and that number.

`bool AreValidTypeSegments(ReadOnlySpan<TypeSegment> segments)` returns `true` if the collection is valid for `ToTypeName`, according to the rules above, otherwise it returns `false`. In particular, it returns `false` for an empty collection. It throws no exception.

`bool TryParseTypeName(string typeName, out (ImmutableArray<TypeSegment> Segments, int GenericParameterCount) parts)` gets a collection of type segments, and the total number of type parameters, from a type name.
+ `typeName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The method returns `false` if the string is not a valid type name, otherwise it returns `true` and fills `parts` with the parsed values. In particular, the method returns `false` if the type name has more than one type segment and the first one does not include a number of type parameters.
+ The method returns `false` if the total number of type parameters exceeds `int.MaxValue`.
+ If the method returns `true`, `Segments` contains the type segments in the order in which they appear, from the outermost containing type to the type itself. The `GenericParameterCount` of a type segment is zero if it does not include a number of type parameters.
+ If the method returns `true`, `GenericParameterCount` is the sum of the `GenericParameterCount` values of the type segments, which is the total number of type parameters of the type and of the types that contain it.

Examples:

| Type name | `Segments` | `GenericParameterCount` |
| --------- | ---------- | ----------------------- |
| `Nested` | (`Nested`, 0) | 0 |
| ```List`1``` | (`List`, 1) | 1 |
| ```Outer`1.Inner`1``` | (`Outer`, 1), (`Inner`, 1) | 2 |
| ```Outer`2.Plain``` | (`Outer`, 2), (`Plain`, 0) | 2 |
| ```Outer.Inner`1``` | The method returns `false`. | |

Methods `ToTypeName` and `TryParseTypeName` are inverses of each other:
+ For a collection for which `ToTypeName` returns a string, `TryParseTypeName` called on that string returns `true` and type segments equal to the original ones, in the same order.
+ For a string for which `TryParseTypeName` returns `true`, `ToTypeName` called with the resulting `Segments` returns the original string.

### Full Type Name

Methods in this section are not used by the extensions, but are useful to create or parse a full type name.

Given a `FullTypeName` object, the full type name is a string, made from `Namespace`, followed by a dot, followed by `TypeName`.

`string ToFullTypeName(FullTypeName fullTypeName)` returns a full type name from a `FullTypeName` object.

`fullTypeName` must not be `null`, otherwise the method throws `ArgumentNullException`.

`fullTypeName.IsValid` must return `true`, otherwise the method throws `ArgumentException`.

`bool TryParseFullTypeName(string fullTypeNameText, out FullTypeName fullTypeName)` gets a `FullTypeName` object from a full type name.

`fullTypeNameText` must not be `null`, otherwise the method throws `ArgumentNullException`.

The method splits the full type name into a namespace name and a type name, according to the rule of the *Type Name* section of the [data model specification][data-model-spec]. This split is called the *namespace split* and is performed as follows:
+ The string is divided into parts at each dot.
+ If a part contains a backtick, the type name starts at the first such part. Otherwise, the type name is the last part.
+ The type name is made of the parts from where it starts to the end, separated by dots. The namespace name is made of the parts before it, separated by dots.
+ If there is no part before the type name, which happens when the string contains no dot or when its first part contains a backtick, the method returns `false`.

The namespace name and the type name are then checked:
+ The namespace name is checked with `TryParseNamespaceQualifiedName`. The method returns `false` if the check fails.
+ The type name is checked with `TryParseTypeName`. The method returns `false` if the check fails.

When the method returns `true` the `FullTypeName` object is initialized as follows:
+ `Namespace` is set to the namespace name.
+ `TypeName` is set to the type name.

When the method returns `false` the `fullTypeName` parameter is initialized with all members set to the empty string.

Examples:

| Full type name | Namespace name | Type name |
| -------------- | -------------- | --------- |
| ```System.Collections.Generic.List`1``` | `System.Collections.Generic` | ```List`1``` |
| ```Ns.Outer`1.Inner`1``` | `Ns` | ```Outer`1.Inner`1``` |
| `Ns.NonGenericOuter.Nested` | `Ns.NonGenericOuter` | `Nested` |
| ```Ns.NonGenericOuter.Outer`1.Plain``` | `Ns.NonGenericOuter` | ```Outer`1.Plain``` |
| ```Ns.Plain.Inner`1``` | `Ns.Plain` | ```Inner`1``` |

Note: as in the data model, the namespace split does not tell a containing type that declares no type parameters from a namespace. In `Ns.NonGenericOuter.Nested`, `NonGenericOuter` is part of the namespace name whether it is a namespace or a type.

Note: the namespace split gives a single result for each string, and `TryParseTypeName` rejects a type name with more than one type segment whose first one does not include a number of type parameters. As a result, a valid `FullTypeName` object has a single representation as a full type name, and no other valid `FullTypeName` object has the same representation.

Note: `TryParseDeclaringTypeSignature` accepts the same strings as `TryParseFullTypeName` and performs the same validation. Only the returned values differ.

Methods `ToFullTypeName` and `TryParseFullTypeName` are inverses of each other:
+ For a `FullTypeName` object whose `IsValid` is `true`, `TryParseFullTypeName` called on the result of `ToFullTypeName` returns `true` and an object with the same `Namespace` and `TypeName` values.
+ For a string for which `TryParseFullTypeName` returns `true`, `ToFullTypeName` called on the resulting object returns the original string.

### Method Signature

In this section, the *identifier* of a method signature is its method identifier part, as defined in the *Method Signature* section of the [data model specification][data-model-spec]. It is one of:
+ A valid identifier, validated using the `IsValidIdentifier` method.
+ `#ctor` or `#cctor`.
+ An explicit implementation name, validated using the `TryParseExplicitImplementationName` method. See the [Explicit Implementation Name](#explicit-implementation-name) section.

A *conversion operator identifier* is one of the valid identifiers `op_Implicit`, `op_Explicit` and `op_CheckedExplicit`, compared with ordinal string comparison. An explicit implementation name is never a conversion operator identifier, even if its method identifier is one of these.

`string ToMethodSignature(string identifier, int methodGenericParameterCount, ReadOnlySpan<string> parameters, string returnType, int declaringTypeGenericParameterCount)` returns a method signature from an identifier, a number of type parameters, a collection of parameters and, for a conversion operator, a return type. The number of type parameters of the declaring type is not part of the signature; it is only used to validate `parameters` and `returnType`.
+ `identifier` and `returnType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The identifier must be valid, as defined above, otherwise the method throws `ArgumentException`.
+ `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ `methodGenericParameterCount` must be zero if the identifier is `#ctor` or `#cctor`, otherwise the method throws `ArgumentException`.
+ If `methodGenericParameterCount` is zero, the method signature does not include a number of type parameters.
+ The `parameters` collection can be empty. It must be empty if the identifier is `#cctor`, otherwise the method throws `ArgumentException`.
+ `declaringTypeGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ No element in `parameters` can be `null`, otherwise the method throws `ArgumentException`.
+ All elements in `parameters` must be valid parameters, otherwise the method throws `ArgumentException`. An element is valid if `TryParseParameter` returns `true` for it with the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`.
+ If the identifier is a conversion operator identifier, `returnType` must be a valid parameter type for the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, as defined in the [Parameter Type](#parameter-type) section, otherwise the method throws `ArgumentException`. The method signature then ends with a tilde (`~`) followed by `returnType`.
+ If the identifier is not a conversion operator identifier, `returnType` must be the empty string, otherwise the method throws `ArgumentException`.
+ Condition: `StringFormatHelper.IsValidMethodSignature(identifier, methodGenericParameterCount, parameters, returnType, declaringTypeGenericParameterCount)`.

`bool IsValidMethodSignature(string identifier, int methodGenericParameterCount, ReadOnlySpan<string> parameters, string returnType, int declaringTypeGenericParameterCount)` returns `true` if the values are valid for `ToMethodSignature`, according to the rules above, otherwise it returns `false`.
+ `identifier` and `returnType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `methodGenericParameterCount` and `declaringTypeGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.

`string ToMethodSignature((string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) parts, int declaringTypeGenericParameterCount)` is a shortcut to the method above that returns the same result after deconstructing `parts`, with `Parameters` passed as a span.
+ Condition: `StringFormatHelper.IsValidMethodSignature(parts.Identifier, parts.MethodGenericParameterCount, parts.Parameters.AsSpan(), parts.ReturnType, declaringTypeGenericParameterCount)`.

`bool TryParseMethodSignature(string methodSignature, int declaringTypeGenericParameterCount, out (string Identifier, int MethodGenericParameterCount, ImmutableArray<string> Parameters, string ReturnType) parts)` gets an identifier, a number of type parameters, a collection of parameters and a return type from a method signature.
+ `methodSignature` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` represents the total number of type parameters of the declaring type and of the types that contain it. It must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The method returns `false` if the string is not a valid method signature, otherwise it returns `true` and fills `parts` with the parsed values.
+ The identifier ends before the first occurrence of two backticks, a left parenthesis or a tilde, whichever comes first, or at the end of the string if there is none. The method returns `false` if the identifier is not valid, as defined above.
+ `MethodGenericParameterCount` is zero if the method signature does not include a number of type parameters.
+ The method returns `false` if the string contains parentheses `()` but no parameters in `Parameters`.
+ Parameters are separated by the commas that are not between curly brackets or square brackets. The other commas belong to the type arguments of a parameter type, to the dimensions of an array, or to the type arguments of an implemented interface.
+ The method returns `false` if the identifier is `#ctor` or `#cctor` but the number of type parameters (as returned in `MethodGenericParameterCount`) is not zero, or if the identifier is `#cctor` and the string contains parentheses.
+ A method signature is valid only if `TryParseParameter` returns `true` for each of its parameters, with the value of `declaringTypeGenericParameterCount` and the number of type parameters found in the signature.
+ If the identifier is a conversion operator identifier, the method returns `false` unless the string ends with a tilde followed by a return type, after the parameters if any. The return type is valid only if it is a valid parameter type for the value of `declaringTypeGenericParameterCount` and the number of type parameters found in the signature. In particular, it cannot end with an at sign.
+ If the identifier is not a conversion operator identifier, the method returns `false` if the string contains a tilde.
+ If the method returns `true`, `ReturnType` is the string after the tilde, or the empty string if there is none.

Examples:

| Method signature | `Identifier` | `MethodGenericParameterCount` | `Parameters` | `ReturnType` |
| ---------------- | ------------ | ----------------------------- | ------------ | ------------ |
| `Fill(System.Int32[],System.Double[0:,0:]@)` | `Fill` | 0 | `System.Int32[]`, `System.Double[0:,0:]@` | Empty |
| ```Run``1(`0,`1,``0)``` | `Run` | 1 | `` `0``, `` `1``, ``` ``0``` | Empty |
| `#cctor` | `#cctor` | 0 | None | Empty |
| `op_Implicit(Ns.Money)~System.Decimal` | `op_Implicit` | 0 | `Ns.Money` | `System.Decimal` |
| `System#IDisposable#Dispose` | `System#IDisposable#Dispose` | 0 | None | Empty |
| ```Ns#IGen#G``1(``0)``` | `Ns#IGen#G` | 1 | ``` ``0``` | Empty |
| ```System#Collections#Generic#IComparer{System#Int32?}#Compare(System.Nullable{System.Int32},System.Nullable{System.Int32})``` | ```System#Collections#Generic#IComparer{System#Int32?}#Compare``` | 0 | `System.Nullable{System.Int32}`, `System.Nullable{System.Int32}` | Empty |

In the second example, `declaringTypeGenericParameterCount` must be at least 2, as for a method of `Outer<T>.Inner<U>`.

Note: the explicit implementation name of a method is never followed by a return type, even if its method identifier is `op_Implicit`, `op_Explicit` or `op_CheckedExplicit`, as specified in the data model. For instance, ```Ns#IConv{T}#op_Implicit(`0)~System.Int32``` is invalid. The implemented interface also cannot contain a backtick, a parenthesis or a tilde, so the rule above that locates the end of the identifier is not affected by explicit implementation names.

Methods `ToMethodSignature` and `TryParseMethodSignature` are inverses of each other. Calling both methods in sequence for a valid method signature, with the same value of `declaringTypeGenericParameterCount`, returns the original value.

### Property Signature

In this section, "property" includes indexers, and the *identifier* of a property signature is its property identifier part, as defined in the *Property Signature* section of the [data model specification][data-model-spec]. It is one of:
+ A valid identifier, validated using the `IsValidIdentifier` method. For an indexer, it is `Item` or the name given with the `IndexerNameAttribute` attribute; the methods below do not check which.
+ An explicit implementation name, validated using the `TryParseExplicitImplementationName` method. See the [Explicit Implementation Name](#explicit-implementation-name) section.

In particular, `#ctor` and `#cctor` are not valid property identifiers. A conversion operator identifier, such as `op_Implicit`, is a valid identifier, and is not followed by a return type in a property signature.

A property signature has no number of type parameters, and its parameters are validated with zero as the number of type parameters of the method: they cannot refer to a type parameter with two backticks.

`string ToPropertySignature(string identifier, ReadOnlySpan<string> parameters, int declaringTypeGenericParameterCount)` returns a property signature from an identifier and a collection of parameters, empty for a property that is not an indexer. The number of type parameters of the declaring type is not part of the signature; it is only used to validate `parameters`.
+ `identifier` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The identifier must be valid, as defined above, otherwise the method throws `ArgumentException`.
+ `declaringTypeGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ No element in `parameters` can be `null`, otherwise the method throws `ArgumentException`.
+ All elements in `parameters` must be valid parameters, otherwise the method throws `ArgumentException`. An element is valid if `TryParseParameter` returns `true` for it with the value of `declaringTypeGenericParameterCount` and zero as `methodGenericParameterCount`.
+ Condition: `StringFormatHelper.IsValidPropertySignature(identifier, parameters, declaringTypeGenericParameterCount)`.
+ If `parameters` is empty, the property signature is the identifier. Otherwise, it is the identifier followed by a left parenthesis, the parameters separated by commas, and a right parenthesis.

`bool IsValidPropertySignature(string identifier, ReadOnlySpan<string> parameters, int declaringTypeGenericParameterCount)` returns `true` if the values are valid for `ToPropertySignature`, according to the rules above, otherwise it returns `false`.
+ `identifier` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.

`string ToPropertySignature((string Identifier, ImmutableArray<string> Parameters) parts, int declaringTypeGenericParameterCount)` is a shortcut to the method above that returns the same result after deconstructing `parts`, with `Parameters` passed as a span.
+ Condition: `StringFormatHelper.IsValidPropertySignature(parts.Identifier, parts.Parameters.AsSpan(), declaringTypeGenericParameterCount)`.

`bool TryParsePropertySignature(string propertySignature, int declaringTypeGenericParameterCount, out (string Identifier, ImmutableArray<string> Parameters) parts)` gets an identifier and a collection of parameters from a property signature.
+ `propertySignature` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` represents the total number of type parameters of the declaring type and of the types that contain it. It must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The method returns `false` if the string is not a valid property signature, otherwise it returns `true` and fills `parts` with the parsed values.
+ The identifier ends before the first left parenthesis, or at the end of the string if there is none. The method returns `false` if the identifier is not valid, as defined above. As a result, the method returns `false` for a string with a number of type parameters or a return type, since a valid identifier, or the identifier at the end of an explicit implementation name, contains neither a backtick nor a tilde.
+ The method returns `false` if the string contains parentheses `()` but no parameters in `Parameters`.
+ Parameters are separated by the commas that are not between curly brackets or square brackets, as in a method signature.
+ A property signature is valid only if `TryParseParameter` returns `true` for each of its parameters, with the value of `declaringTypeGenericParameterCount` and zero as `methodGenericParameterCount`.
+ If the method returns `true`, `Parameters` is empty for a property that is not an indexer.

Examples:

| Property signature | `Identifier` | `Parameters` |
| ------------------ | ------------ | ------------ |
| `Count` | `Count` | None |
| `Item(System.Int32)` | `Item` | `System.Int32` |
| ```Item(`0,System.String[])``` | `Item` | `` `0``, `System.String[]` |
| `System#Collections#ICollection#Count` | `System#Collections#ICollection#Count` | None |
| `System#Collections#IList#Item(System.Int32)` | `System#Collections#IList#Item` | `System.Int32` |

In the third example, `declaringTypeGenericParameterCount` must be at least 1.

Note: except when its identifier is a conversion operator identifier, a valid property signature is also a valid method signature for the same value of `declaringTypeGenericParameterCount`, with the same identifier and parameters, no type parameters and no return type. The converse is not true: for instance, `#ctor` and ```Run``1``` are valid method signatures but not valid property signatures. Whether a signature names a method or a property is known from the object that contains it, as specified in the data model.

Methods `ToPropertySignature` and `TryParsePropertySignature` are inverses of each other. Calling both methods in sequence for a valid property signature, with the same value of `declaringTypeGenericParameterCount`, returns the original value.

### Explicit Implementation Name

An explicit implementation name, as defined in the *Explicit Interface Implementations* section of the [data model specification][data-model-spec], is the name of an implemented interface, followed by a number sign (`#`) and the identifier of the implemented method or property. For an indexer, this identifier is its name, as specified in the [Property Signature](#property-signature) section. The interface name uses its own encoding, called the *interface encoding* below, which differs from that of parameter types.

`bool IsValidInterfaceName(string interfaceName)` returns `true` if the string is a valid interface name in the interface encoding, otherwise it returns `false`.
+ `interfaceName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ A valid interface name is a named type, as defined below, without suffixes.

A string is a valid type in the interface encoding if it is a base type followed by zero or more suffixes, according to the data model specification, and the following rules:
+ A base type that is a single valid identifier, without number signs and without type arguments, is a type parameter. Its name is not checked against the type parameters of the declaring type, which are not known: any valid identifier is accepted, including `nint` and `nuint`.
+ Any other base type is a named type. It is divided into parts at each number sign that is not between curly brackets. Each part is a valid identifier, optionally followed by type arguments between curly brackets, separated by commas that are not between nested curly brackets or square brackets. Each type argument is itself a valid type in the interface encoding.
+ The namespace qualified name and the type segments of a named type are divided with the namespace split, as specified in the [Full Type Name](#full-type-name) section, where a part that has type arguments plays the role of a part that contains a backtick. As a result, the type name starts at the first part that has type arguments, or is the last part if none does, and a named type is invalid if there is no part before its type name. In particular, a named type in the global namespace, such as `List{T}`, is invalid.
+ A suffix is either a question mark (`?`), or an array suffix: `[]`, or a left square bracket, *n* - 1 commas and a right square bracket, for an array of rank *n*. The rank must not exceed the maximum rank, as specified in the [Array Rank Limit](#array-rank-limit) section.
+ The string contains no whitespace, and curly brackets with no type argument between them are invalid.
+ The nesting depth of the type must not exceed `MaxNestingDepth`, as specified in the [Nesting Depth Limit](#nesting-depth-limit) section.

Note: the data model does not check whether the type before a question mark is a value type. Neither does this method: for instance, `System#IEquatable{System#String?}` is a valid interface name.

`string ToExplicitImplementationName(string interfaceName, string identifier)` returns an explicit implementation name from an interface name and a method or property identifier.
+ `interfaceName` and `identifier` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `interfaceName` must be a valid interface name (validated using the `IsValidInterfaceName` method), otherwise the method throws `ArgumentException`.
+ The identifier must be a valid identifier (validated using the `IsValidIdentifier` method), otherwise the method throws `ArgumentException`.
+ The explicit implementation name is `interfaceName`, followed by a number sign, followed by `identifier`.

`string ToExplicitImplementationName((string InterfaceName, string Identifier) parts)` is a shortcut to the method above that returns the same result after deconstructing `parts`.

`bool TryParseExplicitImplementationName(string explicitImplementationName, out (string InterfaceName, string Identifier) parts)` gets an interface name and a method or property identifier from an explicit implementation name.
+ `explicitImplementationName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The method locates the last number sign in the string. If none is found, the method returns `false`, otherwise it splits the string around that number sign: the left part is the interface name, and the right part is the identifier.
+ The method returns `false` if the interface name is not valid (validated using the `IsValidInterfaceName` method), or if the identifier is not a valid identifier (validated using the `IsValidIdentifier` method). Otherwise it returns `true` and fills `parts` with these values.

Examples:

| Explicit implementation name | `InterfaceName` | `Identifier` |
| ---------------------------- | --------------- | ------------ |
| `System#IDisposable#Dispose` | `System#IDisposable` | `Dispose` |
| `System#Collections#Generic#IComparer{System#Collections#Generic#KeyValuePair{System#Int32,T}}#Compare` | `System#Collections#Generic#IComparer{System#Collections#Generic#KeyValuePair{System#Int32,T}}` | `Compare` |
| ```System#IEquatable{System#Collections#Generic#List{T}[,]}#Equals``` | ```System#IEquatable{System#Collections#Generic#List{T}[,]}``` | `Equals` |
| ```Ns#Host{System#String}#IInner{T}#Run``` | ```Ns#Host{System#String}#IInner{T}``` | `Run` |

Note: the last number sign always separates the interface name from the identifier, because the identifier contains no number sign, and the number signs in the type arguments of the interface come before it.

Methods `ToExplicitImplementationName` (the tuple version) and `TryParseExplicitImplementationName` are inverses of each other. Calling both methods in sequence for a valid explicit implementation name returns the original value.

### Parameter

A parameter, as defined in the *Parameters* section of the [data model specification][data-model-spec], is a parameter type followed by an at sign (`@`) if the parameter is passed by reference. Parameters can be generated or parsed using the methods below.

`string ToParameter(string parameterType, bool isByReference, int declaringTypeGenericParameterCount, int methodGenericParameterCount)` returns a parameter from a parameter type and an indication of whether the parameter is passed by reference.
+ `parameterType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ `parameterType` must be a valid parameter type for the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, as defined in the [Parameter Type](#parameter-type) section, otherwise the method throws `ArgumentException`.
+ If `isByReference` is `true`, the parameter is `parameterType` followed by an at sign. Otherwise, it is `parameterType`.

`string ToParameter((string ParameterType, bool IsByReference) parts, int declaringTypeGenericParameterCount, int methodGenericParameterCount)` is a shortcut to the method above that returns the same result after deconstructing `parts`.

`bool TryParseParameter(string parameter, int declaringTypeGenericParameterCount, int methodGenericParameterCount, out (string ParameterType, bool IsByReference) parts)` gets a parameter type and an indication of whether the parameter is passed by reference from a parameter.
+ `parameter` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` represent the total number of type parameters of the declaring type and of the types that contain it, and the number of type parameters of the method, respectively. They must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The method returns `false` if the string is not a valid parameter, otherwise it returns `true` and fills `parts` with the parsed values.
+ A parameter is valid only if the string without its final at sign, if any, is a valid parameter type for the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`. As a consequence, the method returns `false` if the string contains more than one at sign, or an at sign anywhere else than at the end.
+ If the method returns `true`, `ParameterType` is the string without its final at sign, if any, and `IsByReference` is `true` if and only if the string ends with an at sign.

Example: for the parameter `System.Int32[]@`, `ParameterType` is `System.Int32[]` and `IsByReference` is `true`. For the parameter `System.Int32[]`, `ParameterType` is `System.Int32[]` and `IsByReference` is `false`.

Methods `ToParameter` (the tuple version) and `TryParseParameter` are inverses of each other:
+ If `ToParameter` returns a string for a tuple and given values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, `TryParseParameter` called with that string and the same values returns `true` and the original tuple.
+ If `TryParseParameter` returns `true` for a string and given values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, `ToParameter` called with the resulting tuple and the same values returns the original string.

### Parameter Type

A parameter type, as defined in the *Parameter Types* section of the [data model specification][data-model-spec], is a base type followed by zero or more suffixes. A parameter type has one of three forms, according to its last suffix:
+ A parameter type without suffix, which is a base type. It is generated with `ToDeclaringTypeParameterType`, `ToMethodParameterType` or `ToParameterType`, and parsed with `TryParseParameterType`.
+ An array type, whose last suffix is an array suffix. It is generated with `ToArrayParameterType` and parsed with `TryParseArrayParameterType`.
+ A pointer type, whose last suffix is an asterisk. It is generated with `ToPointerParameterType` and parsed with `TryParsePointerParameterType`.

A string is a *valid parameter type* for given values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount` if one of `TryParseParameterType`, `TryParseArrayParameterType` and `TryParsePointerParameterType` returns `true` for it with these values. For any string and any values, at most one of these methods returns `true`.

Note: a parameter, which can end with an at sign, is not a parameter type. The three methods above return `false` for a string that contains an at sign.

Parameter types without suffix can be generated or parsed using the methods below.

`string ToDeclaringTypeParameterType(int typeParameterIndex, int declaringTypeGenericParameterCount)` returns the parameter type that refers to a type parameter of the declaring type.
+ The index must be greater than or equal to zero, and less than `declaringTypeGenericParameterCount`, otherwise the method throws `ArgumentOutOfRangeException`.

`string ToMethodParameterType(int typeParameterIndex, int methodGenericParameterCount)` returns the parameter type that refers to a type parameter of the method.
+ The index must be greater than or equal to zero, and less than `methodGenericParameterCount`, otherwise the method throws `ArgumentOutOfRangeException`.

A named type, as opposed to a type parameter, is written as a namespace qualified name followed by one or more type segments, each with optional type arguments. One such type segment is represented by the `ParameterTypeSegment` record, in the `CSharpV.Models` namespace:

`public record ParameterTypeSegment(string Identifier, ImmutableArray<string> TypeArguments)`

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `Identifier` | `String` | The identifier of the type. |
| `TypeArguments` | `ImmutableArray<String>` | The type arguments of the type parameters that the type declares, each one a parameter type. Empty if the type declares no type parameters. |

The record does not validate its values, except that a `default` value of `TypeArguments` is replaced by an empty collection. Two instances are equal if their `Identifier` values are equal, using ordinal string comparison, and their `TypeArguments` contain equal elements in the same order, using ordinal string comparison.

`string ToParameterType(string namespaceQualifiedName, ReadOnlySpan<ParameterTypeSegment> segments, int declaringTypeGenericParameterCount, int methodGenericParameterCount)` returns a parameter type from a namespace qualified name and a collection of type segments, from the outermost containing type to the type itself.
+ `namespaceQualifiedName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The namespace qualified name must be valid, otherwise the method throws `ArgumentException`.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The collection must contain at least one element, otherwise the method throws `ArgumentException`.
+ No element in the collection can be `null`, otherwise the method throws `ArgumentException`.
+ The `Identifier` of each element must not be `null` and must be a valid identifier (validated using the `IsValidIdentifier` method), otherwise the method throws `ArgumentException`.
+ No type argument of an element can be `null`, and all must be valid parameter types for the same values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, otherwise the method throws `ArgumentException`. Type arguments can be array or pointer types.
+ If the collection contains more than one element, the `TypeArguments` of the first element must not be empty, otherwise the method throws `ArgumentException`.
+ The nesting depth of the resulting parameter type must not exceed `MaxNestingDepth`, otherwise the method throws `ArgumentException`. See the [Nesting Depth Limit](#nesting-depth-limit) section.
+ Condition: `StringFormatHelper.IsValidNamespaceQualifiedName(namespaceQualifiedName) && StringFormatHelper.AreValidParameterTypeSegments(segments, declaringTypeGenericParameterCount, methodGenericParameterCount)`.
+ The parameter type is `namespaceQualifiedName`, followed by a dot, followed by the type segments separated by dots. Each type segment is its `Identifier`, followed, if its `TypeArguments` is not empty, by a left curly bracket, the type arguments separated by commas, and a right curly bracket.

`bool AreValidParameterTypeSegments(ReadOnlySpan<ParameterTypeSegment> segments, int declaringTypeGenericParameterCount, int methodGenericParameterCount)` returns `true` if the collection is valid for `ToParameterType`, according to the rules above on `segments`, including the nesting depth of the result, otherwise it returns `false`. In particular, it returns `false` for an empty collection.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.

`string ToParameterType((int TypeParameterIndex, int DeclaringTypeGenericParameterCount, int MethodGenericParameterCount, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) parts)` is a shortcut to one of `ToDeclaringTypeParameterType`, `ToMethodParameterType`, or the overload of `ToParameterType` that takes a collection of type segments, that returns the same result after deconstructing `parts`, according to the rules below:
+ If `TypeParameterIndex` is greater than or equal to zero after deconstruction, one of the following methods is used:
  * `ToDeclaringTypeParameterType` if `DeclaringTypeGenericParameterCount` is greater than zero.
  * `ToMethodParameterType` if `MethodGenericParameterCount` is greater than zero.
  * If one of `DeclaringTypeGenericParameterCount` or `MethodGenericParameterCount` is greater than zero, and the other is not, the actual value of the other count is ignored, even if negative.
  * If neither is greater than zero, or both are, this method throws `ArgumentException`. The caller decides whether `TypeParameterIndex` applies to a type parameter of the declaring type, or the method, by selecting which of `DeclaringTypeGenericParameterCount` or `MethodGenericParameterCount` is greater than zero.
+ Otherwise, the overload of `ToParameterType` that takes a collection of type segments is used, with the values of `NamespaceQualifiedName`, `Segments` (as a span), `DeclaringTypeGenericParameterCount` and `MethodGenericParameterCount`.
+ Condition: `StringFormatHelper.IsValidParameterTypeParts(parts)`.

`bool IsValidParameterTypeParts((int TypeParameterIndex, int DeclaringTypeGenericParameterCount, int MethodGenericParameterCount, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) parts)` returns `true` if the values are valid for the tuple overload of `ToParameterType`, otherwise it returns `false`:
+ If `TypeParameterIndex` is greater than or equal to zero, the method returns `true` if exactly one of `DeclaringTypeGenericParameterCount` and `MethodGenericParameterCount` is greater than zero, otherwise it returns `false`. It does not check the index against the count, which is the cause of an `ArgumentOutOfRangeException`, and throws no exception.
+ Otherwise, the method returns the value of `IsValidNamespaceQualifiedName(NamespaceQualifiedName) && AreValidParameterTypeSegments(Segments.AsSpan(), DeclaringTypeGenericParameterCount, MethodGenericParameterCount)`, and throws the exceptions of these predicates.

`bool TryParseParameterType(string parameterType, int declaringTypeGenericParameterCount, int methodGenericParameterCount, out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, ImmutableArray<ParameterTypeSegment> Segments) parts)` gets a type parameter index, or a namespace qualified name and a collection of type segments, from a parameter type.
+ `parameterType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` represent the total number of type parameters of the declaring type and of the types that contain it, and the number of type parameters of the method, respectively. They must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The method returns `false` if the string is not a valid parameter type, or if it is an array or pointer type, otherwise it returns `true` and fills `parts` with the parsed values.
+ A named type is divided into parts at each dot that is not between curly brackets. The namespace qualified name and the type segments are then divided with the namespace split, as specified in the [Full Type Name](#full-type-name) section, where a part that has type arguments plays the role of a part that contains a backtick: the type segments start at the first part that has type arguments, or are the last part if none does. The method returns `false` if there is no part before the type segments.
+ The method returns `false` if the string contains curly brackets `{}` but no type arguments between them.
+ The method returns `false` if the nesting depth of the parameter type exceeds `MaxNestingDepth`. See the [Nesting Depth Limit](#nesting-depth-limit) section.
+ A parameter type that refers to a type parameter is valid only if its index is less than `declaringTypeGenericParameterCount` or `methodGenericParameterCount`, whichever applies. A parameter type with type arguments is valid only if each type argument, in any of its type segments, is itself a valid parameter type for the same counts, which can be an array or pointer type; this applies recursively to nested type arguments.
+ If the method returns `true`:
  * If both `DeclaringTypeParameterIndex` and `MethodTypeParameterIndex` are less than zero, then these values should be ignored, and `NamespaceQualifiedName` and `Segments` contain valid values. `Segments` contains the type segments in the order in which they appear.
  * If `DeclaringTypeParameterIndex` is greater than or equal to zero it corresponds to the type parameter index of the declaring type. It is less than `declaringTypeGenericParameterCount`, and `MethodTypeParameterIndex` is less than zero.
  * If `MethodTypeParameterIndex` is greater than or equal to zero it corresponds to the type parameter index of the method. It is less than `methodGenericParameterCount`, and `DeclaringTypeParameterIndex` is less than zero.
  * `DeclaringTypeParameterIndex` and `MethodTypeParameterIndex` are never greater than or equal to zero simultaneously.

Methods `ToParameterType` (the tuple version) and `TryParseParameterType` are inverses of each other in the following sense.

If `ToParameterType` returns a string for a tuple, `TryParseParameterType` called with that string and the `DeclaringTypeGenericParameterCount` and `MethodGenericParameterCount` values of the tuple returns `true`, and the `out` tuple matches the original one:
+ If `TypeParameterIndex` was less than zero, both indexes are less than zero, `NamespaceQualifiedName` contains the original value, and `Segments` contains type segments equal to the original ones, in the same order.
+ Otherwise, the index that corresponds to the count greater than zero is equal to `TypeParameterIndex`, and the other index is less than zero.

Conversely, if `TryParseParameterType` returns `true` for a string and given values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, a tuple can be built from the parsed values so that `ToParameterType` returns the original string, as follows:
+ If both `DeclaringTypeParameterIndex` and `MethodTypeParameterIndex` are less than zero, the tuple can start with `-1`, the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, followed by the values of `NamespaceQualifiedName` and `Segments`.
+ If `DeclaringTypeParameterIndex` is greater than or equal to zero, the tuple can start with its value, followed by the value of `declaringTypeGenericParameterCount`, followed by `0` and empty values for `NamespaceQualifiedName` and `Segments`.
+ If `MethodTypeParameterIndex` is greater than or equal to zero, the tuple can start with its value, followed by `0`, then the value of `methodGenericParameterCount`, and finally by empty values for `NamespaceQualifiedName` and `Segments`.

Example: for ```System.Collections.Generic.Dictionary{`0,System.String}.KeyCollection```, `NamespaceQualifiedName` is `System.Collections.Generic`, and `Segments` contains (`Dictionary`, [`` `0``, `System.String`]) and (`KeyCollection`, []). For `Ns.NonGenericOuter.Nested`, `NamespaceQualifiedName` is `Ns.NonGenericOuter` and `Segments` contains (`Nested`, []).

Array and pointer types can be generated or parsed using the methods below. Each of these methods handles only the last suffix of a parameter type: the element type it takes or returns is a parameter type that can have suffixes of its own.

`string ToArrayParameterType(string elementType, int rank, int declaringTypeGenericParameterCount, int methodGenericParameterCount)` returns an array type from the type of its elements and its number of dimensions.
+ `elementType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `rank` must be greater than or equal to one, and less than or equal to the maximum rank, otherwise the method throws `ArgumentOutOfRangeException`. See the [Array Rank Limit](#array-rank-limit) section.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ `elementType` must be a valid parameter type for the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, otherwise the method throws `ArgumentException`.
+ The nesting depth of the resulting parameter type must not exceed `MaxNestingDepth`, otherwise the method throws `ArgumentException`. See the [Nesting Depth Limit](#nesting-depth-limit) section.
+ The array type is `elementType` followed by `[]` if `rank` is one. Otherwise, it is `elementType` followed by a left square bracket, `rank` occurrences of `0:` separated by commas, and a right square bracket.

`string ToArrayParameterType((string ElementType, int Rank) parts, int declaringTypeGenericParameterCount, int methodGenericParameterCount)` is a shortcut to the method above that returns the same result after deconstructing `parts`.

`bool TryParseArrayParameterType(string parameterType, int declaringTypeGenericParameterCount, int methodGenericParameterCount, out (string ElementType, int Rank) parts)` gets the type of the elements and the number of dimensions from an array type.
+ `parameterType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The method returns `false` if the string is not a valid parameter type for the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, or if it is not an array type, otherwise it returns `true` and fills `parts` with the parsed values.
+ If the method returns `true`, `ElementType` is the string without its last suffix, and `Rank` is one for the suffix `[]`, or the number of occurrences of `0:` in the suffix otherwise.

`string ToPointerParameterType(string elementType, int declaringTypeGenericParameterCount, int methodGenericParameterCount)` returns a pointer type from the type it points to.
+ `elementType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ `elementType` must be a valid parameter type for the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, otherwise the method throws `ArgumentException`.
+ The nesting depth of the resulting parameter type must not exceed `MaxNestingDepth`, otherwise the method throws `ArgumentException`. See the [Nesting Depth Limit](#nesting-depth-limit) section.
+ The pointer type is `elementType` followed by an asterisk.

`bool TryParsePointerParameterType(string parameterType, int declaringTypeGenericParameterCount, int methodGenericParameterCount, out string elementType)` gets the type that a pointer type points to.
+ `parameterType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The method returns `false` if the string is not a valid parameter type for the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, or if it is not a pointer type, otherwise it returns `true` and sets `elementType` to the string without its final asterisk.

Note: the data model does not check whether a type can be the target of a pointer, such as an unmanaged type in C#. Neither do these methods: for instance, `System.String*` is a valid pointer type.

Example: for the C# type `int[][,]`, written `System.Int32[0:,0:][]`, `TryParseArrayParameterType` returns `System.Int32[0:,0:]` as `ElementType` and one as `Rank`. Called on `System.Int32[0:,0:]`, it returns `System.Int32` as `ElementType` and two as `Rank`. For the C# type `int*[]`, written `System.Int32*[]`, `TryParseArrayParameterType` returns `System.Int32*` as `ElementType`, and `TryParsePointerParameterType` called on `System.Int32*` returns `System.Int32`.

Methods `ToArrayParameterType` (the tuple version) and `TryParseArrayParameterType` are inverses of each other, and so are methods `ToPointerParameterType` and `TryParsePointerParameterType`:
+ If the method whose name begins with `To` returns a string for given arguments, the corresponding method whose name begins with `TryParse`, called with that string and the same values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, returns `true` and the original element type and, for an array, rank.
+ If the method whose name begins with `TryParse` returns `true` for a string and given values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, the corresponding method whose name begins with `To`, called with the parsed values and the same counts, returns the original string.

### Full Member Signature

Methods in this section are not used by the extensions, but are useful to create or parse a full member signature.

Given a `FullMemberName` object, the full member signature is a string, made from `Namespace`, followed by a dot, followed by `TypeName`, followed by a dot, followed by `Signature`. `Signature` is a method signature or a property signature (see the [Property Signature](#property-signature) section).

`string ToFullMemberSignature(FullMemberName fullMemberName)` returns a full member signature from a `FullMemberName` object.

`fullMemberName` must not be `null`, otherwise the method throws `ArgumentNullException`.

`fullMemberName.IsValid` must return `true`, otherwise the method throws `ArgumentException`.

`bool TryParseFullMemberSignature(string fullMemberSignature, out FullMemberName fullMemberName)` gets a `FullMemberName` object from a full member signature.

`fullMemberSignature` must not be `null`, otherwise the method throws `ArgumentNullException`.

This method locates the last dot in `fullMemberSignature` before the first left parenthesis or tilde (`~`), whichever comes first, or the last dot if the string contains neither. If no such dot is found, the method returns `false`, otherwise it splits the string around that dot:
+ The left part is called the full type name.
+ The right part is called the member signature.

Note: the identifier part of a method or property signature never contains a dot, even for an explicit implementation of an interface member, whose name uses number signs (`#`) instead. The dots after the first left parenthesis or tilde belong to parameter types or to a return type.

The full type name is then divided with the namespace split, as specified in the [Full Type Name](#full-type-name) section. The method returns `false` if the split fails, otherwise:
+ The left part is called the namespace name. This string is checked with `TryParseNamespaceQualifiedName`. The method returns `false` if the check fails.
+ The right part is called the type name. This string is checked with `TryParseTypeName`. The method returns `false` if the check fails, otherwise the value in `GenericParameterCount`, the total number of type parameters, is reused below.

Then the member signature is checked with `TryParseMethodSignature` and, if this check fails, with `TryParsePropertySignature`, with the `declaringTypeGenericParameterCount` parameter set to the value of `GenericParameterCount` that was returned from `TryParseTypeName`. The method returns `false` if both checks fail, otherwise it returns `true`.

When the method returns `true` the `FullMemberName` object is initialized as follows:
+ `Namespace` is set to the namespace name.
+ `TypeName` is set to the type name.
+ `Signature` is set to the member signature.

When the method returns `false` the `fullMemberName` parameter is initialized with all members set to the empty string.

Example: in ``System.Collections.Generic.List`1.Add(`0)`` the namespace name is `System.Collections.Generic`, the type name is ``List`1`` and the member signature is ``Add(`0)``. The value of `GenericParameterCount` returned by `TryParseTypeName` is 1.

Example: in ``Ns.Outer`1.Inner`1.Run``1(`0,`1,``0)`` the namespace name is `Ns`, the type name is ``Outer`1.Inner`1`` and the member signature is ``Run``1(`0,`1,``0)``. The value of `GenericParameterCount` returned by `TryParseTypeName` is 2, so `` `1`` is a valid index.

Example: in ``System.Collections.Generic.List`1.Item(System.Int32)`` the namespace name is `System.Collections.Generic`, the type name is ``List`1`` and the member signature is `Item(System.Int32)`, the signature of an indexer. In `Ns.Money.op_Implicit`, the member signature is `op_Implicit`, which is only valid as a property signature.

Methods `ToFullMemberSignature` and `TryParseFullMemberSignature` are inverses of each other:
+ For a `FullMemberName` object whose `IsValid` is `true`, `TryParseFullMemberSignature` called on the result of `ToFullMemberSignature` returns `true` and an object with the same `Namespace`, `TypeName` and `Signature` values.
+ For a string for which `TryParseFullMemberSignature` returns `true`, `ToFullMemberSignature` called on the resulting object returns the original string.

### Nesting Depth Limit

Parameter types can be nested: a type argument is itself a parameter type, and can have its own type arguments, and the element type of an array or pointer type is itself a parameter type, which can have its own suffixes. Since a string can come from input that the caller does not control, such as a file provided by a user, the nesting depth accepted by the string format helper must be limited. This bounds the recursion depth needed to validate a string, whatever its content, and so prevents a stack overflow.

The nesting depth of a parameter type is defined as follows:
+ A parameter type without suffix that refers to a type parameter, or that has no type arguments, has a nesting depth of zero.
+ A parameter type without suffix that has type arguments has a nesting depth of one plus the greatest nesting depth of its type arguments, in all its type segments. As a result, several type segments with type arguments add a single level.
+ An array or pointer type has a nesting depth of one plus the nesting depth of its element type. As a result, each suffix adds one level, whatever the rank of an array.

For example, `System.String` and `` `0 `` have a nesting depth of zero, `System.Collections.Generic.List{System.String}` and `System.Int32[0:,0:]` have a nesting depth of one, ``System.Collections.Generic.List{System.Collections.Generic.List{`0}}`` and `System.Int32*[]` have a nesting depth of two, and `System.Collections.Generic.List{System.Int32[]}[]` has a nesting depth of three. ``Ns.Outer{System.Int32}.Inner{`0}`` has a nesting depth of one.

The same definition applies to a type in the interface encoding (see the [Explicit Implementation Name](#explicit-implementation-name) section), where a type parameter written as its name has a nesting depth of zero, and a question mark is a suffix like an array suffix and adds one level. For example, `System#IEquatable{System#Int32?[]}` has a nesting depth of three. The limit applies to the interface name as a whole, and to the return type of a conversion operator as to a parameter.

`int MaxNestingDepth` is a static property of the `StringFormatHelper` class that returns the greatest nesting depth accepted. Its value is `64`. Clients can read this property but cannot change it.

A parameter type whose nesting depth is greater than `MaxNestingDepth` is not valid (a nesting depth equal to `MaxNestingDepth` is accepted), even though it follows the format described in the data model specification. As a consequence:
+ `TryParseParameterType`, `TryParseArrayParameterType` and `TryParsePointerParameterType` return `false` for such a parameter type.
+ `TryParseParameter` returns `false` for a parameter that contains such a parameter type. The at sign of a parameter passed by reference does not count as a nesting level.
+ `TryParseMethodSignature`, `TryParsePropertySignature` and `TryParseFullMemberSignature` return `false` for a string that contains such a parameter type, in a parameter, in the return type, or in the interface name of an explicit implementation name. The parentheses of a method or property signature do not count as a nesting level: the limit applies to each parameter, to the return type, and to the interface name separately.
+ `IsValidInterfaceName` and `TryParseExplicitImplementationName` return `false`, and `ToExplicitImplementationName` throws `ArgumentException`, for an interface name whose nesting depth exceeds `MaxNestingDepth`.
+ `ToParameterType`, `ToMethodSignature` and `ToPropertySignature` throw `ArgumentException` if one of the elements of `parameters`, a type argument of one of the elements of `segments`, or `returnType`, is or contains such a parameter type, as for any other invalid element. `ToParameter`, `ToArrayParameterType` and `ToPointerParameterType` throw `ArgumentException` if their parameter type argument is such a parameter type.
+ `ToParameterType`, `ToArrayParameterType` and `ToPointerParameterType` throw `ArgumentException` if the parameter type they would return is such a parameter type. This happens when one of the type arguments, or the element type, has a nesting depth equal to `MaxNestingDepth`: it is valid, but the result has one more level.
+ `ToFullMemberSignature` throws `ArgumentException` if the `Signature` member of `fullMemberName` contains such a parameter type, since `IsValid` returns `false`.
+ All extension properties and methods that validate a method or property signature consider it invalid.

Methods that build a string and methods that parse it remain inverses of each other, since they apply the same limit.

Note: `MaxNestingDepth` is a property and not a constant so that a future version of the extensions can change its value without requiring clients to be compiled again.

### Array Rank Limit

The data model does not limit the number of dimensions of a multidimensional array. The string format helper applies the same limit as .NET: the maximum rank is `32`. This value is a constant of the implementation, not exposed to clients.

An array type whose rank is greater than the maximum rank is not valid (a rank equal to the maximum rank is accepted), even though it follows the format described in the data model specification. As with the nesting depth limit, this applies wherever such an array type appears, including in a type argument, in the element type of another array or pointer type, in the return type of a conversion operator, and in the interface encoding, where the rank of an array is the number of commas in its suffix plus one. As a consequence:
+ `TryParseParameterType`, `TryParseArrayParameterType`, `TryParsePointerParameterType` and `TryParseParameter` return `false` for a string that contains such an array type.
+ `IsValidInterfaceName` and `TryParseExplicitImplementationName` return `false` for a string that contains such an array type.
+ `TryParseMethodSignature`, `TryParsePropertySignature` and `TryParseFullMemberSignature` return `false` for a string that contains such an array type.
+ `ToArrayParameterType` throws `ArgumentOutOfRangeException` if `rank` is greater than the maximum rank.
+ The methods whose name begins with `To` throw `ArgumentException` if one of their parameter type or parameter arguments contains such an array type, as for any other invalid argument.
+ All extension properties and methods that validate a method or property signature consider it invalid.

### Declaring Type Signature

`string ToDeclaringTypeSignature(string namespaceQualifiedName, params ReadOnlySpan<TypeSegment> segments)` returns a declaring type signature from a namespace qualified name and a collection of type segments, from the outermost containing type to the declaring type itself.
+ `namespaceQualifiedName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `namespaceQualifiedName` must be valid, otherwise the method throws `ArgumentException`.
+ `segments` must be valid for `ToTypeName`, otherwise the method throws `ArgumentException`, as specified in the [Type Name](#type-name) section.
+ Condition: `StringFormatHelper.IsValidNamespaceQualifiedName(namespaceQualifiedName) && StringFormatHelper.AreValidTypeSegments(segments)`.
+ The declaring type signature is `namespaceQualifiedName`, followed by a dot, followed by the type name that `ToTypeName` returns for `segments`.

`bool TryParseDeclaringTypeSignature(string declaringTypeSignature, out (string NamespaceQualifiedName, ImmutableArray<TypeSegment> Segments, int GenericParameterCount) parts)` gets a namespace qualified name, a collection of type segments and the total number of type parameters from a declaring type signature.
+ `declaringTypeSignature` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The method divides the string with the namespace split, as specified in the [Full Type Name](#full-type-name) section, and checks the namespace name with `TryParseNamespaceQualifiedName` and the type name with `TryParseTypeName`.
+ The method returns `false` if the split or one of the checks fails, otherwise it returns `true` and fills `parts` with the namespace name and with the values that `TryParseTypeName` returns for the type name.

Example: for ```Ns.Outer`1.Inner`1```, `NamespaceQualifiedName` is `Ns`, `Segments` contains (`Outer`, 1) and (`Inner`, 1), and `GenericParameterCount` is 2.

Note: `TryParseFullTypeName` accepts the same strings as `TryParseDeclaringTypeSignature` and performs the same validation. Only the returned values differ.

Methods `ToDeclaringTypeSignature` and `TryParseDeclaringTypeSignature` are inverses of each other:
+ For arguments for which `ToDeclaringTypeSignature` returns a string, `TryParseDeclaringTypeSignature` called on that string returns `true`, the original namespace qualified name, and type segments equal to the original ones, in the same order.
+ For a string for which `TryParseDeclaringTypeSignature` returns `true`, `ToDeclaringTypeSignature` called with the resulting `NamespaceQualifiedName` and `Segments` returns the original string.

## Identifier Helper

The identifier helper contains methods used to check that strings are valid identifiers. These methods are in the `IdentifierHelper` static class, in the `CSharpV.Models` namespace.

The definition of a valid identifier can be found in the *Identifiers* section of the [data model specification][data-model-spec].

`bool IsValidIdentifier(string identifier)` returns `true` if the string is a valid identifier, otherwise it returns `false`. The method throws `ArgumentNullException` if `identifier` is `null`, and does not throw any other exception.

`bool AreValidIdentifiers(ReadOnlySpan<string> identifiers)` returns `true` if no element of the collection is `null` and all are valid identifiers (validated using the `IsValidIdentifier` method), otherwise it returns `false`. It returns `true` for an empty collection, and throws no exception. It is the predicate of `ToNamespaceQualifiedName` (see the [Namespace Qualified Name](#namespace-qualified-name) section), and is in this class because it validates identifiers.

Caveat: the method uses the Unicode tables of the runtime it runs on, which are those of the data model specification when it runs on .NET 10. The .NET Standard 2.0 target can run on an older runtime, such as .NET Framework when a Roslyn analyzer is hosted by Visual Studio, whose Unicode tables are older: a character added or recategorized in a later version of Unicode can then be accepted or rejected differently than on .NET 10.

All methods of the string format helper, including those whose name begins with `TryParse`, use `IsValidIdentifier` wherever a valid identifier is required.

[data-model-spec]: https://github.com/C-Sharp-V/DataModel/blob/master/Doc/DataModel-Specification.md
