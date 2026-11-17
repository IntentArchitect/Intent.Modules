# Context: Intent.Modelers.UI

## Purpose
A designer for describing user interfaces as intention and structure: screens, their regions, navigation,
the client modules and APIs they depend on, data shapes, and where each element is implemented. AI writes
the code from the model, element comments and the framework module's skills. From 2.0.0 the designer no
longer models how a UI is built.

## Architectural Decisions
- **Diagrams keep the name they are created with, like every other element.** `New Diagram` is a Run
  Script Option that names the Diagram after its parent and opens it for renaming. The original Element
  Creation Option is kept but hidden, so Diagram stays a creatable child type for scripts. This matches
  Intent.Modelers.Domain: see its `CONTEXT.md` for the reasoning and invariants, and change all three
  modules together.
- **Generic concepts only (2.0.0).** The user's principle: this module is framework- and
  language-agnostic, able to model (almost) any general UI concept in any stack; only what is truly
  unique to one framework or language belongs in that framework's module. It holds Layout, Page, Dialog,
  Component, Region, Store, View Model, UI Service, Utility, Background Process, Behaviour, App Event, Proxy, Proxy
  Operation, Contract and Enum, with Navigation, Composition, Show Dialog, Call Service Operation, Uses,
  Publishes and Subscribes. Anything
  framework-specific (Electron IPC channels, Pinia conventions, activity bars, route syntax, file naming)
  belongs in a framework module that extends this designer. View trees, controls, bindings, mappings, operation signatures and
  library layout regions were deleted, not moved. The rejected alternative, splitting everything into
  extension modules with no model loss, is recorded in the `2026-11-06-neutral-modelers-ui-split` plan.
- **Every element type can be created at the package root; folders are guidance, not a restriction.**
  The package menu offers the same element types as the Folder menu. It first offered only Layout,
  Store, UI Service and Utility, so the app shell and app-wide modules (`App.vue`, a theme or session
  store) had no meaningless `app` folder while Pages and the rest were forced into folders. Converting
  ArchitectElectron showed the restriction gets in the way of small or flat models, so it was lifted.
  The AI rules still say only the app shell and app-wide client modules normally sit at the root, and
  everything else goes in feature folders unless the user asks otherwise.
- **Core associations target traits, not concrete types.** The traits are `[UI Element]` (Navigation,
  Composition and Show Dialog source), `[Region Host]`, `[Placeable]` (Composition target), `[Service
  Caller]` (Call Service Operation source), `[Dependent]` / `[Usable]` (Uses source / target) and
  `[Implementable]`, plus `[Event Participant]` (Publishes and Subscribes source). A framework module's
  element type joins core relationships by implementing them, with
  no change here. Rejected: concrete-type ends, which force every framework module to redefine Uses and
  Call Service; and a designer per framework, which shares nothing. The older `[Component]` trait is kept
  for UI.Core's controls but is deliberately not an association end: reusing it would make every control a
  valid source.
- **Framework modules extend the designer three ways:** add element types from a Designers Folder whose
  Designer Settings set Extend Designers to User Interface; extend core types with stereotypes, AI rules,
  additive validation and child types; and add their own traits to core types through element extensions
  so core types can take part in the framework module's associations.
- **Page, Dialog and Component are separate element types.** Each is configured, validated and extended
  on its own, associations say exactly what they connect, and impossible combinations can't be modelled.
  Component kept its type id; Page and Dialog are new, with Convert to type between all three. The Page
  stereotype kept its id and is applied automatically to Page, so a converted page keeps Route and Title.
  The Dialog and Composable stereotypes were deleted.
- **Region is a user-named placement point and a Composition source.** It maps to Vue named slots and
  router-views, Angular projection and outlets, React children and `Outlet`, Blazor `RenderFragment` and
  `SectionOutlet`, and WPF Prism / VS Code regions. Only a Region may compose a Page or Dialog (a tab host
  or outlet); a Component or Page composing a Page directly is invalid. ArchitectElectron's Panel maps to a
  Composition from a Region, whichever of View or Page it places; its label and activity-bar metadata are
  the core Entry stereotype on that Composition's end (below). Named Region rather than Slot because the name reaches the API
  (`RegionModel`, `[Region Host]`); renaming it later is another breaking change.
- **Three ways to reach an API, one association.** Call Service Operation straight to a backend operation;
  through a Proxy whose Proxy Operations each call one backend operation; or to a Proxy Operation that
  describes an API not modelled in Intent, with its HTTP Request stereotype (Verb, Route). Proxy Operation
  implements `[Invokable Service Operation]` (callers reach it) and `[Service Caller]` (it calls a backend);
  Proxy implements `[Usable]`. HTTP Request is required only when there is no backend call, and a Proxy
  Operation may call at most one backend operation.
- **Store, UI Service and Utility are core client modules**, with Uses as the dependency. Store is
  Pinia / Redux / NgRx / a state container; UI Service is a Vue composable, React hook or injectable
  service; Utility is a module of pure functions or a static helper; Uses is a value import, hook call or
  DI injection. Named "UI Service": "Composable" reads as a component, "Shared Logic" (its first name)
  and "Provider" were rejected, and a "UI" prefix matches the designer and keeps it distinct from both a
  Proxy (an API client) and a backend Service. Utility, Region,
  Implementation and Proxy describe code organisation; that was accepted so a model can describe a client
  completely, and the AI rules mark Utilities, Regions and Proxies over an Intent backend as optional.
- **A Store holds Properties (its state shape), nothing else.** State fields are the part of a store
  that other elements depend on and that every stack shares; ArchitectElectron's Preference Sections
  and their Preferences needed them. Actions and getters are not modelled, for the same reason Component
  Operations carry no signature: they are behaviour, written from the comment. UI Service, Utility and
  Behaviour hold no Properties: they have no state to describe.
- **Behaviour is a core client module, not an Angular-module type.** Reusable behaviour attached to an
  existing element with no UI of its own exists almost everywhere: Vue and Angular directives, Svelte
  actions, Solid `use:`, Lit directives, React hooks bound to a ref, Blazor element references with JS
  interop, WPF attached behaviours. Converting ArchitectElectron's 30 AngularJS Directives showed it was
  missing. It implements `[Service Caller]`, `[Dependent]`, `[Usable]` and `[Implementable]`, and the
  element that applies it has a Uses to it, so no new association was needed. Named Behaviour rather
  than Directive to avoid one framework's term. Rejected: mapping directives to UI Service or Utility,
  which loses "attaches to an element and renders nothing"; and leaving Directive to the AngularJS
  module, which would make every framework re-invent it.
- **App Event is core, with Publishes and Subscribes from one `[Event Participant]` trait.** App-wide
  publish / subscribe exists in every stack: AngularJS `$broadcast`, RxJS Subjects, mitt and other event
  buses, Redux actions, Prism EventAggregator, BroadcastChannel. ArchitectElectron's 343 IPC Events, with
  about 1,300 Publishes / Subscribes links, were the only generic concept its Front End designer had that
  this designer lacked. Named App Event, not "Event" or "Message": "Event" collides with a Component's
  Event Emitter (an output only its parent binds to) and "Message" with backend messaging. The payload is
  optional Properties, as on a Store. One trait is the source of both associations, because anything that
  can publish can subscribe; it is implemented by Layout, Page, Dialog, Component, Store, View Model, UI Service,
  Utility, Behaviour and Background Process, not by Proxy or Proxy Operation. App Event does not implement
  `[Implementable]`: events are usually names in a shared constants file, not files of their own.
  ArchitectElectron's Process was first left to the Electron framework module and its 113 links skipped;
  it became the core Background Process (below) and the links were restored. Preferences Reads / Writes,
  Rule / Evidence and Activity Entry were considered alongside and deferred (Activity Entry was later
  added as Entry, below); a Store's "Persisted" marker
  was proposed and dropped until a need comes up (it was later added, below).
- **Persisted is a stereotype on Store, not a new type.** ArchitectElectron's Preference Sections were
  already Stores with Properties; the only thing lost was that they are saved. Persistence is a
  characteristic of state, and every stack has it (pinia-plugin-persistedstate, redux-persist, NgRx
  localStorage sync, settings files), so a "Preferences" type would have duplicated Store's traits,
  children and visual for one fact. It targets Store only, by the user's choice: per-Property persistence
  (redux-persist whitelists, pinia `paths`) was considered and left out for now. It has no properties:
  where state is saved and at what scope vary too much by stack to become fixed options, so they go in
  the Store's comment. Front End's per-Preference Reads / Writes stay collapsed into Uses to the Store,
  as bindings are not modelled here.
- **Entry is a stereotype on the Composition's target end, with Label, Icon, Shortcut and Key.** How a
  placed element is presented (a tab, activity bar item, side-panel switcher or menu entry) belongs to the
  placement, not the element: ArchitectElectron places 34 Views more than once, under different labels.
  Every stack has these, so it is core; named Entry rather than Front End's "Activity Entry" to avoid VS
  Code's term. The label is a property, not the Composition's name, because the target end's name is
  Hidden and defaulted to `ComposedOf<Type>`; making it editable was rejected because it would change
  Composition for every consumer. Label is left empty when it is only the element's name. Icon is free
  text holding the code's icon identifier, not Intent's icon picker. ArchitectElectron's 125 Panels gave
  91 Entries; Panel names that only restated the View's name with spaces were dropped.
- **Background Process is core.** Code that runs in its own execution context, shares no state with the
  UI and exchanges messages with it exists across platforms: Web and Service Workers, the Electron main
  process, a Tauri backend, a VS Code extension host, Flutter isolates, a separate agent process. Under
  the agnostic principle above it is general, not Electron-specific, so ArchitectElectron's 2 Processes
  (Main Process and the C# Agent) were converted to it with all their Publishes and Subscribes. Named
  Background Process: "Worker" misfits an OS process and "Process" misfits a web worker. It implements
  `[Event Participant]`, `[Service Caller]`, `[Dependent]` and `[Implementable]`, not `[Usable]`: nothing
  imports it, the UI only messages it through App Events. It holds no children, and the AI rules mark it
  optional and exclude asynchronous work that shares the UI's state (a timer, a promise, a task on the
  UI's own thread pool). A framework module adds only what is unique to its platform, such as Electron's
  preload or channel conventions.
- **View Model is core: state one element creates for its own use.** A stateful class created with
  `new` and owned by its creator, not injected or shared, exists in every stack: MVVM view models,
  presenters, tree nodes, the state behind a control. ArchitectElectron's 160 UI Models were the largest
  generic concept its Front End designer had left without an equivalent. It mirrors Store (same traits:
  `[Service Caller]`, `[Dependent]`, `[Usable]`, `[Implementable]`, `[Event Participant]`; same
  Properties-only children and diagram shape) so no association changed, and the creator reaches it with
  Uses, now described as including an instance it creates. It holds Properties only for state other
  elements read; methods go in the comment. Named View Model, the user's choice. Rejected: "UI Model",
  whose API class would be `UIModelModel`; Store, which says shared; UI Service, which says stateless;
  and a Type-Definition, which implements none of the traits. In ArchitectElectron's User Interface
  designer, the 129 former UI Models that had been modelled as UI Services were converted in place
  (`convertTo`, same ids); the 19 modelled as Stores and 12 as Utilities were left, as shared state and
  stateless helpers are what those types are for.
- **Implementation and Secured are trait-filtered stereotypes with hand-written accessors.** A
  stereotype's Elements of Type targets list concrete types only, so core couldn't name a framework type.
  Both use Target Mode Filter by Function with `element.hasTrait(...)`: Implementation on
  `[Implementable]`, Secured on `[UI Element]`. Module Builder generates no accessors for a filter-mode
  stereotype, so `Api/UIStereotypeExtensions.cs` hand-writes get / has / try-get on `IHasStereotypes`,
  which serve core and framework elements alike. Verified at runtime with a test module's own type.
- **Compositions are drawn as tiles inside their source.** Each `[visual]` of Layout, Page, Dialog and
  Component nests an Element Visual Settings typed to the Composition association's target end, both
  directly and under its Region visual. The client hands association ends to a source's visual as model
  children, so each Composition renders as a tile in the host (or the Region) that composes it, as in
  ArchitectElectron's Front End designer. The same pattern is used by Services Event Interactions. Every
  position is computed: member rows stack in a fixed order (Property, Event Emitter, Component
  Operation), then the host's own tiles in a grid of 168px-wide columns, then the Regions. Change the
  header height, row height or column width in one place and the others must follow. `setType` resolves
  the target end only by id, not by its name.
- **Regions sit side by side in one row, in child order, sharing the host's width** (as the old
  ArchitectElectron Front End designer drew a Shell's Regions). Each Region's width is the host's
  width less gaps, split by weight `max(1, min(tiles, 4))`, so Regions resize with the host; the row
  is as tall as its tallest Region's tiles. When any Region would be narrower than one tile column
  (176px), the Regions stack vertically instead, each at the host's full width and as tall as its own
  tiles; the choice depends only on the host's width and tile counts, never on the Regions' own size,
  so it can't oscillate. Height doesn't follow the host's height because the hosts
  auto-resize to fit their children, which would feed back. The client only moves and resizes root
  visuals (`TypeVisual.isResizeable` is `parentVisual == null`); a child's position and size always come
  from its visual settings' scripts, so a Region can't be dragged inside its host. Each Region visual
  script recomputes the whole row (it sums the widths of the Regions before it rather than using
  `getPreviousVisual()`, whose previous sibling may be a tile); the four hosts carry identical copies.
  A Region's tiles wrap in 168px columns within the Region's width. Page, Dialog, Component and Region
  sort children "by type then manually", so Regions, and the Compositions in a Region, can be
  reordered in the tree; tiles are placed by `$index`, so the diagram follows that order. An Arrangement stereotype (Placement: New Row / Beside Previous; Content Direction:
  Wrap / Horizontal / Vertical) was tried during 2.0.0-pre.0 and removed because it didn't lay out
  reliably; Regions in existing models may still carry orphaned instances of it.
- **A Page's Route is optional and the source of truth when present.** It must start with `/` and uses
  `{param}` placeholders; framework modules may require it and translate the syntax. Route-parameter
  properties never rewrite it. The 1.x script that added constraints such as `{id:guid}` and removed
  unmatched placeholders was deleted.
- **Show Dialog was recreated here with new ids, not moved with its old ones (2.0.0).** The designer
  scripting API cannot create an element with a given id, and the only other route (copy and paste between
  Module Builder applications in the UI) wasn't available. The developer accepted new ids. Consequence:
  existing Show Dialog associations in users' models still resolve only through Intent.Modelers.UI.Core's
  definition, and while UI.Core is installed both modules offer a Show Dialog option. Retiring UI.Core's copy
  is a follow-up.
- **No migration for removed data (2.0.0).** Observed on a 1.1.6 model upgraded to 2.0.0-pre.0: the
  Software Factory runs over orphaned data with no errors; a Model Definition loads as a Contract and keeps
  its operations; Page, Dialog and Composable stereotypes stay on Components; Convert to type keeps Route
  and Title but refuses an element holding an orphaned child (a Component View) until it is deleted. Any
  designer edit that refreshes errors on a node carrying an orphaned advanced mapping throws
  "AdvancedMappingModelManager cannot be initialized without settings" (the change still applies), and the
  scripting API can't read or delete orphaned children. The release notes tell users to clear orphans.

## Invariants & Constraints
- **Proxy Operation signature compatibility is a drift-report rule, not a designer validation.** When a
  Proxy Operation calls a backend operation, parameters match by position, not name; a Contract matches a
  DTO when every Contract field exists on the DTO (by name, ignoring case), so a client may omit fields the
  route supplies; one Contract parameter may stand for the backend's scalar query parameters when its
  fields match them by name; the return type matches when it is the same DTO or a Contract whose fields all
  exist on it. A strict designer check would reject most real clients (eShop's), and a loose one adds
  nothing a drift report doesn't. Framework drift reports apply this rule, and the AI rules state it.
- **Consumers of the trait interfaces need `global using Intent.Modules.Modelers.UI.Api;`.** Module
  Builder emits implemented trait interfaces (`I{TraitName}Model`) by short name and never adds a using
  for their namespace, whatever the trait storage mode. The generated models here live in
  `Intent.Modelers.UI.Api` while the interfaces live in `Intent.Modules.Modelers.UI.Api`, which is why
  this module's `GlobalUsings.cs` exists. A framework module implementing a core trait needs the same.
- **Association visual scripts can't use `theme`.** The Uses line-colour script first referenced it and the
  visual failed to load with "theme is not defined"; it now uses the designer's default line colour.
  Publishes and Subscribes use a literal hex colour for the same reason.
- The Component Operation duplicate-signature invariant is retired (2.0.0): Component Operations have no
  parameters, so name uniqueness replaced it. Intent.Modelers.Services' `CONTEXT.md` still lists this
  module among the copies; removing that is a follow-up.

## Cross-Module Relationships
- **Intent.Modelers.Services** — design-time package reference only, so Call Service Operation can target
  backend Commands, Queries and operations and Properties can use DTOs. No `.imodspec` dependency.
- **Intent.Modelers.UI.Core, Intent.Modelers.UI.ServiceProxies, ModuleBuilder.AI.Modelers, Blazor /
  MudBlazor / Blazorise** — not updated for 2.0.0 and break or change against it; each is a follow-up.
  This module no longer detects or installs UI.Core or UI.ServiceProxies.
