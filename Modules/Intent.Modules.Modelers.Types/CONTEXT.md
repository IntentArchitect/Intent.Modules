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
- **The sync runs only from the "Sync Members from Interfaces" suggestion; nothing syncs
  automatically** (user, 2026-12-10). This replaced an Implements On Created handler, element
  On Created / Changed / Name Changed / Type Changed / Deleted handlers on interface members, and a
  package On Loaded catch-up for cross-designer implementers (all added 2026-12-09). Reasons:
  - edits silently rewriting other elements surprise anyone driving the model who doesn't know about
    it, AI agents especially, which then see members appear or change that they did not write;
  - the live sync could not reach another designer (a designer script cannot change another
    designer's model), so it behaved differently depending on where the implementer lived, and the
    On Loaded catch-up left designers opening with unsaved changes.

  The suggestion works the same in every designer, and the out-of-date warning in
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
  - **One copy per generated member, however many interfaces declare it** (user, 2026-12-11: "make
    sure that it only shows one icon even if multiple interfaces have overlapping members"). The sync
    groups required members into rows by copy kind and name (for operations, name plus parameter
    type ids, so overloads stay separate: `ifsRowKey`). A row has one copy, tagged with the first
    member in declaration order, and a copy already tagged with any member of its row keeps its tag,
    so re-syncing never moves the tag between interfaces. A second copy of a row is dropped, which
    heals models the earlier sync left with two `Name` rows. A copy whose member is gone takes over
    an unclaimed row with its kind and name instead of being dropped and recreated (an adopted
    member only when its signature matches, so the user's own member is never retyped). Members of
    one row with different signatures can't share a C# member: the copy follows its tagged member and
    the others are reported in `stats.skipped`. Reason: the old add pass only looked at untagged
    members, so the second interface got its own copy and the C# type had two `Name` members.
    `Intent.Types.Net`'s out-of-date warning mirrors `ifsRowKey`; keep them identical.
  - **Stereotypes are copied onto a new copy only when it is the same element type as the interface
    member.** A copy of another type keeps the stereotypes it already has; the rest are skipped and
    listed in `interface-skipped-stereotypes`. Reason: in a designer macro, `addStereotype` adds a
    stereotype the target type does not accept without throwing (the script API throws), so
    FluentValidation's DTO-Field-only "Validations" landed on Message Properties and failed
    validation. Rejected: catching the throw, which never comes in a macro.
- **The suggestion shows only where a sync may do something** (user, 2026-12-14): on an element with
  an outgoing Implements, or one that still holds copies (members with `interface-member-id`
  metadata), because a sync there gives those copies back after its last Implements is deleted. A
  fresh-solution test found the old menu option on every Class, DTO, Command and so on, including
  ones that implement nothing.
- **Sync is a designer Suggestion, not a context-menu option** (user, 2026-12-14: "maybe instead of
  a context menu option it should be a suggestion instead?"). Users keep the right-click route, as
  the model tree adds suggestions to its context menu, and gain the lightbulb on the diagram. One
  suggestion per implementer type, now including Data Contract and Service, which never had the
  option. It was first chosen so an agent could run it too; agents no longer do (see below).
- **AI rules live on the Designer Settings, the Interface element and the Implements association**
  (2026-12-14). They are short and agent-facing: model members on the Interface, draw Implements,
  copy the members onto each implementer, keep the copies matching, and clear warnings. C#-specific
  rules (collection types, «Synchronous», existing C# interfaces) live in `Intent.Types.Net`.
- **Agents copy interface members themselves; Sync is an optional user tool** (user, 2026-12-15:
  "rules should not force the AI to use 'Sync Members from Interfaces'. that is just an optional
  user tool. AI must do these things manually"). The rules give the copy recipe: the implementer's
  member kind, the same name, type, collection, nullability, generic arguments, stereotypes and
  parameters, and the `interface-member-id` / `interface-id` metadata the suggestion writes.
  Without those tags Intent.Types.Net still warns that the member isn't copied, so the rules say so.
  They tell agents not to rely on Sync or ask the user to run it.
- **Contract replaces Model Definition** as the UI implementer. The UI 2.0 designer's Contract is the
  type a Component's members are shaped by. It uses the member mapping
  `{ Property: Property, Attribute: Property, DTO-Field: Property }`.
- **Message and Eventing DTO implement interfaces** (user, 2026-12-09: "you add those things").
  Eventing installs into the Services designer, so the Services designer extension already reaches
  Messages and Eventing DTOs; there is no separate Eventing designer to extend. The one Eventing
  addition is an Eventing Package extension that offers "New Interface" at the package root (below).
  - Message copies members as its `Property` and Eventing DTO as `Eventing DTO-Field`; operations are
    skipped. Message's `Property` shares its *name* with the UI `Property`, and the sync matches by
    specialization name, so `"Property"` covers both.
  - "New Interface" is offered on the Eventing Package as well as its folders (user, 2026-12-16,
    full-test finding 1: folders already allowed it, the package root did not). An Interface in an
    Eventing Package, at its root or in a folder, is treated as a Services one: it gets "Add Field"
    and the Services look (header stripe), because the member options and visuals test the package
    type. Intent.Types.Net generates it into the Application project, as it does a Services one.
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
  main marker (user, 2026-12-09). The "Outline (Referenced)" Path layers add a dashed outline
  (`Line Dash Array` `5,4`) to an interface drawn outside its home package. A dashed Path layer does
  render; an earlier note here said it did not, which was wrong. Because dashed already means
  "referenced", no other interface marker may use a dashed outline.

- **An interface with the `C#` stereotype shows an "external" pill** (user, 2026-12-14). That
  stereotype (from Intent.Common.CSharp, matched by name) marks an existing C# interface, which
  Intent.Types.Net does not generate. "External" describes an interface supplied by code or an assembly
  outside Intent's generation, including one in the application. It replaces the earlier "not generated"
  label at the user's request. The pill is a fixed-size SVG resource,
  `external-tag-dark.svg` / `-light.svg`, 58x16, in the interface's steel palette. It
  sits at the header's right, 18px further left for each other stereotype so it clears their icons.
  The Title's width reserves 66px for it and adds 66px to the card's grow estimate, so the card widens
  rather than the name being cut off. Rejected: namespace text under the card (outside the card's
  bounds, so lines overlap it) and a hatched header (too busy against the UI glow and Services stripe).

- **A Domain interface uses the Domain Class card's frame; Services and UI interfaces keep their
  neighbours' frame** (user, 2026-12-11, picked from a side-by-side mockup of three options).
  Domain 3.14.0-pre.3 restyled Class to radius 10, 20px rows, pill zebra rows, a full-width
  separator, 4px top and 10px bottom row padding, 13.5px bold title. The Domain interface follows that frame and keeps
  its steel colour, hollow body and 4px rail. Services and UI cards (DTO, Command, Contract and so on)
  were not restyled, so their interfaces keep radius 6 and 22px rows. Rejected: the Class frame
  in all three homes (the interface would then stop matching the DTO or Contract beside it), and
  leaving Domain unchanged (it no longer matched Class).
- **Default interface implementations are a language-neutral «Default Implementation» stereotype
  on an interface member, owned here** (user, 2026-12-11, from a mockup of three options). The
  sync skips a member that carries it, and the missing-member validation in `Intent.Types.Net`
  ignores it; Types.Net emits the member with a body the developer owns. Rejected: a C#-only
  stereotype in Types.Net, because this module's sync would then depend on a C# module; and copying
  the member to implementers while allowing deletion, because a kept copy hides the default body and
  the next sync puts a deleted copy back.
  - The sync's `ifsRequired` skips a member with the stereotype, so it is never copied. A copy made
    before the member was marked is no longer required, so the next sync removes it (or gives back an
    adopted one), like any member the interface dropped.
  - The card shows a right-aligned italic "default" tag in the member row, and the row's Text layer
    narrows by 52px to make room. The tag is two **SVG Resource** layers (`default-tag-dark.svg`,
    `default-tag-light.svg`, chosen by a `theme.isDark` condition), not a Text Draw layer. The
    designer appends a member's stereotype annotations (Text Limits' `[MAX]`) to **every** text
    layer in its visual, so a text tag rendered as `default [MAX]` and overlapped the type
    (InterfaceModeling.Tests check, 2026-12-11). Rejected: showing the stereotype as an annotation,
    which is truncated off a narrow card first.
- **The module package ships into Domain, Services and User Interface as well as the Module Builder**
  (Module Settings › Reference in Designer, 2026-12-11). Stereotype definitions on this package only
  reach the designers it is referenced in, and «Default Implementation» was missing from all three
  until this was set.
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
- **The «Default Implementation» stereotype's name and id are a cross-module contract.** The sync
  and the Types.Net validate functions match it by name (`"Default Implementation"`), and the
  Types.Net templates by definition id (`a1f925c2-b961-4e41-9cc9-d9b369fc77a6`, in
  `InterfaceMetadata`). Renaming it, or recreating it with a new id, breaks both silently.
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
- **Written against** Domain 3.14.1-pre.0, Services 4.1.1-pre.0, Services.CQRS 6.1.1-pre.0, UI
  2.0.1-pre.0 and Eventing 6.2.1-pre.0, the first versions with the implementer card indicators
  (3.14.0, 4.1.0, 6.1.0, 2.0.0 and 6.2.0 were released on 2026-12-14 without them). The csproj
  compiles against the released Domain 3.14.0, Services 4.1.0, CQRS 6.1.0 and Eventing 6.2.0 NuGet
  packages and a project reference to the UI module.
- **Implementer card indicators live in each modeler, not here.** Domain, Services, Services.CQRS,
  Eventing and UI draw a lollipop on each member carrying `interface-member-id` metadata and a
  `: IFirst +N` suffix after the name (user, 2026-12-11, "option b"). Domain's `CONTEXT.md` has the
  reasoning. They read this module's metadata key, so renaming it also breaks those cards.
- **Intent.Types.Net (Intent.Modules.NET)** consumes the Interface and Implements models and the sync
  metadata keys. It generates the C# interface and adds `: IFoo` to implementers through factory
  extensions.
