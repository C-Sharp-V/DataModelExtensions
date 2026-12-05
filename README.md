# Data Model Extensions

[![Build status](https://ci.appveyor.com/api/projects/status/wlr7od6j470743o5?svg=true)](https://ci.appveyor.com/project/dlebansais/datamodelextensions)
[![codecov](https://codecov.io/gh/C-Sharp-V/DataModelExtensions/graph/badge.svg?token=LK4B1RKJUF)](https://codecov.io/gh/C-Sharp-V/DataModelExtensions)
[![CodeFactor](https://www.codefactor.io/repository/github/c-sharp-v/datamodelextensions/badge)](https://www.codefactor.io/repository/github/c-sharp-v/datamodelextensions)
[![NuGet](https://img.shields.io/nuget/v/C-Sharp-V.DataModelExtensions.svg)](https://www.nuget.org/packages/C-Sharp-V.DataModelExtensions)

The data model defines a set of classes that contain only properties. For some of these properties, only a subset of values is valid — for example, a string that can only be a qualified name. To help developers validate instances of these classes, such as checking that a string expected to contain a qualified name actually does, we define extensions containing the validation code.
