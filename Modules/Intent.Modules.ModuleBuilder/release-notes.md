### Version 3.22.0

- Fixed: A newly scaffolded module failed to restore with `NU1605` ("Detected package downgrade") as soon as it used a designer module's API package, because Module Builder wrote old package versions (`Intent.Modules.Common` 3.7.2, `Intent.SoftwareFactory.SDK` 3.7.0) that current designer packages depend on at higher versions. It now writes `Intent.Modules.Common` 3.11.11, `Intent.SoftwareFactory.SDK` 3.14.0, `Intent.Persistence.SDK` 1.0.3, `Intent.Modules.Common.Types` 4.2.0 and `Intent.Packager` 3.6.2.
- Improvement: The generated `.imodspec` now depends on `Intent.Common` 3.11.11 and `Intent.Common.Types` 4.2.0, and a new module's `supportedClientVersions` starts at `5.1.0-a` (was `4.1.0-beta.21`). Intent Architect 5.1.0 or later is needed to install a module scaffolded by this version, because `Intent.SoftwareFactory.SDK` 3.14.0 needs 5.0.0 and `Intent.Common.Types` 4.2.0 needs 5.1.0.
- Improvement: The next Software Factory run of an existing module raises its package references and `Intent.Common` / `Intent.Common.Types` dependencies to these versions if they are lower (Module Builder only ever raises them). Raising `Intent.SoftwareFactory.SDK` to 3.14.0 needs a `supportedClientVersions` minimum of at least `5.0.0`. A module whose range starts lower (for example `[4.5.18-a,`) and that is not lifted by Module Builder's own range upgrade will fail the following run with an error naming the SDK version and the Intent Architect version it needs; raise the minimum in the `.imodspec` (or pin the SDK reference back, if the module must keep supporting older clients) and run again.
- Improvement: Modules now declare `7.0.0-a` as the maximum supported client version, for Intent Architect 6. New modules start with it, and the next Software Factory run of an existing module raises a maximum of `5.0.0`, `5.0.0-a`, `6.0.0` or `6.0.0-a`. A module which does not work on a newer version needs a different maximum, such as `5.999.999`.

### Version 3.21.1

- Fixed: Updating to 3.21.0 failed with a `MissingMethodException`, because the `Anchor Points` migration was built against an older Intent Architect persistence model. The migration now uses the persistence SDK that Intent Architect provides to module migrations, and runs again for applications that took 3.21.0.

### Version 3.21.0

- Feature: Added `Hide Label` to an association's `Visual Settings`, so an association type can leave out the label that Intent Architect otherwise lets users set and draws halfway along the line.
- Feature: Added `Anchor Segments` and `Anchor Spread` to an `Element Visual Settings`' `Settings`. `Anchor Segments` returns `[[from, to], ...]`, the stretches of the outline lines attach to, where `[p, p]` is a single point. `Anchor Spread` set to `Even` spreads lines that share a segment evenly along it, and `Off` emits nothing. Both need an Intent Architect client that supports them.
- Improvement: `Anchor Points` is deprecated, because a point is a segment `[p, p]`. It is shown only while it has a value, and is still written, so older clients keep their anchors, and a client that reads both uses `Anchor Segments`. A migration copies an existing `Anchor Points` value into `Anchor Segments`, except a body that never returned an array, and keeps the original value.

### Version 3.20.0

- Improvement: The `Severity` property of `Template Settings` is renamed to `Review Importance`, which better describes how important it is to review changes to the files a template generates. Existing values are kept.
- Improvement: The generated `.imodspec` writes a template's review importance as `<reviewImportance>` when the module's `supportedClientVersions` lower bound is `5.4.0-beta.6` or later, and as `<severity>` otherwise, so older Intent Architect versions keep reading it.
- Improvement: `IModuleBuilderTemplate.GetReviewImportance()` replaces `GetSeverity()`, which is now obsolete. Templates that only implement `GetSeverity()` keep working.

### Version 3.19.1

- Improvement: Bumped the pinned `Intent.Packager` dependency version referenced by scaffolded module projects.

### Version 3.19.0

- Feature: Added `Severity` and `Classification` to `Template Settings`, so a template's generated output can be flagged for downstream Change Review tooling.

### Version 3.18.10

- Improvement: Extended the `imodspec` migration logic so modules with an older minimum `supportedClientVersions` are automatically upgraded through to `5.1.0-a`.

### Version 3.18.9

- Fixed: Fixed issue with custom template not always formatting the TemplateId correctly

### Version 3.18.8

- Improvement: Strip out AI context text from Comments when generating the ApiTraitModel template.
- Improvement: AI rules added for working with Stereotype Definitions.


### Version 3.18.7

- Improvement: Accelerator for Bumping module versions and adding release notes.

### Version 3.18.6

- New Feature: Support for Markdown Builder Templates.

### Version 3.18.5

- Improvement: Updates to AI rules across domain and service modules
- Improvement: Max supportedClientVersions now defaults to 6.0.0

### Version 3.18.4

- Fixed: `File Extension` on the `File Settings` stereotype would incorrectly show a validation error when not filled in.

### Version 3.18.3

- Fixed: A possible null reference exception could occur when serializing certain diagram settings in some edge cases.

### Version 3.18.2

- Improvement: Support for `Is Traversable Function` on advanced mapping settings for Element Settings. This allows for more sophisticated controlling of whether an element is traversable in the mapping engine.
- Improvement: Added `Static Mappable Settings` as selectable types for `Target Types` for `Mapping Types`.
- Improvement: Added support for explicit AI rules via the `AI Settings` stereotype with `Rules` property. These rules will be used by Intent AI features when making changes to the model.
- Fixed: Updated `Intent.Persistence.SDK` to latest version to resolve compatibility issues.

### Version 3.18.1

- Improvement: Updated module documentation to use centralized documentation site.
- Improvement: Added help topic on designer scripting.
- Improvement: You can add multiple Module Tasks with generated output that is ready to modify out the box.

### Version 3.18.0

- Feature: Module Builder can now model `Module Tasks` in the designer which generate a base implementation.
- Fixed: T4 code behind files would have an outstanding change in the Software Factory if its output log entry was missing.

### Version 3.17.1

- Fixed: Critical bug of Module Builder not populating the `MappingOptions` for Element and Association settings.

### Version 3.17.0

- Improvement: Added support for `Accepted Child Types` on `Association Destination End Settings`. This is necessary, for example, to allow for using the Trait system for reordering child types.
- Fixed: `Mappable Element Settings` use the `Mapping Element Api` option, available in Intent Architect 4.5.15 and later.

> ⚠️ NOTE
>
> This version no longer adds the `<creationOptions>` and other legacy context menu option data, which was required before Intent Architect 4.4.x.
> You can therefore expect a lot of configuration data to be removed. This is not a problem as it is was redundantly added for backward compatibility with old version of Intent Architect.
> Your module should update its minimum client version to `4.4.0-a`
>

### Version 3.16.3

- Improvement: Documented the `Mappable Element Settings` stereotype.

### Version 3.16.2

- Improvement: Extended Suggestions configuration to include an `Icon` and `Order Priority` settings.
- Fixed: Script `Dependencies` on Event Handlers not being added to the `.designer.settings` file.

### Version 3.16.1

- Improvement: Made ElementModel construction more reliable by using the `SpecializationTypeId` instead of the `SpecializationType`.
- Improvement: Renamed `Accepted Stereotypes` to `Accepted Traits`, which is more correct to its function.
- Improvmeent: Throws an `ElementException` if a Stereotype Definition that isn't a trait is selected by the `Accepted Traits` type.
 
### Version 3.16.0

- Feature: Model support for Stereotype Definition `Is Trait` option. When checked, the Stereotype Definition will generate an interface. If it is applied to `Element Settings` or `Association End Settings`, the interface will be implemented by the wrapping models and/or appropriate extension methods will be created.
- Improvement: Performs SDK Client check on Software Factory run.

### Version 3.15.0

- Improvement: Documentation topics added.

### Version 3.14.0

- Improvement: Advanced mapping `Mapping Settings` now have a `Override Map To Parent Function` which allows the user to override which parent is used to add automatically mapped fields. This improvement addresses the friction in mapping `Service Operation` elements to the domain.
- Improvement: Menu Items can now be grouped with a group number, respected in Intent Architect 4.5.x and later.
- Improvement: Comments made against Element Settings and Stereotypes will now get propagated and made visible in Intent Architect 4.5.x and later.
- Improvement: Support for extension methods for `Item Lists` control types on Stereotype Properties (supported in Intent Architect 4.5.x and later)

### Version 3.13.1

- Fixed: `AttributeModel` extension methods now using Domain Model not the Common Types Model.

### Version 3.13.0

- Feature: Support for "suggestions" scripts that will be made available to users as part of Intent Architect 4.4.x and later.
- Improvement: Mappings and Script context menu options can now be configured to trigger on double-click of the element.

### Version 3.12.1

- Fixed: When using a multi-select setting type using directives were missing for `System.Linq` and `System.Text.Json`.

### Version 3.12.0

- Feature: Support for adding documentation to the module which will generate a `documentation.json` file. This file can be consumed by the new Documentation Dialog feature in Intent Architect 4.4.x and later.

### Version 3.11.3

- Fixed: `Intent.Common` update to fix "DefaultOverrideBehaviour" lacking `IOutputTarget` context.

### Version 3.11.2

- Fixed: Templates for generation of association APIs would output uncompilable code.

### Version 3.11.1

- Fixed: Intent Application name/descriptions containing characters that are invalid for XML will now be encoded correctly in the imodspec file.

### Version 3.11.0

- Improvement: Certain element types will now show validation errors if their name is not unique.
- Improvement: Updated the Module Builder to expose new designer configuration capabilities made available in Intent Architect 4.3.

### Version 3.10.3

- Improvement: Added/updated hints on some stereotype properties to better document their purpose and/or effect.

### Version 3.10.2

- Fixed: Bumped core nuget and module versions to fix compilation errors.

### Version 3.10.1

- Improvement: Removed "Icon" from the "Module Settings" stereotype as the icon can be controlled by the default Application "Settings" screen for the particular Module Builder application.

### Version 3.10.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 3.9.0

- Improvement: Supports additional options for the Advanced Mapping settings.

### Version 3.8.4

- Improvement: Uses a more recent version of the `Intent.OutputManager.RoslynWeaver` module.

### Version 3.8.3

- Improvement: Software Factory Extension classes now have `Intent.Modules.Common` added as a using directive by default.

### Version 3.8.2

- Improvement: Updated icon.

### Version 3.6.13

- Improvement: `TemplateExtensions` will now simply fully qualified type names and add using directives as appropriate.

### Version 3.6.11

- Fixed: Internal module dependency updates to be on the latest versions.

### Version 3.6.10

- Fixed: Nuget package version that gets automatically installed is no longer `pre`-release.

### Version 3.6.9

- Improvement: Added a default `OnAfterTemplateRegistrations` overload method to the factory extensions.
- Improvement: Added `Project URL` property to `Module Settings` stereotype.
- Removed template which generates `README.txt` file.

### Version 3.6.8

- Templates and Decorators will now be under full management in certain areas.

### Version 3.6.7

- Added `<tags></tags>` and `<releaseNotes></releaseNotes>` to `imodspec` files by default.
- Manage Dependency Versions for Intent Architect Modules and nuget packages in C# projects used to build Modules.

### Version 3.6.6
- Fixed: Fixed an issue around `File Template`s crashing the Software Factory.

### Version 3.6.4

- Added support for Templates to target Type-Definition model types. Will respect `C#` stereotype's `Namespace` setting.
- Updated version of `Intent.SoftwareFactory.SDK` NuGet package to install from `3.4.1` to `3.4.2`.

### Version 3.6.3

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 3.6.2

- Updated module dependencies to prevent Software Factory warnings of possibly incompatible modules.

### Version 3.6.1

- Nuget Version bumps to align with `Domain Designer`
- Fixed : `ModuleSettingsExtensionsTemplate` was missing a Nuget Dependancy on `Intent.Common`.

### Version 3.6.0

- TemplateExtensions now use `IIntentTemplate` as extension base instead of `IntentTemplateBase`.
- Support for association ends to have Script Options in their context menus.

### Version 3.5.0

- Fixed: Fixed: Static content template `readme.txt` files would be deleted on subsequent software factory runs.
- Fixed: Removed possible legacy hook-in point for something more appropriate.
- New: Added Extension method for checking if a `IPackage` is a certain Model type.
- `ApiPackageExtensionModelTemplate` will not run unless it has at least one method to generate.
- `ApiPackageExtensionModelTemplate` will add NuGet dependencies of extended packages if available.

### Version 3.4.1

- Feature: Support for explicit Element / Association Vision Settings for Diagrams.
- Fixed: Association Extensions applying source-end settings to the target-end.

### Version 3.4.0

- Support for Package DefaultNameFunction. Allows the name of a new package to be determined by a script.

### Version 3.3.14

- Default `Templating Method` changed to `String Interpolation` on `File Template`s.

### Version 3.3.13

- Role fields are mandatory of Template Type is not `Custom`.

### Version 3.3.10

- New: `String Interpolation` is now available for `Templating Method` on `File Template`s.
