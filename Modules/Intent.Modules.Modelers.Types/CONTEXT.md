# Context: Intent.Modelers.Types

## Purpose

Universal modelling types that several designers share. It starts with the **Interface** element and
the **Implements** association, installed into the Domain, Services and User Interface designers.
This module owns only the modelling side: the element types, menus, visuals and the member-sync
scripts. The code an interface generates, and the designer validation, live in `Intent.Types.Net`
(Intent.Modules.NET).

## Architectural Decisions

- **One cross-designer module, not one Interface per designer.** Interface and Implements are defined
  once and installed into Domain, Services and User Interface through package and element extensions.
  We rejected a separate Interface in each modeler module because it would give three type ids, three
  sync scripts and no way for a Services DTO to implement a Domain interface.
- **No validation here.** The designer validation (for example, "the implementer is missing members")
  reads the sync metadata keys below and lives in `Intent.Types.Net`, next to the C# that depends on it.
  This keeps this module language-agnostic.
- **The sync is copy-down.** An implementer owns copies of its interfaces' members, made by
  `interfaceSyncImplementer`. We rejected a model where implementers reference interface members
  without owning them: every downstream template would have to learn about Interface.
- **The sync runs only from the "Sync Members from Interfaces" menu option; nothing syncs
  automatically** (user, 2026-12-10). This replaced an Implements On Created handler, element
  On Created / Changed / Name Changed / Type Changed / Deleted handlers on interface members, and a
  package On Loaded catch-up for cross-designer implementers (all added 2026-12-09). Reasons:
  - edits silently rewriting other elements surprise anyone driving the model who doesn't know about
    it, AI agents especially, which then see members appear or change that they did not write;
  - the live sync could not reach another designer (a designer script cannot change another
    designer's model), so it behaved differently depending on where the implementer lived, and the
    On Loaded catch-up left designers opening with unsaved changes.

  The menu option works the same in every designer, and the out-of-date warning in
  `Intent.Types.Net` tells the user, or an agent, when to run it. Rejected: keeping the live sync for
  same-designer implementers only (two behaviours for one feature), and keeping the On Loaded
  catch-up (unasked-for edits when a designer opens). `interfaceSyncAll()` remains in the script as a
  headless entry point that syncs every implementer in the designer's own packages.
  - Known gap: Intent re-runs an element's validate function only when that element changes, so after
    an interface edit in another designer the implementer's out-of-date warning can stay hidden until
    the implementer is touched or its designer reopens (InterfaceShowcase check, 2026-12-09).
  - **The sync never moves a member it did not create in that run** (Dapr check, 2026-12-09).
    `ifsOrder` places only the copies created by this sync, in interface order, after the last
    existing copy (first if there is none). Reason: it used to reorder every copy and adopted member
    to interface order, which silently swapped same-typed parameters of generated constructors and
    factories (`ClientDto.Create(id, name, …)` became `Create(name, id, …)`), and every caller still
    compiled. Rejected: keeping interface order for adopted members, because member order is part of
    an implementer's generated signatures.
  - **Stereotypes are copied onto a new copy only when it is the same element type as the interface
    member.** A copy of another type keeps the stereotypes it already has; the rest are skipped and
    listed in `interface-skipped-stereotypes`. Reason: in a designer macro, `addStereotype` adds a
    stereotype the target type does not accept without throwing (the script API throws), so
    FluentValidation's DTO-Field-only "Validations" landed on Message Properties and failed
    validation. Rejected: catching the throw, which never comes in a macro.
- **Contract replaces Model Definition** as the UI implementer. The UI 2.0 designer's Contract is the
  type a Component's members are shaped by. It uses the member mapping
  `{ Property: Property, Attribute: Property, DTO-Field: Property }`.
- **Message and Eventing DTO implement interfaces; interfaces don't live in an Eventing Package**
  (user, 2026-12-09: "you add those things"). Eventing installs into the Services designer, so the
  existing Services extension already reaches them; there is no separate Eventing designer to extend.
  - Message copies members as its `Property` and Eventing DTO as `Eventing DTO-Field`; operations are
    skipped. Message's `Property` shares its *name* with the UI `Property`, and the sync matches by
    specialization name, so `"Property"` covers both.
  - We did not add "New Interface" to the Eventing Package. A message implements an interface from a
    Services or Domain package. Allowing one in an Eventing Package would also need member options,
    visuals and a home for code generation; add it only when someone asks.
- **Look: steel, hollow, reads as "abstract" in every designer** (team decision, 2026-12-09). It uses
  `#b8c0cc` in the dark theme and `#56606e` in the light theme, with no colour wash. The name is
  italic, with an «interface» kicker and a lollipop icon. We rejected purple because it clashes with
  existing designer hues and reads as a type kind rather than as "abstract". The tree icon is the
  same lollipop on a steel circle (`#7d8898` to `#56606e`); it was still purple until the
  InterfaceShowcase check caught it. The silhouette follows
  the interface's home designer:
  - Domain: a left rail.
  - Services: a header stripe.
  - User Interface: a glow outline. It has two layers: a soft outer halo 8px wide (steel at 0.12 alpha
    in the dark theme, 0.11 in the light) drawn first, then a brighter 3px inner halo (0.40 dark,
    0.36 light). The outline is steel at 0.8 alpha. The first version had one 3px halo at 0.20 alpha
    and a 0.5 outline, and the user found it barely visible in the dark theme, so asked for it
    stronger (user, 2026-12-10). The halo rows come before "Body", so the card fill hides their
    inner half.

  An interface referenced onto another designer's diagram keeps its home look, and that look is the
  only marker (user, 2026-12-09). We rejected an extra "referenced" marker: a dashed outline does not
  render (Line Dash Array on an element outline is ignored), and the home look already shows where
  the interface comes from.

- **One visual script that branches on the home designer.** Each layer reads
  `element.getPackage().specialization`, which works at render time: a Domain interface on a
  Services diagram keeps its Domain look. We rejected per-diagram visual overrides
  (`elementVisualSettings` under each designer's Diagram extension) because they style by the
  diagram being viewed, not by the interface's home, so a referenced interface would take the wrong
  look.
- **Icon size and outline width are separate layers with literal values, one per home.** The SVG
  layer's Width and Height and a path's line width accept only literal values at render time: a
  script there produced no icon. So we use one layer per home with a condition:
  - icons are 36 for Services and 28 elsewhere;
  - outlines are 1.5 for Domain and 1 elsewhere.

## Invariants & Constraints

- **The sync metadata keys are a cross-module contract.** `interface-member-id`, `interface-id`,
  `interface-adopted` and `interface-skipped-stereotypes` are written by this module's sync script and
  read by `Intent.Types.Net` validation and templates. Renaming one breaks the other module silently.
- **The UI "Component Operation" shares its type id with the Services "Operation".** The Interface's
  Add Operation creates that one type, so the same Operation works in every designer.
- **Hand-added usings in `Api/`.** The generated `InterfaceModel.cs` and
  `ImplementsModelAssociationExtensions.cs` reference types from other designers' Api namespaces, but
  the generator does not emit those usings. They were added by hand (aliases for `DTOFieldModel` and
  `PropertyModel`, and `Intent.Modelers.Eventing.Api`, because Eventing's pkg.config sets an empty
  API Namespace). In Fully mode RoslynWeaver keeps them: a Software Factory re-run reports no
  change. The sibling DomainInteractions module does the same.
- **Domain Attribute and Operation resolve from `Intent.Modules.Common.Types.Api`.** That is where
  those types live, not `Intent.Modelers.Domain.Api`.

## Module Interactions

- **Intent.Modelers.Domain, Services, Services.CQRS, UI and Eventing: package references, not
  dependencies.** These are user decisions (2026-12-09).
  - This module only extends their designers' elements, and Intent Architect resolves those through
    package references without a runtime break.
  - Hard dependencies are for Software Factory runtime needs, or when a module has to be pulled in for
    practical reasons. Neither applies here.
  - The imodspec therefore depends only on `Intent.Common` and `Intent.Common.Types`.
  - The Module Builder package references each sibling by **`<path>`**: the sibling module's own
    Module Builder `.pkg.config`, relative `../../../../…`. It does not reference them by
    `<module>`. A `<module>` reference needs the module installed, and the imodspec template then
    writes a hard `<dependency>` for it. A path reference needs no install, so the Software Factory
    proposes no dependency and the imodspec stays generated. DomainInteractions (for Domain.Events
    only: it does hard-depend on Domain and Services) and UI (for Services) follow the same pattern.
  - **The package-extension API models are switched off** (user, 2026-12-09). The Module Builder
    generates `DomainPackageExtensionModel : DomainPackageModel` (and the Services and UI versions)
    for any package extension with a "New" menu option. Those base classes live in the other
    modelers' assemblies, so in an app that installs a modeler with `includeAssets="none"` (a Module
    Builder app), or not at all (a UI-only app), loading this module's DLL failed with
    "Could not load file or assembly 'Intent.Modules.Modelers.Domain'" on every Software Factory
    run. Nothing used them, so the `ApiPackageExtensionModel` template output has **Is Enabled**
    turned off in Codebase Structure. Keep it off. The remaining references to other modelers'
    types (`InterfaceModel.Fields`/`Properties`, the `ImplementsTargets(this ClassModel …)`
    extensions) are only in member signatures, which don't fail the load. We rejected adding hard
    dependencies: they would install the Domain designer into apps that only use the UI designer. We rejected opting the imodspec out of the
    Software Factory and maintaining it by hand, because path references make that unnecessary.
  - **Never uninstall a sibling modeler from this application.** An uninstall also removes the
    package reference with that package id, even a path reference. The Domain, Services, CQRS, UI
    and Eventing types then stop resolving, and the Software Factory fails with "Failed to find
    type-reference element".
- **Written against** Domain 3.14.0-pre.2, Services 4.1.0-pre.2, Services.CQRS 6.1.0-pre.2, UI
  2.0.0-pre.1 and Eventing 6.2.0-pre.1. The csproj compiles against Domain 3.13.4, Services 4.0.17,
  CQRS 6.0.9 and a project reference to the UI module, because no pre-release NuGet packages of those
  versions are published.
- **Intent.Types.Net (Intent.Modules.NET)** consumes the Interface and Implements models and the sync
  metadata keys. It generates the C# interface and adds `: IFoo` to implementers through factory
  extensions.
