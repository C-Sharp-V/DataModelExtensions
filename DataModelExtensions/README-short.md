# Data Model Extensions

The data model defines a set of classes that only contain properties. For some of them, only a subset of values is valid -- for example a string that can only be a qualified name. To help developers validate instances of these classes, such as checking that a string expected to contain a qualified name actually does, we define extensions containing the validation code.
