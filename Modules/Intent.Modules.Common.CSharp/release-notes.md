### Version 3.11.2

- Fixed: A `C#` stereotype whose `Namespace` was typed with a trailing semicolon (for example `My.Namespace;`) or pasted as a whole using directive (`using My.Namespace;`) generated `using My.Namespace;;`, which left a stray `;` line below the `IntentTemplate` assembly attribute, and a later Software Factory run on an edited file failed with "migrating a file to/from using top-level statements is unsupported". The stereotype's `Namespace` is now cleaned up (surrounding whitespace, trailing semicolons and a leading `using` removed) wherever it is read: when resolving a type that uses the stereotype, when registering known types, and in `GetNamespace`. Files already generated with the stray `;` line are not repaired by the Software Factory, so remove that line from them by hand.
- Improvement: The Software Factory now logs a warning naming the element whose `C#` stereotype `Namespace` needed that clean-up, or is not a valid C# namespace at all (for example `My Types` or `My-Company.Types`), so bad input is found and fixed in the model before a change in generated output makes it break. The warning does not change what is generated.

### Version 3.11.1

- Improvement: Removed the `csharp-guidelines` AI instruction. It only told coding agents not to add `using` directives that implicit or global usings already cover, which current agents handle without being told, and it took up context in every session. On the next Software Factory run, applications no longer get `.agents/instructions/csharp-guidelines.md` or its copy in each agent harness's rules folder. Upgrading also removes the template's leftover `Template Output` elements from the `Codebase Structure` and `Folder Structure` designers.

### Version 3.11.0

- Improvement: `GetNamespace` now honours a `C#` stereotype's `Namespace` property on the template's model: when it is non-blank it is used as the template's namespace in place of the OutputTarget location and parent folders (and any `additionalFolders` are ignored), so the declared namespace matches the one references to that element resolve to.
- Improvement: .NET 11 (`net11.0`) projects now use C# language version `15.0` by default, and the `latest` / `preview` language versions now mean `14.0` / `15.0`.

### Version 3.10.13

- Fixed: Items added to a `CSharpCollectionExpression` and statements added to a switch case had no `Parent`, so `Remove`, `Replace`, `InsertAbove`, `InsertBelow` and `AddInvocation` on them threw or silently did nothing. An item replaced through `AddInvocation` is emitted without a semicolon.

### Version 3.10.12

- Improvement: `CSharpClass` (including records), `CSharpInterface` and `CSharpEnum` now have a `WithoutAccessModifier()` method which emits the type with no access modifier (e.g. `class ABC` rather than `public class ABC`); types remain `public` by default.
- Fixed: `Required()` on `CSharpProperty` and `CSharpField` emitted the `required` modifier even for projects whose C# language version is below 11 (e.g. the `net6.0` default of C# 10), producing code that would not compile; the modifier is now omitted for those projects.
- Fixed: Class method modifiers replaced one another, so valid combinations such as `abstract override`, `new virtual` and `static new` could not be generated, `Abstract()` followed by another modifier left the method without a body, and `partial` with `static` or `override` rendered in an order that does not compile. Compatible modifiers now combine (conflicting ones still replace each other), and the new `Sealed()` method emits `sealed override`.

### Version 3.10.11

- New Feature: `AddImplicitUsing` extension method (plus a `CSharpTemplateBase` convenience method) lets templates register a namespace as implicit for a project, so the Roslyn weaver treats matching `using` directives as redundant.
- Fixed: The `AI.Context.Instructions` static content (C# AI coding-agent guidelines) was misplaced under `resources/AIInstructions` instead of `content/AIInstructions`, so a placeholder `readme.txt` was being output to consuming applications' `.agents/instructions` folder instead of the intended `csharp-guidelines.md` guidance.
- Fixed: Capturing a manual expression against a mapping target whose type is constructed (e.g. a nullable Value Object) had no effect - the expression was discarded and the type was constructed from its constructor instead (`new Money(net: default, vat: default)`). `ConstructorMapping` now honours a terminal mapped end (one which is not a one-to-one source path and which has no child mappings) and renders the captured expression verbatim.
- Fixed: A mapped end with a manually captured expression has no source element, and the resulting null `SourcePath` caused `ArgumentNullException: Value cannot be null. (Parameter 'source')` during code generation.

### Version 3.10.10

- Improvement: Added `public static bool HasSdk(this ICSharpProject csharpProject, string sdk)` and similar extension methods which can be used to determine the SDK selected in the Codebase Structure designer for a C# project.
- Improvement: `CSharpLocalMethod` (local functions, e.g. those added with `AddLocalMethod` in top-level statements) now supports attributes through `AddAttribute` and an `Attributes` collection.

### Version 3.10.9

- Improvement: Overloaded constructor for `RazorFileConfig` added, allowing for the `CodeGenType` to be set.
- Improvement: Fixed issue around unspecified language versions causing `NullReferenceException`.

### Version 3.10.8

- Improvement: Fully qualified names used when generating constructor mappings to avoid Namespace/class conflicts.

### Version 3.10.7

- Improvement: Updated script to cater for possible null stereotype property value
- Fixed: `CSharpTypeResolver` incorrectly split generic type names (e.g. `PagedResultDTO<Namespace.Type>`) when resolving the `C#` stereotype "Type" property, causing malformed `using` directives to be generated.

### Version 3.10.6

- Fixed: Fixed bug on constructor mappings where the type reference wasn't compared on its element but on itself.

### Version 3.10.5

- Improvement: Extended VisualStudioProjectTypeIds with SdkSqlProject.
- Improvement: Added helper method to format default values to valid C# code for a given type.

### Version 3.10.4

- Fixed: Having a `CSharpProperty` have a `Setter` set to `Public` will no longer emit the `public` keyword as it would result in invalid C#. Instead, the accessor / modifier will be removed when you invoke `Public()`.

### Version 3.10.3

- Fixed: `CSharpClassWrapper` had `ICSharpClass.Public() => wrapped.Protected()` but is now fixed to be `ICSharpClass.Public() => wrapped.Public()`.

### Version 3.10.2

- Fixed: Mapping system not correctly handling Queries which return a collection and have more than one parameters.

### Version 3.10.1

- Improvement: Mappings with missing target elements will have a better looking exception.
- Fixed: Mapping system not correctly handling primary keys when working with inheritance.

### Version 3.10.0

- Feature: Added support for templates to be able to accept changes manually applied to the codebase to be "reverse engineered" into Intent Architect designers.

### Version 3.9.13

- Fixed: The CSharpFileBuilder would include an extraneous leading empty in Dictionary initialization blocks.

### Version 3.9.12

- Fixed: Type parsing for type resolution did not support named Typles.

### Version 3.9.11

- Improvement: Added support for nested Enum types in Classes and Records in the C# File Builder.
- Improvement: CSharpEnum now has its own Interface and has the Literals exposed as a collection for manipulation.

### Version 3.9.10

- Improvement: Updated module documentation to use centralized documentation site.
- Internal Improvement: Preparing for future support for result pattern in mapping system.

### Version 3.9.9

- Improvement: Added `AddMethod` to `ICSharpClass` which allows method name as string specification. 

### Version 3.9.8

- Improvement: `internal`, `private`, `protected`, `protected internal` and `public` access modifiers are now consistently available for use in C# builders.

### Version 3.9.7

- Improvement: Improved performance when running in a hot software factory.

### Version 3.9.6

- Improvement: Added `Partial` to `CSharpClassMethod`.
- Improvement: Added `AddNestedRecord` to `CSharpClass`.
- Improvement: Clears InteractionStrategy cache between "Hot" Software Factory restarts.
- Improvement: Added `Blank line between Members` setting to allow for "always" adding a blank line between members.
- Improvement: Elements in the `Domain` and `Services` designers will be scanned for the presence of `C#` stereotypes and add known C# types for purposes of disambiguation.

### Version 3.9.5

- Improvement: Added `StaticMethodInvocationMapping` and support for "Static Constructors" in the `ObjectInitializationMapping`.
- Improvement: Add properties for command line arguments, executable path, and working directory in LaunchProfileRegistrationRequest.

### Version 3.9.4

- Improvement: Allow for `INugetPackages` to be resolved with `IApplicationSettingsProvider` instances being injected as dependencies.
- Improvement: When a .NET project is set to use .NET 10 projects will now use C# language version `14.0` by default.

### Version 3.9.3

- Fixed: Value Object update mappings generating incorrect code when collections are nested two or more levels deep.
- Fixed: Trailing whitespace would appear for RazorCodeDirectives being generated.

### Version 3.9.2

- Improvement: Added support for cursor based pagination.
- Improvement: Added AddProperty with string name to ICSharpClass Interface.
- Improvement: Multiple calls of `AddOptionalCancellationTokenParameter` on the same method will now be automatically de-duplicated.

### Version 3.9.1

- Improvement: Added additional check when performing mapping type-lookups.
- Improvement: Added support for Razor `attribute` directive.
- Improvement: Added overloads with `int priority` parameter to `MappingManagerBase.AddMappingResolver` and `InteractionStrategyProvider.Register` methods.

### Version 3.9.0

- New Feature: Added support for interaction strategies and extension methods to the `ICSharpMethodDeclaration` for ease of use.

### Version 3.8.16

- Improvement: Exposed `NonNullableValueTypes` as public to be used by other modules

### Version 3.8.15

- Improvement: Added `CSharpFile.WithLeadingTrivia` method for adding leading trivia (such as comments or pragmas) to the top of files.
- Improvement: Added stereotype descriptions in preperation for Intent Architect 4.5. 
- Fixed: `CSharpConstructorCall` incorrectly making things like `null`, `true`, `false`, verbatim identifiers (`@null`).

### Version 3.8.14

- Improvement: Added `Public()` to CSharpClassMethod.
- Fixed: `CSharpTemplateBase.UseType(...)` would not add usings for generic type arguments.

### Version 3.8.13

- Improvement: When performing updates on `collections` of entities without a primary key, the default behavior will be to replace the existing list with the one supplied.

### Version 3.8.12

- Improvement: Better handling of `nullable` child entities when generating *create* and *update* handlers
- Improvement: `WithoutMethodModifier` added to CSharpClassMethod to remvoe any method modifiers (e.g. `new`, `override`, `static`, `abstract`)
- Improvement: `Lhs` and `Rhs` values of `CSharpObjectInitStatement` can now be read and modified.
- Fixed: `NormalizeNamespace` has been fixed to ensure that it parses C# types correctly.
- Fixed: Advanced mapping issue across aggregates.

### Version 3.8.11

- Improvement: Added support for `Domain` and `Services` naming conventions for `Entities`, `Attributes` and `Operations`.
- Fixed: `ObjectUpdateMapping` would crash in the event where `Children` mappings were `null`.

### Version 3.8.10

- Improvement: Introduced `ExposeProgramClass()` to `IAppStartupFile` to allow for referencing the Program class under certain circumstances such as in WebApplicationFactories.
- Improvement: Added `ToListMapping` to cater for `Enum Collection` to `Enum Collection` mapping (but can be used more generally if required)
- Improvement: Added type check extension methods for types defined in this module.
- Improvement: It is now possible to specify whether a `.csproj` item type was implicitly added, allowing item types to have an `Include` action without a `Remove` action having to also be generated.
- Fixed: Calling `UseType` with qualified generic argument will no longer add incorrect `usings`.
- Fixed: `Collection of objects mapping` now takes into account the entity's actual primary key when doing the lookup.
- Fixed: Adding a `CSharpObjectInitializerBlock` to a `CSharpObjectInitStatement` would put not put opening curly brace on a new line.

### Version 3.8.9

- Fixed: Fixed an issue where duplicate object update mappings were being created on a single handler.

### Version 3.8.8

- Fixed: Fixed a "Null-Reference" issue around unmapped children on nullable parents.
- Fixed: Fixed a Mapping issue around nullable parents not have null checks when there are mapping in descendants but in it's immediate children.
- Fixed: `WithSemicolon()` function not working on `CSharpInvocationStatement`.

### Version 3.8.7

- Improvement: API added for controlling Razor Weaving configuration, in particular for registering element and attribute names for syntax node matching behaviour. For more information refer to the [documentation](https://docs.intentarchitect.com/articles/application-development/code-management/code-management-razor/code-management-razor.html#component-specific-attribute-matching-configuration).
- Fixed: Path Replacement logic in `GetParsedExpressionMap` didn't take `nulls` into account (especially since they can respond with `null` values).
- Fixed: Some methods didn't handle null return cases.

### Version 3.8.6

- Improvement: Changed the `.ConcatCode(...)` extension method from `internal` to `public`.
- Fixed: Mappings not discovering and resolving their C# references in certain circumstances.
- Fixed: NuGet package dependencies would not get detected from templates which did not implement `ICSharpTemplate`, now any template implementing `ITemplate` will work again.
- Fixed: Namespace normalization would not add a `global::` prefix to resolved types when their first namespace part was the same as a non-first namespace part of the local namespace.

### Version 3.8.5

- Improvement: Added `AddNullForgivingConstructor` method to `CSharpClass`. This method will create a parameterless constructor, which sets all relevent qualifying properties on the class to `null!`
- Improvement: Added ability to specify a `constructor` as `internal`
- Improvement: NuGet Package modeling `Get latesat from NuGet` better understand implied dependencies, fall back to pre-releases and Any .net Framework when not specified in the package.
- Fixed: `PrivateConstant` method on a field would add the const as public.
- Fixed: When a .NET project was set to use .NET 9 the software factory would show the following warning: `Assuming language version "13.0" for project "<Name>" targeting "net9.0"`. .NET 9 projects will now use language version `13.0`.

### Version 3.8.4

- Fixed: Mappings not discovering and resolving their C# references in certain circumstances.
- Fixed: `PrivateConstant` method on a field now correctly adds the `const` as `private` instead of public.

### Version 3.8.3

- Improvement: Disabling Templates via the CanRun property during Software Factory Execution.
- Improvement: Added C# style settings allowing for the configuration of the style of generated code
- Improvement: Elements in a C# file (where applicable) will be ordered by access level according to best practices. 
- Improvement: Certain in a C# file, with the same name (e.g. methods), will also be grouped together
- Improvement: Added WithInstantiation method to CSharpProperty and CSharpField, with LangVersion aware collection support
- Improvement: Ability for template extenders to unregister `using`s and NuGet package requests.
- Fixed: Advanced Mapping not correctly resolving source properties when dealing with child collections.
 

### Version 3.8.2

- Improvement: Added support for mapping of inherited DTO fields
- Improvement: Added `RemoveUsing` and `RemoveNugetDependency` for Extensions to make these kind of changes
- Fixed: Required type disambiguation would not occur when the conflicting type was in the current full namespace.
- Fixed: Return types of IAsyncEnumerable are now not automatically wrapped in Task/ValueTask when method is marked as async
- Fixed: Constructor Mappings not using `Select(...).ToList()` pattern for collections.

### Version 3.8.1

- Fixed: Global usings were not properly considered when considering required type disambiguations.

### Version 3.8.0

- Improvement: Added support for Razor file code management.
- Improvement: Added `CSharpCollectionExpression` to the C# File Builder which can be used to generate C# [collection expressions](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions).
- Fixed: Nullable aware assignments of instantiated objects via mapping systems not resolving replacements correctly, leading to uncompilable code.
- Fixed: Mapping system unable to find constructor when multiple partial C# files are in play.

### Version 3.7.6

- Improvement: `TryGetMaxNetAppVersion` and `GetMaxNetAppVersion` support `.NetStandard2.*` versions.
- Improvement: Added support for NuGet package dependency modeling.

### Version 3.7.5

- Fixed: Indentation issue with `CSharpInvocationStatements` through its arguments when attempting to chain them together.  

### Version 3.7.4

- Fixed: NuGet packages registration assembly scan caused SF crashes on some machines. 

### Version 3.7.3

- Improvement: Upgrades NuGet package systems including modeling.
- Fixed: Invoking `AddNugetDependency()` so that there are nuget packages with the same name but different versions will no longer get filtered so that the VS Module can use that to determine which one has the highest version number when installing Package References.

### Version 3.7.2

- Improvement: Added Attribute support for Class Constructor parameters.
- Improvement: `CSharpInvocationStatement` can now be used to chain method calls similarly to what `CSharpMethodChainStatement` did.

> ⚠️ NOTE
> 
> `CSharpMethodChainStatement` and `AddMethodChainStatement()` is made obsolete. Please make use of `CSharpInvocationStatement` and `AddInvocation()` instead. 

### Version 3.7.1

- Improvement: Support for `ValueTask` as a `CSharpType` on Methods.

### Version 3.7.0

- New Feature: `CSharpType` to represent a C# Type that can be more easily mutated and reliably inspected for the type it is. It has a parser to convert `string` into a `CSharpType`.
- New Feature: `CSharpVariableDeclaration` and `CSharpDeclarationExpression` to represent variable declarations in C# like `var myVar` and `var (prop1, prop2, prop3)`.
- Improvement: `CSharpClass`, `CSharpClassMethod`, `CSharpInterface` and `CSharpInterfaceMethod` are able to accomodate return types in the form of `CSharpType`.

### Version 3.6.4

- Fixed: Generated namespaces would `Pascal Case` application names, it now uses the casing as is.
- Fixed: `CSharpMethod` and `CSharpInterfaceMethod`  return types starting with the letters `Task` generated incorrect code under certain circumstances.

### Version 3.6.3

- New Feature: Classes and Records can now define `Primary Constructors`.
- Improvement: Convenient `IncludesXmlDocComments` method to insert `/// <inheritdoc cref="" />` comments.
- Improvement: Exposed `Member` as public in `CSharpAccessMemberStatement` class.
- Fixed: CRUD Mapping issue around constructors with ValueObjects as parameters.

### Version 3.6.2

- Fixed: XML Comment on parameter had too many `>` characters, i.e. `// <param name="param">>Test Parameter</param>`.

### Version 3.6.1

- Improvement: Under certain scenarios, the software factory would crash with certain model names, a set of these has been addressed. 

### Version 3.6.0

> ⚠️ NOTE
> 
> Prior to this version of the module, any data in Intent Architect designers referencing the date 
> type would generate `System.DateTime` in C# code, but going forward they will instead generate 
> `System.DateOnly`. To avoid causing code compilation issues and possible bugs, on upgrading 
> this module it will change all designer references using `date` to instead use `datetime`. 
> Should you wish to maintain date uses in your designers, you can simply roll-back the changes that 
> get made to the `.xml` files in your source code management software (e.g. Git). Please don't 
> hesitate to reach out to our [Support](https://github.com/IntentArchitect/Support) should you 
> have any comments or questions.

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.
- Improvement: Added Events for requesting Adding Properties to CSProj files and secrets to UserSecrets.
- Improvement: `date` types will now translate into `System.DateOnly` .NET types and no longer to `System.DateTime`.

### Version 3.5.6

- Fixed: Advanced mappings not generating compiling in certain scenarios.

### Version 3.5.5

- Improvement: Aligned VS Solution Project Type Ids to the new project system ids (https://github.com/dotnet/project-system/blob/main/docs/opening-with-new-project-system.md).
- Improvement: New `AddKnownType(string fullyQualifiedTypeName)` method added to `CSharpTemplateBase` which can be used to disambiguate type references in cases where multiple using directive namespaces have types with the same.
- Improvement: For the advanced mapping system, `ConstructorMapping` now has better handling of un-mapped constructor parameters, similarly for `MethodInvocationMapping`.
- Improvement: `AddNestedInterface` added to `CSharpClass`.
- Improvement: `ObjectInitializationMapping` is now able to also detect `ctors` from File Builder Templates when no `ctor` mappings are present.
- Improvement: `ObjectInitializationMapping` updated to help facilitate inheritance mappings found through Element Type Reference.
- Improvement: Overload added to `AddOptionalCancellationTokenParameter` to allow specifying name of the parameter.
- Fixed: When using `.Async()` in the C# File Builder on a nested class, a null reference exception would be thrown.

### Version 3.5.4

- Improvement: Added `WithParamsParameterModifier()` method to `CSharpParameter`.

### Version 3.5.3

- Improvement: Added support for protected fields.

### Version 3.5.2

- Fixed: Indentation would always get lost when using `.AddStatements(...)` with a single string to add multiline statements.
- Fixed: Ordering of access modifiers would be incorrect for fields which were `static readonly`.
- Fixed: Ordering of CSharpFile build actions could vary by operating system, additionally, processing of build actions were only ordered within a particular template rather than holistically across all templates.

### Version 3.5.1

- Improvement: Added support for `Value Object` collection mapping.

### Version 3.5.0

- Improvement: `IHasCSharpStatements`'s `FindStatement` method now returns the child statement match (the more specific match) rather than parent match if there are multiple matches.
- Improvement: CreateOrUpdate methods now support domain interfaces.

### Version 3.4.1

- Fixed: Before and After Template Execution phases of the Software Factory would be very slow for large applications.

### Version 3.4.0

- Added: Advanced Mapping support with the `CSharpClassMappingManager`
- Added: `CSharpAssignmentStatement` which takes in a left-hand and right-hand set of statements for standard variable and property assignements.
- Added: `IHasCSharpName GetReferenceForModel(...)` on `CSharpFile` to support resolving reference names for methods, properties and parameters.
- Added: `AddTopLevelStatements` on `CSharpFile` for support of [top-level statements](https://learn.microsoft.com/dotnet/csharp/fundamentals/program-structure/top-level-statements).
- Added: Abstractions for working with `Program.cs` and `Startup.cs` files in a way where you don't have to be aware of whether or not _top-level statements_ and/or _use minimal hosting model_ have been selected.
- Improvement: `CSharpFile` and `CSharpFileConfig` now have `IntentTagMode(Ex/Im)plicit()` methods which can be used by templates to individually override the application's default Tag Mode for themselves. Requires at least  version 4.4.0 of the `Intent.OutputManager.RoslynWeaver` module for this option to be respected.
- Fixed: Necessary type disambiguation would not occur when one of the current class's namespace parts contained a type with the same name as the type being resolved.
- Fixed: When a .NET project was set to use .NET 8 the software factory would show the following warning: `Assuming language version "11.0" for project "<Name>" targeting "net8.0"`. .NET 8 projects will now use language version `12.0`.

### Version 3.3.44

- Improvement: Added support changing `ReturnType` on class and interface methods using `WithReturnType`.
- Improvement: Added `InsertParameter` method to method builders.

### Version 3.3.43

- Improvement: Added support for `await` on `foreach` statements.
- Improvement: Added support for `required` on `Field`s and `Property`s statements.

### Version 3.3.42

- Improvement: Added CSharpWhileStatement for adding `while(true) { }` statements.
- Improvement: It is now possible specify `when` expressions on `CSharpCatchBlock`s.
- Improvement: Introduced `DefaultIntentManaged` and `IntentTagMode` attributes for File Builder.
- Improvement: CSharpParameter now has ability to store metadata.
- Improvement: CSharpConstructorParameter will propagate metadata to created fields and properties.

### Version 3.3.41

- Improvement: Added Blazor WebAssembly configuration options for `launchsettings.json`.
- Improvement: CSharpConstructorParameter now has ability to store metadata.
- Fixed: Adding statements on a constructor will assign the parent on the element receiving those statements.

### Version 3.3.40

- Added: Description Stereotype for usage with Enum literals
- Added: Support for Parameter Modifiers (out, ref, [in])
- Added: Enum support for File Builder added.

### Version 3.3.39

- Added: `RemoveNugetPackageEvent` to support removal of deprecated and or unused Nuget packages.
- Added: Added support for XMLDocComments on `Method` and `Constructor` `Parameter`s.
- Added: `ProtectedSetter` added to `CSharpProperty`.
- Added: `IsExplicitImplementationFor(string @interface)` added to `CSharpMethod` for being able to make a method explicitly implement an interface's method.
- Added: It is now possible to specify that `CSharpStatementBlock`s and derived types are *not* `SeparatedFromPrevious` by using the the `.SeparatedFromPrevious(false)` method.
- Added: `CSharpClass`'s `WithBaseType` and `ExtendsClass` methods now have overloads which can take an `IEnumerable<string> genericTypeParameters`.
- Added: `InfrastructureRegisteredEvent` which is used to register Infrastructure components for Health checks (for example).

### Version 3.3.38

- Fixed: `IntroduceProperty` wasn't handling C# reserved words correctly.

### Version 3.3.37

- Update: It is now possible to specify `static` modifiers for interface methods for the `CSharpFile` builder.
- Update: It is now possible to declare default implementations for interface methods for the `CSharpFile` builder.
- Update: It is now possible to specify `static` modifiers for Class Fields.
- Fix: Namespace resolution wasn't taking the current template namespace into account, occasionally resulting in ambiguous type references in code.
- Fixed: `CSharpFile`'s `StartBuild()`, `CompleteBuild()` and `AfterBuild()` were being called for templates even if their `CanRunTemplate()` was returning `false`.

### Version 3.3.36

- Update: Added the following methods to `CSharpTemplateBase<T>` for determining nullable reference type statuses for an `ITypeReference`:
  - `public bool IsNonNullableReferenceType(ITypeReference typeReference, bool forceNullableEnabled = false)`
  - `public bool IsNullableReferenceType(ITypeReference typeReference, bool forceNullableEnabled = false)`
  - `IsReferenceTypeWithNullability(ITypeReference typeReference, bool isNullable, bool forceNullableEnabled = false)`

  For all these methods they will normally only return `true` if their template's _Template Output_ has been placed in a C# project with _Nullable_ enabled, but this can be skipped by setting `forceNullableEnabled` to `true`.

### Version 3.3.35

- Update: `CSharpConstructor` now supports `IHasCSharpStatements`.
- Update: CSharpClassMethod can now have an expression body to output the form: `public DateTime GetTime() => DateTime.Now;`.
- Update: CSharpLambdaBlock can now have a single line expression as well for cases like: `services.AddScoped<IUnitOfWork>(provider => provider.GetService<ApplicationDbContext>());`.
- Update: Statement block types will now format multi-line expressions so that for example `if()` expressions look better when the expression inside it spans multiple lines.
- New: Added `CSharpFinallyBlock` to complement the `CSharpCatchBlock`.

### Version 3.3.34

- Update: `.Async()` on Class Methods now checks if return type is of type `Task` and adds it if not specified.
- Fixed: Comments for interfaces themselves would not be generated.
- New: Support for .Net known type to improve `Type` name normalization, currently supports `System.Attribute`, `System.Action`.
- Fixed: `Type` name normalization system was unaware of `CSharpFileBuilder` using clauses.
- Fixed: `Type` name normalization wasn't disambiguating `Type` names and `Namespaces` under certain conditions.
- Fixed: Under certain circumstances `CSharpFileBuilder`'s setters and getters would generate the requested access modifiers.
- Added: `TryAddXmlDocComments` extension method to `CSharpDeclaration`s.

### Version 3.3.33

- Update: `CSharpFileBuilder` now has a `TypeDeclarations` which is a collection of Record and Classes in the file. This change allows templates to treat Records or classes in a unified manner.
- Update: `CSharpField` now has a `WithAssignment` method.

### Version 3.3.32

- Update: `CSharpFileBuilder` will now automatically ensure that parameter names for methods and constructors become prefixed with '@' when they would otherwise be a C# language reserved word. This was most commonly an issue when `event` was used for parameter name in an Intent designer.

### Version 3.3.31

- Changed: on `LaunchProfileRegistrationRequest` class, changed `UseSsl` to default to `true`, inline with `launchSettings.json` defaults.
- Added `CSharpObjectInitKeyValueStatement` and object initialization support to builder for easier instantiation of Dictionaries.

### Version 3.3.29

- Update: Now possible to construct `record`s with the `CSharpFileBuilder`. 

### Version 3.3.28

- Update: Class Constructor can be static.
- Update: Class Properties can be static.
- Update: Constructor parameter can have default value.
- Update: Method chain statement builder can now omit semi-colons.
- Update: Free Code Blocks now supported on Interfaces and Classes for cases where only freetext needs to be added a Class / Interface.
- Update: Added `TimeSpan` and `Dictionary<TKey, TValue>` types and made the `Intent.Common.CSharp` package be automatically referenced in all designers.
- Fixed: Methods with abstract keyword and without statements will not output method body.
- Fixed: ` : this()` constructor call didn't show when telling the Constructor to `CallsThis()` without arguments.

### Version 3.3.27

- New: Added Generic Type Constraint support.

### Version 3.3.26

- New statement classes added:
  - CSharpLambdaBlock
  - CSharpObjectInitializerBlock
  - CSharpMethodChainStatement
- Updated Builders for Classes, Interfaces and Methods to accept Generic parameters.

### Version 3.3.23

- Added `.AsEmbeddedResource(...) extension method which will make the file item in the .csproj an Embedded Resource. See https://docs.intentarchitect.com/articles/module-building/templates/how-to-control-file-properties-in-cs-projects/how-to-control-file-properties-in-cs-projects.html for further information.
- The `GetNamespace(this IOutputTarget target)` extension method is now cognisant of the `Root Namespace` value set for a project in the Visual Studio designer.

### Version 3.3.20

- Removed `GetKnownTypesByNamespace is being called before Template Registration has been completed. Ensure that methods like GetTypeName and UseType are not being used in template constructors.` warning.

### Version 3.3.19

- `UseType` and `GetTypeName` can now disambiguate types by additional qualification when it identifies that a type with a matching name exists for more than one namespace which is present in a file's using directives. This can only be done for types which are generated by templates.
- Improved the logic of the `CSharpResolvedTypeInfo.Create` method.

### Version 3.3.18

- Fixed: Non-first generic type parameters were not being normalized. For example `Dictionary<System.String, System.String>` should have been normalized to `Dictionary<String, String>` but was incorrectly normalized to `Dictionary<String, System.String>`.

### Version 3.3.17

 - Builder pattern for templating C# files (see type `Intent.Modules.Common.CSharp.Builder.CSharpFile`). 
	Note that this is an experimental templating pattern and, if used, one should expect changes to the API in future releases.
	An example of this templating approach can be found in the `Intent.Modules.ValueObjects` module in the `Intent.Modules.NET` open-source repository.