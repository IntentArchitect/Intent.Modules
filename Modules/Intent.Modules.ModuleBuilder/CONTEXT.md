# Intent.ModuleBuilder — Context

## Template review importance (formerly "Severity")

- **3.20.0 renamed `Template Settings` → `Severity` to `Review Importance`.** This applies to both `Template
  Settings` stereotypes: the one on File/C# Templates and the one on Static Content Templates. Property ids are
  unchanged, so existing values carry over.
- **Which `.imodspec` tag is written depends on the module's minimum client version** (the user's decision).
  If the `supportedClientVersions` lower bound is at or above `5.4.0-beta.6`, the first client that reads
  `<reviewImportance>`, it writes `<reviewImportance>`. Otherwise it writes `<severity>`, because older clients
  only read that. An absent or unparseable range counts as allowing older clients. Regeneration removes
  whichever of the two tags isn't chosen. The client reads `<reviewImportance>` and falls back to
  `<severity>`.
- **`GetSeverity()` stays as an obsolete shim on purpose.** `Intent.ModuleBuilder.CSharp` and possibly modules
  in other repos compile against the published `Intent.Modules.ModuleBuilder` NuGet package and implement
  `IModuleBuilderTemplate.GetSeverity()`. The new `GetReviewImportance()` is a default interface method that
  falls back to `GetSeverity()`, so those builds keep feeding the value through without recompiling. Remove the
  shims only once every implementer has moved to `GetReviewImportance()`.
- **`Api/Extensions/TemplateRegistrationExtensions.cs` is hand-maintained.** It is not SF-managed: its
  `ModuleBuilder.Templates.Api.ApiModelExtensions` template id no longer generates. Renaming a `Template
  Settings` property therefore needs a manual edit there too.

## Default package versions written into a scaffolded module (3.22.0)

- **The defaults in `IntentNugetPackages.cs` / `IntentModule.cs` must track the packages the designer modules'
  API assemblies reference.** They were `Intent.Modules.Common` 3.7.2 / `Intent.SoftwareFactory.SDK` 3.7.0, while
  `Intent.Modules.Modelers.Domain` 3.14.0 (and the other designer packages) depend on Common 3.11.11, SDK
  3.14.0-pre.0 and `Intent.Persistence.SDK` 1.0.3, so any new module using a designer API failed to restore with
  `NU1605`. The SF only ever raises an existing reference, so a lower default can never fix that: the default has
  to be the high-water mark. Reproduced in a scratch copy of `Tests/ModuleBuilders` (references stripped) before
  the fix and built clean after.
- **The user decided to raise the defaults even though new modules then need Intent Architect 5.1.0+** (SDK 3.14.0
  needs 5.0.0; `Intent.Common.Types` 4.2.0 needs 5.1.0). Rejected: leaving the old defaults and documenting the
  manual NU1605 fix. `IModSpecTemplate`'s scaffold range now starts at `5.1.0-a`, the end of the existing
  replace chain, so a first run and a later run agree.
- **Chosen versions:** Common 3.11.11 (current published), SDK 3.14.0 (the stable of what Common 3.11.11 asks for;
  3.17.0 exists but was not needed and would raise the client floor), Persistence.SDK 1.0.3, Common.Types
  nuget 4.2.0, Packager 3.6.2 (stable, was `3.6.2-pre.0`), module dependencies `Intent.Common` 3.11.11 and
  `Intent.Common.Types` 4.2.0. `Intent.OutputManager.RoslynWeaver` 4.5.1 was left alone (5.1.1 needs 5.4.2).
  A restore of all five packages together was checked for `NU1605`.
- **Existing modules are raised on their next SF run** (same "only raise" rule) - observed in `Tests/ModuleBuilders`
  (SDK 3.14.0-pre.0 to 3.14.0, `Intent.Common` 3.7.2 to 3.11.11). This is the intended side effect, not a bug.
  A consequence: a module whose range starts below 5.0.0 and is not caught by the replace chain in `IModSpecTemplate`
  (the chain only matches exact prefixes such as `[4.4.0-a,`, not `[4.5.18-a,`) gets its SDK raised and then fails
  `CheckSdkClientVersionRequirement` (a `FriendlyException`, it runs after template execution against the `.csproj` on
  disk, so it trips on the following run). Rejected: adding more prefixes to the chain to lift those ranges silently,
  because it rewrites consumers' client floors beyond what was decided; the error is actionable instead. Ten
  `.imodspec` files in this repository start with `[4.5.`.
- Running `update-modules` over `Tests/Intent.Modules.Tests.isln` installs Module Builder into every app in the
  solution, not only the ones that already had it. Run it for the one app (or revert the others).

## Maximum supported client version (3.22.0)

- **The maximum written is the next major, `7.0.0-a`** (Intent Architect 5.5 is being released as 6.0). The module
  server's searches compare the declared range as it is, so a module still declaring `6.0.0` is not found by a 6.x
  client. That is why the replace chain raises `5.0.0[-a]` and `6.0.0[-a]` on existing modules.
- **A module broken by a newer client declares something the chain doesn't match**, such as `5.999.999`.

## Element visual anchors (Anchor Segments / Anchor Spread)

- **A point is a segment `[p, p]`, so 3.21.0 adds `Anchor Segments` and deprecates `Anchor Points`** (the user's
  decision, so that older clients keep their anchors; `supportedClientVersions` was deliberately not raised).
  `Anchor Points` is shown only while it has a value (its Is Active Function is
  `return !!properties["Anchor Points"].value;`) and is still written as `anchorPointsFunction`. It must not be
  made always-inactive: the designer doesn't persist an inactive property's value and code generation ignores
  it, and a property definition has no separate hidden flag, only Is Active and Is Required functions. The client
  uses segments over points when both are set, so writing both is safe.
- **The deprecated `Anchor Points` has a new property id.** The original was removed before it was restored,
  and the designer can't recreate a property with a given id. The version migration `3.21.0-pre.0` re-keys
  consumers' values from the original id onto the new one, and copies them into `Anchor Segments` as
  `points.map(p => [p, p])`. The client reads a body that doesn't start with `return`, `const`, `let`, `var`,
  `if` or `function` as a template literal, so such a body never worked: the migration keeps it as is and
  logs it, without copying it into segments.
- **`Anchor Spread` persists only as `<anchorSpread>even</anchorSpread>`; `Off` emits nothing.** The client accepts
  only `even`.
- **Migrations use only the `Intent.Persistence.V2` interfaces (`Intent.Persistence.SDK` 1.0.3), through an
  injected `IPersistenceLoader`.** 3.21.0 loaded `ApplicationPersistable` itself and used the concrete
  `Intent.Architect.Persistence` types it gets transitively (3.6.0), where a stereotype property's definition id is
  `StereotypePropertyPersistable.Id`. The client runs migrations against its own copy of those types, which has
  `DefinitionId` instead, so the update failed with a `MissingMethodException` on every 5.x client. The SDK
  interfaces are implemented by the client itself, so they can't drift from it. A test fails if a migration's
  constructor or signatures reference the concrete persistence assembly again. Rejected: referencing
  `Intent.Architect.Persistence` 3.7.x directly, which only moves the mismatch to the next client change.
- **`3.21.1-pre.0` re-runs the `3.21.0-pre.0` conversion**, for an application whose recorded version is already
  3.21.0 and so won't run that migration again. It is idempotent: it only acts on a value still under the original
  id, which the conversion removes.
- **The designer scripting API's `setControlType` takes `"function"`, not `"javascript-function"`**, although
  the typings and the getter use the latter.
