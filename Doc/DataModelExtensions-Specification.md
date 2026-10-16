# Data Model Extensions - Specification

This is the specification document for the data model extensions used in C#V components.

## Summary

This section is informative only. It provides some context.

The data model described in [this specification][data-model-spec] defines a set of classes that only contain properties. For some of them, only a subset of values is valid -- for example a string that can only be a qualified name. To help developers validate instances of these classes, such as checking that a string expected to contain a qualified name actually does, we define extensions containing the validation code.

## Architecture

The data model extensions are provided as a .NET assembly targeting .NET 10. The assembly contains extension blocks, a C# 14 feature, that hold validation properties and methods, and static classes of helper methods.

This assembly references the data model assembly as an ordinary package.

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

Collections are valid if all items are valid, and for those that disallow duplicates, if there are no duplicates, otherwise they are not. Unless specified otherwise, an empty collection is valid in itself. For instance, for a `MethodContract` instance with no precondition `IsPreconditionsValid` returns `true`, but this does not imply that `IsValid` returns `true` for the instance.

To implement these extensions, refer to the data model specification document, which defines what is valid and what is not.

### Versioning

This is the specification of version 1.3 of the data model extensions. It references version 1.2 of the [data model][data-model-spec].

Version 1.2 extends `MethodContract.IsInheritDocValid`, which now also accepts `FullMethodName.Empty` as the value of `InheritDoc` (see the [`MethodContract` Extension](#methodcontract-extension) section). Objects that were valid in version 1.1 are still valid.

Version 1.3 supports the method signatures of version 1.2 of the data model, whose parameters can be arrays, pointers and parameters passed by reference. It adds the methods of the [Parameter](#parameter) section, and the methods for array and pointer types of the [Parameter Type](#parameter-type) section. Existing methods accept the new formats wherever the data model allows them, the nesting depth limit also counts array and pointer suffixes (see the [Nesting Depth Limit](#nesting-depth-limit) section), and the rank of arrays is limited to that of .NET (see the [Array Rank Limit](#array-rank-limit) section). Strings and objects that were valid in version 1.2 are still valid, and existing methods return the same results for them.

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

### `FullMethodName` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsNamespaceValid` | `Boolean` | Validates member `Namespace` of the `FullMethodName` class using the `TryParseNamespaceQualifiedName` method. |
| `IsTypeNameValid` | `Boolean` | Validates member `TypeName` of the `FullMethodName` class using the `TryParseTypeName` method. |
| `IsSignatureValid` | `Boolean` | Validates member `Signature` of the `FullMethodName` class using the `TryParseMethodSignature` method (see note below). |
| `IsValid` | `Boolean` | Validates the entire instance of the `FullMethodName` class. |

Note: a method signature cannot be validated in isolation because it may refer to type parameters of the declaring type. Therefore, this property uses `int.MaxValue` as the number of type parameters for the declaring type, and a method is provided for when this count is known:
+ `bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)` transfers the call to `TryParseMethodSignature` with the provided `declaringTypeGenericParameterCount`.
+ This method does not test `declaringTypeGenericParameterCount` itself: if it is less than zero, `TryParseMethodSignature` throws `ArgumentOutOfRangeException`.
+ `IsValid` returns `true` only if `IsNamespaceValid` and `IsTypeNameValid` are `true`, and `IsSignatureValidForDeclaringType` returns `true` for the number of type parameters that `TryParseTypeName` gets from `TypeName`. As a result, `IsSignatureValid` can be `true` while `IsValid` is `false`, even though `IsNamespaceValid` and `IsTypeNameValid` are also `true`.

### `Precondition` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsConditionEmpty` | `Boolean` | Checks whether member `Condition` of the `Precondition` class is the empty string. |
| `IsExceptionValid` | `Boolean` | Validates member `Exception` of the `Precondition` class. |
| `IsValid` | `Boolean` | Validates the entire instance of the `Precondition` class. |

Note: the condition can only be validated in the more general context of the program that uses it. Instead of trying to validate only part of it -- whether it is syntactically correct for instance -- we leave that to analyzers and compilers. However, if `IsConditionEmpty` is `true`, then the instance is invalid.

Note: since there is no requirement on the content of the `Description` member, there is no associated validation property.

### `Postcondition` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsConditionEmpty` | `Boolean` | Checks whether member `Condition` of the `Postcondition` class is the empty string. |
| `IsValid` | `Boolean` | Validates the entire instance of the `Postcondition` class. |

Note: the condition can only be validated in the more general context of the program that uses it. Instead of trying to validate only part of it -- whether it is syntactically correct for instance -- we leave that to analyzers and compilers. However, if `IsConditionEmpty` is `true`, then the instance is invalid.

Note: since there is no requirement on the content of the `Description` member, there is no associated validation property.

### `MethodContract` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsSignatureValid` | `Boolean` | Validates member `Signature` of the `MethodContract` class using the `TryParseMethodSignature` method (see note below). |
| `IsInheritDocValid` | `Boolean` | Validates member `InheritDoc` of the `MethodContract` class (see note below). |
| `IsPreconditionsValid` | `Boolean` | Validates member `Preconditions` of the `MethodContract` class. The empty list is valid. |
| `IsPostconditionsValid` | `Boolean` | Validates member `Postconditions` of the `MethodContract` class. The empty list is valid. |
| `IsExceptionsValid` | `Boolean` | Validates member `Exceptions` of the `MethodContract` class. The empty list is valid. |
| `IsValid` | `Boolean` | Validates the entire instance of the `MethodContract` class (see note below). |

Note: a method signature cannot be validated in isolation because it may refer to type parameters of the declaring type. The same goes for `IsValid` when validating the entire `MethodContract` object. Therefore, these properties use `int.MaxValue` as the number of type parameters for the declaring type, and two methods are provided for when this count is known (when validating a `TypeContract` object, for instance):
+ `bool IsSignatureValidForDeclaringType(int declaringTypeGenericParameterCount)` transfers the call to `TryParseMethodSignature` with the provided `declaringTypeGenericParameterCount`.
+ `bool IsValidForDeclaringType(int declaringTypeGenericParameterCount)` performs the same checks as the `IsValid` property except for using `IsSignatureValidForDeclaringType` to validate the `Signature` member.
+ `IsSignatureValidForDeclaringType` does not test `declaringTypeGenericParameterCount` itself: if it is less than zero, `TryParseMethodSignature` throws `ArgumentOutOfRangeException`.
+ `IsValidForDeclaringType` performs other checks and may not reach that call, so it tests `declaringTypeGenericParameterCount` first and throws `ArgumentOutOfRangeException` if it is less than zero.

Note: `IsInheritDocValid` returns `true` if `InheritDoc` is `null`, or if it is equal to `FullMethodName.Empty` (its `Namespace`, `TypeName` and `Signature` members are all the empty string), the value that represents an empty `<inheritdoc/>` element. Otherwise, it only checks whether its content, a `FullMethodName` object, is valid. As a result, `IsInheritDocValid` returns `true` for `FullMethodName.Empty` even though `IsValid` returns `false` for this object, and returns `false` for any other `FullMethodName` object with an empty member. Checking whether `InheritDoc` matches an existing method, or finding the method that an empty `<inheritdoc/>` element refers to, requires knowledge of other `AssemblyContract` objects, which is outside the scope of these extensions.

Note: `FullMethodName.Empty` is not `null`, so when `InheritDoc` is equal to it, `IsValid` applies the same consistency checks as for any other inherited documentation.

Note: since there is no requirement on the content of the `NoThrow` member, there is no associated validation property. `IsValid` checks that `NoThrow` and other members are consistent, though.

Note: it is not an error for `Exceptions` to declare exceptions that are also listed in `Preconditions`. Sometimes an argument that is a candidate for a precondition cannot be verified as such, in which case `Exceptions` contains `ArgumentException`.

Note about duplicates: they are allowed in the `Preconditions`, `Postconditions` and `Exceptions` members.

### `TypeContract` Extension

| Property Name | Type | Comment |
| ------------- | ---- | ------- |
| `IsSignatureValid` | `Boolean` | Validates member `Signature` of the `TypeContract` class using the `TryParseDeclaringTypeSignature` method. |
| `IsMethodsValid` | `Boolean` | Validates member `Methods` of the `TypeContract` class (see note below). The empty list is valid. |
| `IsValid` | `Boolean` | Validates the entire instance of the `TypeContract` class. |

Note: `IsMethodsValid` is a special case. It calls `TryParseDeclaringTypeSignature` on the `Signature` member to obtain the number of type parameters of the declaring type. If `Signature` is valid, each item in `Methods` is validated using the `MethodContract.IsValidForDeclaringType` method with this number. Otherwise, each item is validated without this information, using the `MethodContract.IsValid` property. `TypeContract.IsValid` returns `false` if `Signature` is invalid, and therefore always validates items using `MethodContract.IsValidForDeclaringType`.

Note: `IsSignatureValid` can be used to check an instance of `TypeContract` in isolation, but, when part of a namespace contract, the namespace qualified name in the namespace contract and in the type signature must match. For this purpose two dedicated methods are provided:
+ `bool IsSignatureValidForNamespace(string namespaceQualifiedName)` calls `TryParseDeclaringTypeSignature`. It returns `false` if the call returns `false`, or if the provided namespace qualified name and the one parsed do not match, using ordinal string comparison. Otherwise it returns `true`. The method does not check if the `namespaceQualifiedName` parameter is a valid name.
+ `bool IsValidForNamespace(string namespaceQualifiedName)` performs the same checks as the `IsValid` property except for using `IsSignatureValidForNamespace` to validate the `Signature` member.
+ In both methods, `namespaceQualifiedName` must not be `null`, otherwise the method throws `ArgumentNullException`.

Note about duplicates: the `Methods` collection must not contain two valid items with the same value (using ordinal string comparison) in the `Signature` member, otherwise the collection is invalid and `IsMethodsValid` returns `false`.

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

### Namespace Qualified Name

`string ToNamespaceQualifiedName(IEnumerable<string> parts)` returns a namespace qualified name from a collection of strings.
+ `parts` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The collection must contain at least one element, otherwise the method throws `ArgumentException`.
+ No element in the collection can be `null`, otherwise the method throws `ArgumentException`.
+ All elements must be valid identifiers (validated using the `IsValidIdentifier` method), otherwise the method throws `ArgumentException`.

`bool TryParseNamespaceQualifiedName(string namespaceQualifiedName, out IEnumerable<string> parts)` gets a collection of strings from a namespace qualified name.
+ `namespaceQualifiedName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The method returns `false` if the string is not a valid namespace qualified name, otherwise it returns `true` and sets the `parts` output parameter to the collection of strings.

Methods `ToNamespaceQualifiedName` and `TryParseNamespaceQualifiedName` are inverses of each other. Calling both methods in sequence for a valid namespace qualified name returns the original value.

### Type Name

`string ToTypeName(string identifier, int genericParameterCount)` returns a type name from an identifier and a number of type parameters.
+ The identifier must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The identifier must be a valid identifier (validated using the `IsValidIdentifier` method), otherwise the method throws `ArgumentException`.
+ The number of type parameters must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ If the number of type parameters is zero, the type name does not include a number of type parameters.

`string ToTypeName((string Identifier, int GenericParameterCount) parts)` is a shortcut to the method above that returns the same result after deconstructing `parts`.

`bool TryParseTypeName(string typeName, out (string Identifier, int GenericParameterCount) parts)` gets an identifier and a number of type parameters from a type name.
+ `typeName` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The method returns `false` if the string is not a valid type name, otherwise it returns `true` and fills `parts` with the parsed values.
+ `GenericParameterCount` is zero if the type name does not include a number of type parameters.

Methods `ToTypeName` and `TryParseTypeName` are inverses of each other. Calling both methods in sequence for a valid type name returns the original value.

### Full Type Name

Methods in this section are not used by the extensions, but are useful to create or parse a full type name.

Given a `FullTypeName` object, the full type name is a string, made from `Namespace`, followed by a dot, followed by `TypeName`.

`string ToFullTypeName(FullTypeName fullTypeName)` returns a full type name from a `FullTypeName` object.

`fullTypeName` must not be `null`, otherwise the method throws `ArgumentNullException`.

`fullTypeName.IsValid` must return `true`, otherwise the method throws `ArgumentException`.

`bool TryParseFullTypeName(string fullTypeNameText, out FullTypeName fullTypeName)` gets a `FullTypeName` object from a full type name.

`fullTypeNameText` must not be `null`, otherwise the method throws `ArgumentNullException`.

The method locates the last dot in the full type name. If no dot is found, the method returns `false`, otherwise it splits the string around that dot:
+ The left part is called the namespace name. This string is checked with `TryParseNamespaceQualifiedName`. The method returns `false` if the check fails.
+ The right part is called the type name. This string is checked with `TryParseTypeName`. The method returns `false` if the check fails.

When the method returns `true` the `FullTypeName` object is initialized as follows:
+ `Namespace` is set to the namespace name.
+ `TypeName` is set to the type name.

When the method returns `false` the `fullTypeName` parameter is initialized with all members set to the empty string.

Example: in ``System.Collections.Generic.List`1`` the namespace name is `System.Collections.Generic` and the type name is ``List`1``.

Note: `TryParseDeclaringTypeSignature` accepts the same strings as `TryParseFullTypeName` and performs the same validation. Only the returned values differ.

Methods `ToFullTypeName` and `TryParseFullTypeName` are inverses of each other:
+ For a `FullTypeName` object whose `IsValid` is `true`, `TryParseFullTypeName` called on the result of `ToFullTypeName` returns `true` and an object with the same `Namespace` and `TypeName` values.
+ For a string for which `TryParseFullTypeName` returns `true`, `ToFullTypeName` called on the resulting object returns the original string.

### Method Signature

`string ToMethodSignature(string identifier, int methodGenericParameterCount, IEnumerable<string> parameters, int declaringTypeGenericParameterCount)` returns a method signature from an identifier, a number of type parameters and a collection of parameters. The number of type parameters of the declaring type is not part of the signature; it is only used to validate `parameters`.
+ `identifier` and `parameters` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The identifier must be either a valid identifier (validated using the `IsValidIdentifier` method) or `#ctor`, otherwise the method throws `ArgumentException`.
+ `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ `methodGenericParameterCount` must be zero if the identifier is `#ctor`, otherwise the method throws `ArgumentException`.
+ If `methodGenericParameterCount` is zero, the method signature does not include a number of type parameters.
+ The `parameters` collection can be empty.
+ `declaringTypeGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ No element in `parameters` can be `null`, otherwise the method throws `ArgumentException`.
+ All elements in `parameters` must be valid parameters, otherwise the method throws `ArgumentException`. An element is valid if `TryParseParameter` returns `true` for it with the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`.

`string ToMethodSignature((string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) parts, int declaringTypeGenericParameterCount)` is a shortcut to the method above that returns the same result after deconstructing `parts`.

`bool TryParseMethodSignature(string methodSignature, int declaringTypeGenericParameterCount, out (string Identifier, int MethodGenericParameterCount, IEnumerable<string> Parameters) parts)` gets an identifier, a number of type parameters and a collection of parameters from a method signature.
+ `methodSignature` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` represents the number of type parameters for the enclosing declaring type. It must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The method returns `false` if the string is not a valid method signature, otherwise it returns `true` and fills `parts` with the parsed values.
+ `MethodGenericParameterCount` is zero if the method signature does not include a number of type parameters.
+ The method returns `false` if the string contains parentheses `()` but no parameters in `Parameters`.
+ The method returns `false` if the identifier part is `#ctor` but the number of type parameters (as returned in `MethodGenericParameterCount`) is not zero.
+ A method signature is valid only if `TryParseParameter` returns `true` for each of its parameters, with the value of `declaringTypeGenericParameterCount` and the number of type parameters found in the signature.

Example: for the method signature `Fill(System.Int32[],System.Double[0:,0:]@)`, `Parameters` contains `System.Int32[]` and `System.Double[0:,0:]@`.

Methods `ToMethodSignature` and `TryParseMethodSignature` are inverses of each other. Calling both methods in sequence for a valid method signature, with the same value of `declaringTypeGenericParameterCount`, returns the original value.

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
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` represent the number of type parameters for the enclosing declaring type, and the method, respectively. They must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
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

`string ToParameterType(string namespaceQualifiedName, string identifier, IEnumerable<string> parameters, int declaringTypeGenericParameterCount, int methodGenericParameterCount)` returns a parameter type from a namespace qualified name, an identifier and a collection of type arguments.
+ The namespace qualified name must be valid, otherwise the method throws `ArgumentException`.
+ `namespaceQualifiedName`, `identifier` and `parameters` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The identifier must be a valid identifier (validated using the `IsValidIdentifier` method), otherwise the method throws `ArgumentException`.
+ The `parameters` collection can be empty.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ No element in `parameters` can be `null`, otherwise the method throws `ArgumentException`.
+ All elements in `parameters` must be valid parameter types for the same values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, otherwise the method throws `ArgumentException`. Elements can be array or pointer types.
+ The nesting depth of the resulting parameter type must not exceed `MaxNestingDepth`, otherwise the method throws `ArgumentException`. See the [Nesting Depth Limit](#nesting-depth-limit) section.

`string ToParameterType((int TypeParameterIndex, int DeclaringTypeGenericParameterCount, int MethodGenericParameterCount, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) parts)` is a shortcut to one of the three methods above that returns the same result after deconstructing `parts`, according to the rules below:
+ If `TypeParameterIndex` is greater than or equal to zero after deconstruction, one of the following methods is used:
  * `ToDeclaringTypeParameterType` if `DeclaringTypeGenericParameterCount` is greater than zero.
  * `ToMethodParameterType` if `MethodGenericParameterCount` is greater than zero.
  * If one of `DeclaringTypeGenericParameterCount` or `MethodGenericParameterCount` is greater than zero, and the other is not, the actual value of the other count is ignored, even if negative.
  * If neither is greater than zero, or both are, this method throws `ArgumentException`. The caller decides whether `TypeParameterIndex` applies to a type parameter of the declaring type, or the method, by selecting which of `DeclaringTypeGenericParameterCount` or `MethodGenericParameterCount` is greater than zero.
+ Otherwise, the overload for `ToParameterType` taking `namespaceQualifiedName` as its first parameter is used, with the values of `DeclaringTypeGenericParameterCount` and `MethodGenericParameterCount`.

`bool TryParseParameterType(string parameterType, int declaringTypeGenericParameterCount, int methodGenericParameterCount, out (int DeclaringTypeParameterIndex, int MethodTypeParameterIndex, string NamespaceQualifiedName, string Identifier, IEnumerable<string> Parameters) parts)` gets a type parameter index, or a namespace qualified name, an identifier and a collection of type arguments, from a parameter type.
+ `parameterType` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ `declaringTypeGenericParameterCount` and `methodGenericParameterCount` represent the number of type parameters for the enclosing declaring type, and the method, respectively. They must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ The method returns `false` if the string is not a valid parameter type, or if it is an array or pointer type, otherwise it returns `true` and fills `parts` with the parsed values.
+ The method returns `false` if the string contains curly brackets `{}` but no type arguments in `Parameters`.
+ The method returns `false` if the nesting depth of the parameter type exceeds `MaxNestingDepth`. See the [Nesting Depth Limit](#nesting-depth-limit) section.
+ A parameter type that refers to a type parameter is valid only if its index is less than `declaringTypeGenericParameterCount` or `methodGenericParameterCount`, whichever applies. A parameter type with type arguments is valid only if each type argument is itself a valid parameter type for the same counts, which can be an array or pointer type; this applies recursively to nested type arguments.
+ If the method returns `true`:
  * If both `DeclaringTypeParameterIndex` and `MethodTypeParameterIndex` are less than zero, then these values should be ignored, and `NamespaceQualifiedName`, `Identifier` and `Parameters` contain valid values.
  * If `DeclaringTypeParameterIndex` is greater than or equal to zero it corresponds to the type parameter index of the declaring type. It is less than `declaringTypeGenericParameterCount`, and `MethodTypeParameterIndex` is less than zero.
  * If `MethodTypeParameterIndex` is greater than or equal to zero it corresponds to the type parameter index of the method. It is less than `methodGenericParameterCount`, and `DeclaringTypeParameterIndex` is less than zero.
  * `DeclaringTypeParameterIndex` and `MethodTypeParameterIndex` are never greater than or equal to zero simultaneously.

Methods `ToParameterType` (the tuple version) and `TryParseParameterType` are inverses of each other in the following sense.

If `ToParameterType` returns a string for a tuple, `TryParseParameterType` called with that string and the `DeclaringTypeGenericParameterCount` and `MethodGenericParameterCount` values of the tuple returns `true`, and the `out` tuple matches the original one:
+ If `TypeParameterIndex` was less than zero, both indexes are less than zero, and `NamespaceQualifiedName`, `Identifier` and `Parameters` contain the original values, with the elements of `Parameters` in the same order.
+ Otherwise, the index that corresponds to the count greater than zero is equal to `TypeParameterIndex`, and the other index is less than zero.

Conversely, if `TryParseParameterType` returns `true` for a string and given values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, a tuple can be built from the parsed values so that `ToParameterType` returns the original string, as follows:
+ If both `DeclaringTypeParameterIndex` and `MethodTypeParameterIndex` are less than zero, the tuple can start with `-1`, the values of `declaringTypeGenericParameterCount` and `methodGenericParameterCount`, followed by values from `NamespaceQualifiedName`, `Identifier` and `Parameters`.
+ If `DeclaringTypeParameterIndex` is greater than or equal to zero, the tuple can start with its value, followed by the value of `declaringTypeGenericParameterCount`, followed by `0` and empty values for `NamespaceQualifiedName`, `Identifier` and `Parameters`.
+ If `MethodTypeParameterIndex` is greater than or equal to zero, the tuple can start with its value, followed by `0`, then the value of `methodGenericParameterCount`, and finally by empty values for `NamespaceQualifiedName`, `Identifier` and `Parameters`.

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

### Full Method Signature

Methods in this section are not used by the extensions, but are useful to create or parse a full method signature.

Given a `FullMethodName` object, the full method signature is a string, made from `Namespace`, followed by a dot, followed by `TypeName`, followed by a dot, followed by `Signature`.

`string ToFullMethodSignature(FullMethodName fullMethodName)` returns a full method signature from a `FullMethodName` object.

`fullMethodName` must not be `null`, otherwise the method throws `ArgumentNullException`.

`fullMethodName.IsValid` must return `true`, otherwise the method throws `ArgumentException`.

`bool TryParseFullMethodSignature(string fullMethodSignature, out FullMethodName fullMethodName)` gets a `FullMethodName` object from a full method signature.

`fullMethodSignature` must not be `null`, otherwise the method throws `ArgumentNullException`.

This method locates the last dot in `fullMethodSignature` before the first left parenthesis (if any, otherwise the last dot). If no such dot is found, the method returns `false`, otherwise it splits the string around that dot:
+ The left part is called the full type name.
+ The right part is called the method signature.

The method locates again the last dot in the full type name. If no dot is found, the method returns `false`, otherwise it splits the string around that dot:
+ The left part is called the namespace name. This string is checked with `TryParseNamespaceQualifiedName`. The method returns `false` if the check fails.
+ The right part is called the type name. This string is checked with `TryParseTypeName`. The method returns `false` if the check fails, otherwise the value in `GenericParameterCount` is reused below.

Then the method signature is checked with `TryParseMethodSignature` with the `declaringTypeGenericParameterCount` parameter set to the value of `GenericParameterCount` that was returned from `TryParseTypeName`. The method returns `false` if the check fails, otherwise it returns `true`.

When the method returns `true` the `FullMethodName` object is initialized as follows:
+ `Namespace` is set to the namespace name.
+ `TypeName` is set to the type name.
+ `Signature` is set to the method signature.

When the method returns `false` the `fullMethodName` parameter is initialized with all members set to the empty string.

Example: in ``System.Collections.Generic.List`1.Add(`0)`` the namespace name is `System.Collections.Generic`, the type name is ``List`1`` and the method signature is ``Add(`0)``. The value of `GenericParameterCount` returned by `TryParseTypeName` is 1.

Methods `ToFullMethodSignature` and `TryParseFullMethodSignature` are inverses of each other:
+ For a `FullMethodName` object whose `IsValid` is `true`, `TryParseFullMethodSignature` called on the result of `ToFullMethodSignature` returns `true` and an object with the same `Namespace`, `TypeName` and `Signature` values.
+ For a string for which `TryParseFullMethodSignature` returns `true`, `ToFullMethodSignature` called on the resulting object returns the original string.

### Nesting Depth Limit

Parameter types can be nested: a type argument is itself a parameter type, and can have its own type arguments, and the element type of an array or pointer type is itself a parameter type, which can have its own suffixes. Since a string can come from input that the caller does not control, such as a file provided by a user, the nesting depth accepted by the string format helper must be limited. This bounds the recursion depth needed to validate a string, whatever its content, and so prevents a stack overflow.

The nesting depth of a parameter type is defined as follows:
+ A parameter type without suffix that refers to a type parameter, or that has no type arguments, has a nesting depth of zero.
+ A parameter type without suffix that has type arguments has a nesting depth of one plus the greatest nesting depth of its type arguments.
+ An array or pointer type has a nesting depth of one plus the nesting depth of its element type. As a result, each suffix adds one level, whatever the rank of an array.

For example, `System.String` and `` `0 `` have a nesting depth of zero, `System.Collections.Generic.List{System.String}` and `System.Int32[0:,0:]` have a nesting depth of one, ``System.Collections.Generic.List{System.Collections.Generic.List{`0}}`` and `System.Int32*[]` have a nesting depth of two, and `System.Collections.Generic.List{System.Int32[]}[]` has a nesting depth of three.

`int MaxNestingDepth` is a static property of the `StringFormatHelper` class that returns the greatest nesting depth accepted. Its value is `64`. Clients can read this property but cannot change it.

A parameter type whose nesting depth is greater than `MaxNestingDepth` is not valid (a nesting depth equal to `MaxNestingDepth` is accepted), even though it follows the format described in the data model specification. As a consequence:
+ `TryParseParameterType`, `TryParseArrayParameterType` and `TryParsePointerParameterType` return `false` for such a parameter type.
+ `TryParseParameter` returns `false` for a parameter that contains such a parameter type. The at sign of a parameter passed by reference does not count as a nesting level.
+ `TryParseMethodSignature` and `TryParseFullMethodSignature` return `false` for a string that contains such a parameter type. The parentheses of a method signature do not count as a nesting level: the limit applies to each parameter separately.
+ `ToParameterType` and `ToMethodSignature` throw `ArgumentException` if one of the elements of `parameters` is or contains such a parameter type, as for any other invalid element. `ToParameter`, `ToArrayParameterType` and `ToPointerParameterType` throw `ArgumentException` if their parameter type argument is such a parameter type.
+ `ToParameterType`, `ToArrayParameterType` and `ToPointerParameterType` throw `ArgumentException` if the parameter type they would return is such a parameter type. This happens when one of the elements of `parameters`, or the element type, has a nesting depth equal to `MaxNestingDepth`: it is valid, but the result has one more level.
+ `ToFullMethodSignature` throws `ArgumentException` if the `Signature` member of `fullMethodName` contains such a parameter type, since `IsValid` returns `false`.
+ All extension properties and methods that validate a method signature consider it invalid.

Methods that build a string and methods that parse it remain inverses of each other, since they apply the same limit.

Note: `MaxNestingDepth` is a property and not a constant so that a future version of the extensions can change its value without requiring clients to be compiled again.

### Array Rank Limit

The data model does not limit the number of dimensions of a multidimensional array. The string format helper applies the same limit as .NET: the maximum rank is `32`. This value is a constant of the implementation, not exposed to clients.

An array type whose rank is greater than the maximum rank is not valid (a rank equal to the maximum rank is accepted), even though it follows the format described in the data model specification. As with the nesting depth limit, this applies wherever such an array type appears, including in a type argument or in the element type of another array or pointer type. As a consequence:
+ `TryParseParameterType`, `TryParseArrayParameterType`, `TryParsePointerParameterType` and `TryParseParameter` return `false` for a string that contains such an array type.
+ `TryParseMethodSignature` and `TryParseFullMethodSignature` return `false` for a string that contains such an array type.
+ `ToArrayParameterType` throws `ArgumentOutOfRangeException` if `rank` is greater than the maximum rank.
+ The methods whose name begins with `To` throw `ArgumentException` if one of their parameter type or parameter arguments contains such an array type, as for any other invalid argument.
+ All extension properties and methods that validate a method signature consider it invalid.

### Declaring Type Signature

`string ToDeclaringTypeSignature(string namespaceQualifiedName, string identifier, int genericParameterCount)` returns a declaring type signature from a namespace qualified name, an identifier and the number of type parameters it takes.
+ `namespaceQualifiedName` must be valid, otherwise the method throws `ArgumentException`.
+ `namespaceQualifiedName` and `identifier` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The identifier must be a valid identifier (validated using the `IsValidIdentifier` method), otherwise the method throws `ArgumentException`.
+ `genericParameterCount` must be greater than or equal to zero, otherwise the method throws `ArgumentOutOfRangeException`.
+ If `genericParameterCount` is zero, the declaring type signature does not include a number of type parameters.

`string ToDeclaringTypeSignature((string NamespaceQualifiedName, string Identifier, int GenericParameterCount) parts)` is a shortcut to the method above that returns the same result after deconstructing `parts`.

`bool TryParseDeclaringTypeSignature(string declaringTypeSignature, out (string NamespaceQualifiedName, string Identifier, int GenericParameterCount) parts)` gets a namespace qualified name, an identifier and a number of type parameters from a declaring type signature.
+ `declaringTypeSignature` must not be `null`, otherwise the method throws `ArgumentNullException`.
+ The method returns `false` if the string is not a valid declaring type signature, otherwise it returns `true` and fills `parts` with the parsed values.
+ `GenericParameterCount` is zero if the declaring type signature does not include a number of type parameters.

Note: `TryParseFullTypeName` accepts the same strings as `TryParseDeclaringTypeSignature` and performs the same validation. Only the returned values differ.

Methods `ToDeclaringTypeSignature` and `TryParseDeclaringTypeSignature` are inverses of each other. Calling both methods in sequence for a valid declaring type signature returns the original value.

## Identifier Helper

The identifier helper contains a method used to check that a string is a valid identifier. This method is in the `IdentifierHelper` static class, in the `CSharpV.Models` namespace.

The definition of a valid identifier can be found in the *Identifiers* section of the [data model specification][data-model-spec].

`bool IsValidIdentifier(string identifier)` returns `true` if the string is a valid identifier, otherwise it returns `false`. The method throws `ArgumentNullException` if `identifier` is `null`, and does not throw any other exception.

Caveat: the method uses the Unicode tables of the runtime it runs on, which are those of the data model specification when it runs on .NET 10.

All methods of the string format helper, including those whose name begins with `TryParse`, use `IsValidIdentifier` wherever a valid identifier is required.

[data-model-spec]: https://github.com/C-Sharp-V/DataModel/blob/master/Doc/DataModel-Specification.md
