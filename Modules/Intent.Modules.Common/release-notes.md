### Version 3.11.12

> ⚠️ **NOTE**
>
> If your own modules call `TryGetValue` or `Remove` on a data file object, or set a value on one by name, they may now produce different output. Remove any work-around that relied on the reversed result.

- Fixed: `TryGetValue` and `Remove` on a data file object gave the opposite answer, so existing settings were reported missing and never removed, and adding a setting by name failed.

### Version 3.11.11

- New: Added the `Data Transfer Type` trait (`IDataTransferTypeModel`) for elements that can be the type of a DTO field, a Command or Query property or return, or an integration message property. It is narrower than `Service Argument`, so a designer that targets it does not also offer Domain entities.

### Version 3.11.10

- Fixed: `MarkdownFile.FromMarkdown` dropped front-matter values that span several lines. A block list such as `paths:` followed by `- "**/*.razor"` was written back as an empty `paths:`, an indented `key: value` under a nested map such as `metadata:` was lifted out to a top-level key, and the lines of a multi-line `description` were lost or turned into stray keys. Those lines now stay with their key, verbatim. One-line values render exactly as before.
- New: `IMarkdownFrontMatter.SetList(key, values)` writes a YAML block list, quoting an item only when YAML needs it (for example `"**/*.razor"`), and `IMarkdownFrontMatter.GetList(key)` reads a block or inline (`[a, b]`) list.
- Fixed: `IMarkdownSection.WithListItems` dropped every line of a wrapped list item after the first, turned a line opening with emphasis (`**Note** ...`) into a mangled bullet (`- *Note** ...`), and turned a `---` rule into `- --`. It now parses its text exactly as `FromMarkdown` parses a section: continuation lines stay with their item, and a line that is not part of an item is kept as its own block. A whitespace-only line, such as a raw string's closing indent, now ends the item and is dropped rather than rendered as a line of spaces.

### Version 3.11.9

- Fixed: `MarkdownFileParser` split a list item that wrapped onto a second line, re-emitting the rest of its sentence as a separate paragraph after a blank line; continuation lines now stay with their item, indented to its content column (so a parsed item's `Content` can now span several lines). A list indented as a whole (for example four spaces in under a paragraph) is now emitted as a list instead of being left indented, where Markdown read it as a code block.

### Version 3.11.8

- New: Added the `Service Argument` trait (`IServiceArgumentModel`) for elements that can be used as Service Operation parameter and return types.

### Version 3.11.7

- Fixed: A paragraph opening with emphasis — `**Note** that ...` or `*pointer* is ...` — was re-emitted by `MarkdownFileParser` as a mangled list item (`- *Note** that ...`), because its unordered-list pattern allowed zero whitespace between the bullet character and the text, so a leading `*` was consumed as a bullet marker.

### Version 3.11.6

- Improvement: Added ability to determine after template registration if a `MarkdownBaseTemplate` hash matches what's on disk or not.

### Version 3.11.5

- Fixed: Static content templates would fail when assigned to more than one output location.

### Version 3.11.4

- Improvement: Added `IntentTemplateBase.OnEmitOrPublished` overload which takes a delegate which returns whether the event was handled allowing emitted events to carry on propagating if desired.

### Version 3.11.3

- Fixed: Issue where has on markdown files without frontmatter was not calculated correctly.

### Version 3.11.2

- Improvement: Updated interoperability to the VisualStudio module to assist with migrations to get the correct .agents folder.

### Version 3.11.1

- Feature: Support for Markdown Builder Templates.
- Fixed: Empty arrays or objects in the JSON File Builder would be formatted incorrectly.
- Fixed: String values in the JSON File Builder wouldn't apply escaping of special characters.
- Fixed: Added interop for `Intent.VisualStudio.Projects` to ensure version `4.1.0` is installed (if required).

### Version 3.11.0

- Improvement: Support for AI Agents

### Version 3.10.0

- Feature: Added support for being able to import code changes from files into designers.

### Version 3.9.2

- Improvement: Now leverages `IFileSystem` to benefit from file access caching in the Software Factory.

### Version 3.9.1

- Improvement: Created `ExecutionLifeCycle` static for statically registering actions to be executed during Software Factory runs. Currently used to clear static cache between "hot SF" runs.
- Fixed: Execution order of file builder `OnBuild(...)` and `OnAfterBuild(...)` methods were not deterministic between different operating systems resulting in different generated output under certain circumstances.

### Version 3.9.0

- Feature: Added support for filtering template instances for registrations.
- Improvement: `UpdateTemplateFileConfig` virtual method added to `StaticContentTemplateRegistration` to allow updates or replacement of the `ITemplateFileConfig` to be used by the templates.
- Improvement: `RegisterTemplate` virtual method added to `StaticContentTemplateRegistration` to allow customization of template registration.

### Version 3.8.0

- Improvement: Added `[Invokable]` stereotype (trait) to this module.

### Version 3.7.8

- Improvement: Moved `[Allow Comment]` stereotype to this module.

### Version 3.7.7

- Improvement: Added support for JSON merging.
- Improvement: Added support for YAML merging.

### Version 3.7.6

- Improvement: Added `ToSanitized` method to remove special characters from a string

### Version 3.7.5

- Improvement: Added Software Factory Execution help topics.

### Version 3.7.4

- Improvement: Added `Element Extensions` to the targetable types for the core trait stereotypes.

### Version 3.7.3

- Improvement: Disabling Templates via the CanRun property during Software Factory Execution.

### Version 3.7.2

- Fixed: `DefaultOverrideBehaviour` lacked `IOutputTarget` context which provides access to application settings that can help better resolve what the override behaviour should be.
- Fixed: The YAML file builder would not correctly indent multiline string literal values when compiled on an operating system using `\n` for line endings, such as Linux.

### Version 3.7.1

- Improvement: Made `TryGetExistingFileContent` and `TryGetExistingFilePath` available on `IIntentTemplateBase`.

### Version 3.7.0

- Improvement: Update file builders used by template authors to be more consistent with other file builders and ensure that execution order is deterministic.

### Version 3.6.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 3.5.3

- Improvement: Added a `strict` option to `ToCamelCase`, when true the algorithm is in-line with `System.Text.Json` camel case algorithm.

### Version 3.5.2

- Improvement: Added overrideable `RelativeOutputPathPrefix` to `StaticContentTemplateRegistration`. This can be used to add a prefix to the relative output path of all the files for the template.

### Version 3.5.1

- Fixed: The Software Factory would crash when trying to access a stereotype property whose package hadn't been added as a reference.

### Version 3.5.0

- New Feature: Support for binary based templates, including `File Template` and `Static Content Template` being enhanced to support binary files.

### Version 3.4.4

- Fixed: Changed the default behaviour or Singularize and Pularize methods to not assume the current state of the word.

### Version 3.4.3

- Offers a useful extension method overload for finding templates: `IEnumerable<TTemplate> FindTemplateInstances<TTemplate>(this ISoftwareFactoryExecutionContext executionContext, string templateIdOrRole)`

### Version 3.4.2

- Fixed: The execution order of template `AfterTemplateRegistration` and `BeforeTemplateExecution` methods could vary between different operating systems resulting in event based generation having a different order on different operating systems.
- Fixed: `AfterTemplateRegistration` and `BeforeTemplateExecution` were being called for templates even if their `CanRunTemplate()` was returning `false`.

### Version 3.4.1

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 3.4.0

- Supports searching for Stereotypes by Definition Id

### Version 3.3.21

- Fixed: An exception would occur when a TypeScript template would try resolve a collection type.

### Version 3.3.20

- Fixed: When `ClassTypeSource.Create()` was used without `WithNullableFormatter()` and/or `WithCollectionFormatter()` also being called, no default implementations would be applied.

### Version 3.3.19

- It is now possible to control OverwriteBehaviour for Static Content Template Files.

### Version 3.3.18

The following extension methods now use the Humanizer library's implementation and will also now remove any `-` characters present:

- `.ToDotCase()`
- `.ToKebabCase()` (does not remove `-` characters)
- `.ToSnakeCase()`

### Version 3.3.17

- Fixed: The GetTypeName system would discused generic type arguments for some languages.

### Version 3.3.16

- Fixed: `ToSnakeCase()`, `ToKebabCase()`, and `ToDotCase()` extension methods would put a separator before numeric characters.

### Version 3.3.15

- Extended the `IIntentTemplate` interface with `AddTypeSource`, `TryGetTypeName`, `GetTemplate` and `TryGetTemplate` methods.

### Version 3.3.14

- The `ToPluralName()` extension method's implementation now simply calls the `Pluralize(...)` method which has more robust logic and `ToPluralName()` has been marked as obsolete.

### Version 3.3.13

- Fixed: `ToSnakeCase()`, `ToKebabCase()`, and `ToDotCase()` extension methods did not respect special characters.

### Version 3.3.12

- Added `OfType<TTemplate>` `TemplateDependency` which can be used to find all templates of the provided `TTemplate` type.
