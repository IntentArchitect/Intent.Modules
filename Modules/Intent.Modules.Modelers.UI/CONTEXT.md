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
  belongs in a framework module that extends this designer. View trees, controls, bindings, view mappings and
  library layout regions were deleted, not moved. The rejected alternative, splitting everything into
  extension modules with no model loss, is recorded in the `2026-11-06-neutral-modelers-ui-split` plan.
- **The Component Operation signature came back (2.0.0 development).** 2.0.0 first made Component Operation a
  signature-less named action and UI.Core re-declared Parameter, Return and Invocation over the same element
  type. That put the three things every generated operation method needs — its return type, its parameters and
  its invocations — behind a module `Intent.Blazor` cannot reference, because D6 uses "UI.Core is installed" as
  its component-library marker (`TemplateHelper.ShipsAppCss`). A method signature is a concept every UI stack
  has, so it clears the "generic concepts only" bar: Parameter, Return, Invocation and the three mappings
  Invocation cannot work without (Invocation Mapping, Call Service Mapping, Call Service Response Mapping) now
  live here, with the four Mappable Elements Packages they walk. The mappings that bind *controls* — View
  Binding, Open Dialog Mapping, Navigation Mapping — stay in UI.Core, which still extends the relocated
  mappable trees through its own Mappable Elements Package Extensions, so the dependency keeps pointing
  inwards. The relocation preserved every id, so existing models bind straight through; the designer scripting
  API cannot create an element at a chosen id, so this was done by moving the metadata files themselves.
- **Add Parameter targets Common Types' Parameter (`c26d8d0a…`), not Services' (`00208d20…`).** Both 1.x and
  UI.Core's extension wired it to the Services Parameter while real models (ProductApp) held Common Types
  Parameters, so `Parameters` returned an empty list and Add Parameter created a type unlike the ones already
  there. `c26d8d0a…` is what Proxy Operation and Event Emitter already use in this designer, and it needs no
  dependency change.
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
  `SectionOutlet`, and WPF Prism / VS Code regions. Only a Region may compose a Page (a tab host
  or outlet); a Component or Page composing a Page directly is invalid. A Dialog may be composed
  directly into the Layout, Page, Dialog or Component that declares it (see the decision below). ArchitectElectron's Panel maps to a
  Composition from a Region, whichever of View or Page it places; its label and activity-bar metadata are
  the core Entry stereotype on that Composition's end (below). Named Region rather than Slot because the name reaches the API
  (`RegionModel`, `[Region Host]`); renaming it later is another breaking change.
- **A Dialog is composed into the element that declares it, as well as opened with Show Dialog
  (2026-12-01, the developer's decision).** Stacks place dialogs three ways: declared inline in a
  host's markup (React `<Dialog open>`, Vue `<v-dialog>`, an inline MudDialog, a WPF Popup), opened
  from code through a dialog service (`MatDialog.open`, `IDialogService.Show`), or rendered into a
  modal outlet or portal target. Only the last is "in a Region", yet the earlier rule allowed a Dialog
  only there, which forbade the commonest case. Now the Composition Target End's Validate Function
  restricts only Page to a Region. Show Dialog still says who opens the Dialog; Composition adds where
  it is declared, and only for inline or outlet-hosted dialogs. The AI rules on Composition, Dialog and
  the designer say so. Rejected: replacing Show Dialog with Composition for inline dialogs, which would
  lose who opens it, and leaving Region-only, which misdescribes declarative stacks.
- **The 1.x named layout regions are converted to Region by the 2.0 migration, keeping name and id.**
  `Layout Header`, `Sider`, `Body`, `Footer` and `Profile Menu` were deleted here and re-declared by
  UI.Core 2.0, so an upgraded model still *loads* — but `LayoutModel.Regions` only returns Region
  children, so every 2.0 consumer saw an upgraded Layout as having **no regions at all**. That silent
  emptiness, not an orphan, is what the migration fixes. The name is deliberately not rewritten: a
  region is already named "Header", and a Region is by definition a user-named placement point, so the
  name carries exactly what the element type used to. Keeping the id keeps Compositions, View Bindings
  and diagram visuals resolving. The ids live in `Migration_02_00_00_Pre_00.Ids.LegacyLayoutRegionTypeIds`
  and are guarded by a test, because 2.0 defines none of those types — a typo there cannot fail loudly,
  it just leaves the region behind.
  **The consequence for framework modules: which region this is is now a *name*, not a type.** A module
  that generated one file per `Layout Header` must match on the name instead, and nothing stops a user
  renaming a region. Intent.Blazor is the first to need this; it previously planned to declare private
  copies of the four region models to keep compiling, which this removes the need for.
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
  and their Preferences needed them. Actions and getters are not modelled: they are behaviour, written from
  the comment. (Component Operation was reasoned about the same way until its signature came back — see the
  decision above.) UI Service, Utility and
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
  elements read; methods go in the comment. Named View Model, the user's choice. (Extended by the decision below: a
  View Model is now also a Show Dialog source.) Rejected: "UI Model",
  whose API class would be `UIModelModel`; Store, which says shared; UI Service, which says stateless;
  and a Type-Definition, which implements none of the traits. In ArchitectElectron's User Interface
  designer, the 129 former UI Models that had been modelled as UI Services were converted in place
  (`convertTo`, same ids); the 19 modelled as Stores and 12 as Utilities were left, as shared state and
  stateless helpers are what those types are for.
- **Show Dialog and Navigation are drawn from the screen whose scope does them (2.0.1, 2026-12-16, the developer's
  direction).** In ArchitectElectron 20 Dialogs are opened by a View Model a screen creates, most often a tree node's
  context-menu action (`AdvancedMappingDialog.instance.open(...)`). Which operation or View Model of a screen opens a
  Dialog or moves to a Page is rarely what a reader wants; the screen's links should show the scope of what it does.
  So the Show Dialog, Navigation, Composition, Component Operation, View Model and designer AI rules draw both from the
  Layout, Page, Dialog or Component they happen in, whichever of its own code, its operations or the View Models it
  uses does it, and say not to model a Component Operation just to hold one. The drift engine reads such a link across
  that whole scope, the View Models reached through Uses and the classes each inherits from included. View Model is
  also a concrete Show Dialog source type beside Component Operation, with a Show Dialog option on its context menu,
  for a View Model no screen uses. Rejected: drawing it from the View Model whose own code opens the Dialog (this
  version's first take), which took the dialogs off the screens that show them; giving View Model the `[UI Element]`
  trait, which would also make it a Navigation and Composition source and securable; and a new opener trait on the
  source end, which every UI element type and every framework module's types would have to implement for no other
  gain.
- **Implementation and Secured are trait-filtered stereotypes with hand-written accessors.** A
  stereotype's Elements of Type targets list concrete types only, so core couldn't name a framework type.
  Both use Target Mode Filter by Function with `element.hasTrait(...)`: Implementation on
  `[Implementable]`, Secured on `[UI Element]`. Module Builder generates no accessors for a filter-mode
  stereotype, so `Api/UIStereotypeExtensions.cs` hand-writes get / has / try-get on `IHasStereotypes`,
  which serve core and framework elements alike. Verified at runtime with a test module's own type.
- **Secured and Unsecured mirror Intent.Metadata.Security (2026-12-01, the developer's request).** Before this
  the designer had only Secured, on elements, so a public page under an app-wide default (a login page) had
  no way to say so, and a whole area could be secured only element by element.
  - Unsecured is this module's own stereotype, with no properties and one application per element. Secured
    keeps its id and its free-text Roles and Policy, so existing models and Intent.Blazor's reading of them
    are unchanged.
  - Both target `[UI Element]` types, Folders of a User Interface package, and the User Interface package.
    The Folder type is Common Types' shared `Folder`, the same one the Services designer uses, so the filter
    checks `element.getPackage().specialization === "User Interface Package"`; without that, these
    stereotypes would be offered on Services folders beside Metadata.Security's own. The Services-folder
    case is untested: no application to hand had both designers' folders.
  - The effective rule is Metadata.Security's `SecurityModelHelpers.GetSecurityModels`, not Ocelot's
    closest-wins `IsUnsecured`: read the element, its folders and its package outwards, collect every
    Secured, stop at the first Unsecured, and error on both at one level. It is implemented once, in
    `Api/UISecurityExtensions.cs` (`GetSecurity()` returning `UISecurity`), so framework modules don't each
    re-implement the walk, with unit tests in `Intent.Modules.Modelers.UI.Tests`. Requirements are
    innermost first; a requirement with no roles and no policy means "signed in".
  - The result is three-state: Secured, Unsecured, or Unspecified. Unspecified means the model is silent and
    the framework module's default (such as a "secured by default" setting) decides; it is not the same as
    Unsecured.
  - Rejected: depending on Intent.Metadata.Security and extending its stereotypes to UI types, as
    Metadata.Security does for API Gateway Routes. Its Secured has Security Roles and Policies lookups that
    live in the Services designer's Security Configuration, which a User Interface package can't reference,
    and Intent.Blazor already reads this module's Secured by id.
  - Not mirrored: Metadata.Security's `+` in Roles (AND groups of roles). Apply Secured more than once
    instead.
- **Compositions are drawn as tiles inside their source.** Each `[visual]` of Layout, Page, Dialog and
  Component nests an Element Visual Settings typed to the Composition association's target end, both
  directly and under its Region visual. The client hands association ends to a source's visual as model
  children, so each Composition renders as a tile in the host (or the Region) that composes it, as in
  ArchitectElectron's Front End designer. The same pattern is used by Services Event Interactions. Every
  position is computed: member rows stack in a fixed order (Property, Event Emitter, Component
  Operation), then the host's own tiles in a grid of 168px-wide columns, then the Regions. Change the
  header height, row height or column width in one place and the others must follow. `setType` resolves
  the target end only by id, not by its name.
- **Every drawn element type shares one card layout.** This covers each top-level `[visual]` and the
  Service, Command, Query and Diagram visuals under the Diagram's `[diagram]` settings. Each has the same
  draw children, in this order: Outer Rim, Body, Header Band, Header Divider, Outline, Symbol, Header
  Wash, Title, Type, an optional detail text, and Stereotype Icons. Only the accent colour differs per
  type. The Page visual is the template: the other visuals were built by copying its expressions and
  swapping the accent, so change the Page card first and copy from it.
  - The look ("Glow", chosen from mockups) is a neutral body (`#0d1117` / `#ffffff`). The accent appears
    only as translucent `rgba(acc, …)`: the band at .07, the divider at .3, the outline at .5 dark / .55
    light, an Outer Rim, and the Header Wash, a gradient text box behind the title. Each
    expression starts `const acc = theme.isDark ? "<dark rgb>" : "<light rgb>"`.
  - The outline and Outer Rim copy Intent Architect's own focus ring (the AI chat composer's
    `.ai-chat-host .ai-chat-input:has(textarea:focus)` in the ElectronClient's `ai-chat.less` and
    `dark-theme.less`): a border at 50% / 55% plus a solid 3px halo flush against it at 14% / 12%. The
    rim is a 3px-wide stroke 1.5px outside the edge (radius 7.5), so it reads as that halo. An earlier
    1px rim 3.5px out with a gap looked like a second outline rather than a glow. The composer's soft
    drop shadow is not copied: path draw settings have no blur.
  - A simpler card was tried and rejected by the developer: no Header Band, a 36px header with a 24px
    icon, a quieter «type», a `#161b22` dark body and radius-8 corners (radius 6 on tiles and Regions),
    first without the Outer Rim and then with it restored. Without the rim every type looked alike and
    bland; with it the card still did not work for the developer, so every part was reverted to the
    card described here. The rim makes every card look selected, and visual scripts get no selection
    state, so it cannot be limited to the selected card; the developer keeps it regardless.
  - The Header Wash spans the whole header from x+1, over the icon, and is a
    radial glow from the top-left corner, `ellipse 60% 120% at 0 0`, as if lit from the icon, in both
    themes (peak .13 dark / .14 light). It was a horizontal fade that
    started after the icon and peaked a little way in, which in light mode drew a blob in the middle
    of the name. The developer chose the top-left glow from mockups over a top-right glow (which left
    a smudge where the bottom mask starts), a top-down sheen and no wash, then asked for dark mode to
    match.
  - Page uses Intent Architect's brand blues, the same colours as the AI chat composer's ring and Send
    button: Electric Blue `9,196,255` (dark) and Azure `0,112,192` (light). The developer chose this,
    and chose to leave the other types at their toned-down brightness, not to re-match them to Electric
    Blue: Page reads slightly brighter in dark mode (L 0.77).
  - Every other accent keeps its type's hue but takes the OKLCH lightness and chroma of that former
    Page blue: L 0.71, C 0.14 in dark and L 0.55, C 0.22 in light. Chroma is reduced only where the hue
    can't reach it in sRGB. The neutral types (Layout, Diagram, Utility) keep their own low chroma. The
    first pass used each type's Tailwind 400/600 shades at Page's opacities. Amber, lime, green and cyan
    sit near L 0.80–0.85 against blue's 0.71, so Contract, View Model, Store and UI Service glowed
    noticeably harsher than Page. A new type's accent must be matched the same way, and its hue kept
    clear of Electric Blue's (about 229° dark, 250° light).
  - Exceptions to that rule, chosen by the developer from mockups: at L 0.71, yellow and orange turn
    brown on the dark body (Contract read as mustard), so Contract is Sand `211,185,151` / `136,108,74`
    (OKLCH L 0.80, C 0.055). Warm hues need more lightness than cool ones to read as their colour
    (about L 0.78–0.80 dark, 0.60 light); give a new warm accent the same treatment.
  - Hues are grouped by family, so related types read as related: Views are blues and purples (Page
    `9,196,255` / `0,112,192`, Dialog indigo `128,156,252` / `68,93,235`, Component violet, Layout
    orchid `199,132,220` / `161,53,191`); State is warm (Store amber `232,170,78` / `171,115,2`, View
    Model gold `218,188,67` / `151,126,5`); Logic is green (UI Service `86,187,113` / `5,135,61`,
    Utility olive `142,176,99` / `90,126,27`), with Behaviour tangerine `249,146,98` / `198,81,2` as the
    one exception (below);
    Integration is cyan (Proxy teal `15,185,186` / `6,129,129`, beside the Services cyan); Events are
    red-pink (App Event rose, Background Process raspberry `228,122,175` / `195,25,130`). Contract Sand
    and Diagram grey stay neutral. The developer chose this from a mockup over the individual picks
    (which had Dialog teal, Store green, UI Service Apricot, Layout Silver and Proxy in Page's former
    blue, so hue said nothing about the kind of element) and over changing only Layout to gold. Known
    trade-offs: Store and View Model are close in dark mode, and in light mode Dialog indigo sits near
    Page and Component. A new type takes a hue inside its family, clear of its neighbours.
  - Behaviour left the green family (2026-12-01, the developer's request): its sea green sat between
    UI Service and Proxy teal (OKLab ΔE 0.054 and 0.052) and was hard to tell from UI Service at a
    glance. The green family has no room for a third distinct green between Utility olive and Proxy
    teal, so it moved to the hue furthest from every other accent, tangerine at OKLCH h 45°, with the
    warm-hue lift above (dark L 0.76, light L 0.58). Its nearest neighbour is now Store (ΔE 0.072 dark,
    0.087 light). The icon's gradient (`#fdba74` → `#ea580c`, stroke `#c2410c`) changed with it, in both
    `resources/behaviour.svg` and the base64 tree icon.
  - An element type's icon must not reuse a glyph another designer already gives a different meaning.
    Each icon's SVG is used twice, as the card icon (`resources/*.svg`) and, base64-encoded, as the
    element's tree icon (Settings → Icon), so a change to one must be made to both.
    - View Model's blue cube is now a white window resting on a gold card ("a view backed by
      state"), because the cube is Operation's glyph in the Services, Domain and Service Proxies
      designers (and close to Type-Definition and Value Object). The developer picked it from eight
      drawn options. Rejected: a sync-badged window and a view–node–cylinder triad (illegible at
      16px), slider knobs (applied briefly, then dropped by the developer), a VM monogram, a toggle
      (reads as a setting), a pulse line (reads as monitoring) and an eye (reads as visibility).
    - Utility's orange wrench is now an olive toolbox, because the wrench is the Property /
      Attribute / DTO-Field glyph. The developer chose it over an ƒ function tile.
    - Contract is Domain's Data Contract glyph (outlined boxes joined by an elbow) in Contract sand
      `#9a7a50`, a deliberate family resemblance: both are DTO-shaped classes for different purposes.
      It was a blue copy of the Domain Class glyph, which says "entity". Data Contract's icon is a
      64px PNG, so the SVG is traced from its pixels. Rejected: the same glyph with sand-gradient
      boxes, a sand `{…}` page (the Services DTO glyph in another colour), a schema card, a
      key/value tile and a sealed document.
    - Known overlaps the developer chose to leave: App Event's bolt is Domain Event's in another
      colour, Event Emitter matches the Eventing Package icon, and Navigation / Show Dialog and
      Composition / Uses share icons.
  - The icon is a plain 28×28 Symbol with no tile. Line 1 at (x+46, y+4) is `«` + `element.specialization`
    + `»` (Type, 10.5px in the accent); line 2 at y+19 is the name (Title, 13px 600), the order the
    Services designer's Command card uses (the user asked for it from a screenshot of one). Line 3 at
    y+36 is the detail in 11px monospace: a Page's Route, a Proxy's Base URL, or the verb and route of a
    Command or Query with Http Settings on a UI diagram (a draw named Http Route). It is hidden when
    empty. The detail used to sit beside the «type» on line 2.
  - Text was cut off when the Route sat beside the name, because auto-resize only grows a box to fit
    the text boxes that are visible, and a fixed `w - 70` width never grows. So each text's Width is
    computed from its content (name × 7.4px, type × 6px, detail × 6.6px) plus 28px kept clear for
    Stereotype Icons. The card then widens to fit.
  - The header is 40px, or 54px on a Page, Proxy, Command or Query card when its detail line shows. The
    detail check is repeated in each such card's Header Band, Header Divider, Header Wash height
    (`hdr - 5`), Symbol Y (`(hdr - 28) / 2`), Stereotype Icons Y (`(hdr - 18) / 2`) and, on Page and Proxy,
    in every child visual's `hdr` (member rows, tiles, Regions, Proxy Operation rows), reading
    `parent.element` there. Change the detail condition in all of them together. Every Header Band and Divider lists that visual's member-row types in a
    `kids` check. With no members, the band covers the whole card and the divider is hidden, so a card
    with no members has no empty strip at the bottom. A card that still auto-sizes to just its header
    also falls back to the full rounded band once `h <= hdr + 2`.
  - Member rows are 22px. Rows on non-host types start at `parent.y + 46 + $index * 22`. Host rows
    start at `40 + 6`, so they line up the same way. The tile Y and the Region X, Y, Width and Height
    formulas on Component, Dialog, Layout and Page offset by `rows * 22 + (rows ? 6 : 0)`. A row-height
    change must move all of these together, or tiles and Regions overlap the last rows.
  - Proxy Operation rows (on a Proxy) and Services Operation rows (on a Service card) are the exception:
    they are `22 + 14` tall when they carry an HTTP verb (HTTP Request on a Proxy Operation, Http Settings
    on a Services Operation), so they stack with `getPreviousVisual()` (as the Services designer does)
    rather than `$index * 22`. The HTTP line sits above the signature: the verb in the `keyword` class
    and the quoted route in `function`, in 10px Helvetica as the Services designer has it (a monospace
    route line read as dense and heavy next to it, so the user found it less readable). A Services route joins the service's
    Http Service Settings Route and the operation's Route with `/`, path to path, and appends any query
    string after them (2026-12-01): each route is split at `?`, the paths are joined, and the two queries
    follow joined with `&`, so `api/catalog?api-version={version}` + `items` shows
    `api/catalog/items?api-version={version}`. It used to join the whole strings, putting the operation's
    path after the query. An operation route starting `~/` ignores the service route, as ASP.NET does.
    Metadata.WebApi's `HttpEndpointModelFactory.GetRoute` still joins whole strings, so the real endpoint
    route of such a model is still wrong there (a follow-up; a `?` in a route template is also not valid
    ASP.NET). The Services designer's own
    expression does not: `a ?? "" + "/" + b` binds as `a ?? ("/" + b)`, so it drops the operation's
    route whenever the service has one. Proxies and Services hold no other row types, so nothing else
    is offset by their row heights.
  - That Service card row stays on Common Types' `Operation` type, even though a Service's children are
    Services Operations. Retyping it to the Services Operation's id (which this module's Component
    Operation type shares, under a different name) made every Service card on a UI diagram header-only:
    the row is matched on the type name `Operation`, not the id. Do not "correct" the type again.
  - Property and Event Emitter rows have two columns: the name on the left, and on the right
    `typeReference.display`, right-aligned in 11px monospace and hidden when the row has no type.
    A Contract's Property rows are the exception: one Text draw writes `name: type` inline, with the
    type highlighted and clickable, and no separate Type draw. The user asked for this so a Contract
    reads like the Domain designer's Data Contract, since both are DTO-shaped. Store, View Model and
    App Event Property rows and Page, Dialog and Component Property rows keep the right-aligned type.
    Nothing follows the type because Property has no constraint stereotype (only traits such as
    Bindable, Query Parameter and Route Parameter), unlike a Data Contract attribute's limitations;
    nullable and collection markers already come through `typeReference.display`.
    Operation rows (Component Operation, Proxy Operation and the Services Operation) have one column,
    the whole signature written the Services designer's way: `name(param: type, …): ReturnType`, or
    `: void` when there is no return type. A Component Operation's type reference is Optional, so its row
    ends in its Return Type when one is set and `: void` otherwise, the same as the other two.
    The user asked for this format, which replaced an earlier right-hand return-type column
    on operations. The signature is built in the Text draw rather than taken from the display function,
    so it can be highlighted. Both kinds of row are 12px Segoe UI in a neutral colour, at x+46 under the
    card's name, ending in an ellipsis, except on Proxy and Service cards. There the signature sets no
    font or colour, so it takes the diagram's default text font, size and bright text colour, as the
    Services designer's signature does: the user found the smaller, dimmer 12px text less readable than
    the Services designer's. Component Operation rows keep 12px because they share a card with 12px
    Property and Event Emitter rows; Proxies and Services hold only operations.
  - Rows use the Services designer's syntax-highlighting classes (the user asked for parity with it):
    the Text and Type draws return segment arrays (`{ text, cssClass, targetId }`) rather than strings.
    Parameter names are `muted`. Types, including return types and `void`, are `keyword` when they are
    primitives (no `typeId`, or a Type-Definition) and `typeref` otherwise, with `targetId` so a click
    navigates to the type. The draw's inline `color` only colours the unclassed segments, such as the
    name and the brackets, when there are several. A draw that returns a single segment gets its whole
    Style inline on that segment, so its `color` would beat the class: the Type, Route and Base URL
    draws therefore set no `color` and take theirs from the class. A Page's Route and a Proxy's Base URL
    use the `function` class, so routes look the same everywhere. The row icon (16px, x+16) is centred
    under the 28px header icon, so the card has one left edge. Event Emitter rows use `event-emitter.svg` (the tree icon's bolt), not
    `method.svg`, so they aren't mistaken for operations.
  - Odd rows get a faint inset Zebra fill (3.5% white or slate), counted across the whole card on host
    types, so the stripes don't restart at each group. The first Event Emitter and the first Component
    Operation row on a host get a Group Separator hairline when rows of another group come before them.
    Both need the same `before` count as the host row Y. The separator runs the card's full width, like
    the Header Divider: it was inset 12px, which the developer saw as a line that stopped short, at a
    different inset from both the divider and the 8px zebra. A host also draws a Tiles Divider, the same
    neutral full-width hairline, midway in the 6px gap between its last member row and its tiles or
    Regions, when it has both; without it a chip or tile under the rows looked detached from the card.
    It repeats the shown-Uses literal, so it changes with the others. The user asked for this row treatment in their
    mockup brief (name left, muted monospace type right, zebra rows), later changed for Contracts only
    (see above).
  - Each card's Title Width also covers its widest member row (left text × 6.5px + type × 6.6px +
    32px), because auto-resize only grows to fit visible text boxes, and the row texts take their
    widths from the card. A long signature would otherwise be cut off rather than widen the card.
  - Type uses the specialization name, so a framework type sharing a visual still shows its own name.
    The foreign Service, Command and Query visuals keep their default display text; it carries the
    operation signature.
  - **Inside the card means "part of"; a line means "depends on" (2026-12-01, the developer's
    decision).** A card shows what the element is made of: its Regions, the Components, Pages and
    Dialogs it composes, and the View Models it creates. Everything else a card uses (Store, UI
    Service, Utility, Behaviour, Proxy, and any framework type that implements `[Usable]`) is shown
    only by the Uses line between the two cards. The test is framework-agnostic: composition is
    rendering inside, in every stack's view tree; a View Model is created with `new` and owned by its
    creator. Imports, injections and hook calls of a shared module are not containment.
    - Behaviour was drawn inside too until later on 2026-12-01, when the developer removed it: a
      Behaviour is defined once and applied in many places, so it reads as a dependency more than a
      part. Its line keeps the link. Drawing them inside implied ownership or copies (a Store used by
    ten Pages drew ten tiles, though Store by definition says shared), drew the dependency twice
    (tile and line), and grew every card with its dependency count.
    - Superseded: every Uses target was first drawn as a dashed tile (the user's earlier request that a
      card show what it is made of), with Proxy alone excluded. Excluding Proxy but not UI Service had
      no conceptual basis: both are an injected or imported module.
    - Layout, Page, Dialog and Component each nest a `Uses Target End Visual` that shares one grid
      with the Composition tiles, in tree order. Both tile visuals number themselves by walking
      `getPreviousVisual()` and counting the tiles before them, because previous visuals follow the
      element's children (tree) order and the client re-sorts them when an item is moved in the tree.
      `getChildren(...)` must not be used for order: for association ends it comes from a map in load
      or creation order, so the first attempt drew SubmitCheckout first while the tree listed it last.
      `$index` is in tree order but counts hidden Uses, which would leave gaps. In the walk an end's
      `element.specialization` is its association's type ("Composition", "Uses"), not the end's type.
    - Which Uses targets are drawn is one literal, `["View Model"]`, repeated in every
      tile X/Y walk, the Uses visual's own position, size, Tile and Name conditions, the Header Band /
      Divider `kids` check and every Region `n0`. Change it everywhere at once by replacing text across
      the four hosts' visuals, never one copy.
    - A visual matches an association-end type, not the target's type, so a hidden Uses still gets a
      child visual. Its draws are conditioned off and it is parked inside the header's top-right corner
      (`const hidden = …`), because child visuals are at least 30×30 and a box outside the card would
      widen it. It may still take clicks there. Store, UI Service, Utility and Behaviour had icon draws
      in the tile; they were deleted rather than left conditioned on a type that is never drawn.
    - The View Model tile is solid, like a Composition tile: dashes mean a dependency, and an owned
      View Model is not one. (When Behaviour was still drawn, two pill shapes were tried for it and
      rejected before it was drawn as a plain tile, then removed.)
    - The client adds a child visual for every model child that has child visual settings, on every
      diagram; there is no per-diagram "show inside" toggle. The used element can still be added on
      its own, and the Uses line runs between the two element cards: association lines attach by the
      ends' type ids, never to the end's tile.
  - Composition tiles and Regions don't get a «type» line. Tiles take an accent from the composed
    element's type (Page blue, Dialog indigo, otherwise Component violet), with a flat `rgba(acc,.10)`
    fill and a `rgba(acc,.55)` outline behind the 600-weight name. There is no solid fill or accent bar,
    so a tile reads as part of the card that holds it. Tiles had a gradient Wash like the card header.
    It was dropped because at 30px tall it read as noise, and the fill went from .07 to .10 to make up
    for it.
  - A Dialog tile adds a Dialog Frame, an inner outline 3px in at `rgba(acc,.4)`, so it reads as a
    window. At a 7–10% fill, Page Electric Blue and Dialog's accent were hard to tell apart without
    looking at the icon (teal at the time; the indigo of the families palette is no further from Page
    in light mode). Moving the two hues apart was rejected because the accents were picked by the
    developer from mockups. Lines are not an option either: dashes already mean a dependency or a
    Region.
  - A Dialog tile is also drawn floating (2026-12-01): a dialog opens over its host rather than in
    its layout, so a flat tile in the grid misdescribed it. The tile, Dialog Frame and an opaque Dialog
    Body (the card's body colour, so the shadow doesn't show through the translucent tint) are inset
    3px from the right and bottom, and a Dialog Shadow fills that 3px offset. The shadow is drawn
    inside the 30px tile box, not outside it, because nothing shows that a child visual's draws are
    not clipped to its box. Path draws have no blur, so the shadow is a flat offset fill
    (`rgba(0,0,0,.55)` dark / `rgba(15,23,42,.16)` light). Shadow and Body must stay the first two
    draw children: draw order is child order.
  - Regions are a solid `rgba(slate,.35 / .3)` hairline with a faint `rgba(slate,.05 / .04)` fill and
    a 10px uppercase 600-weight muted label. They used to be dashed with a strong grey outline, but once
    Uses lines became dashed, a Uses line crossing a Region was easy to mistake for its edge.
  - Matching the user's request, the earlier centred icon-symbol look (a big icon with the name below)
    was removed from Store, View Model, UI Service, Utility, Behaviour, Background Process and Proxy.
  - Lines spread along a card's edges instead of meeting at one point (the user's request: where
    several associations joined, the midpoints were unreadable). Every top-level card visual (the 17,
    the foreign Service, Command, Query and Diagram included) has `Anchor Spread` = `Even` and
    rounded-box `Anchor Segments` with `r = 8`. That's the card's corner radius, so lines stay off the
    corners. This needs Module Builder 3.21.1 or later to model, and a client that reads segments; older
    clients ignore both and keep the edge midpoints. The eight Composition Target End (tile) visuals
    spread the same way with `r = 4`, their corner radius. They keep their deprecated four-side
    `Anchor Points` so older clients still attach at the midpoints. The member-row visuals keep their
    left/right points, written as `[p, p]` segments by Module Builder's migration.
  - The Composition source diamond is 12px long and 10px wide (`l 5 6 l -5 6 l -5 -6 Z`), filled
    black. Its Navigable Indicator starts at `m 0 12` to sit just past it. The client turns an end
    marker perpendicular to the card edge and draws it over the line. A Curved line leaves the edge at
    the same angle but bends over its first ~15px when the far end is offset.
    - The earlier 15px-long diamond let the line show through its side instead of its tip.
    - A 10px by 7px diamond fixed that but looked thin next to the arrowheads, so it is now as wide
      as they are (10px).
    - It stays black, unlike the other end markers, which are filled in their line's colour. A black
      diamond means composition in every Intent Architect designer, the Domain designer included, and
      the user chose that cross-designer convention over matching the line's colour.
    - Keep end markers on Curved lines short. If the diamond is resized, move the Navigable
      Indicator's `m 0 <length>` with it.
  - Lines follow one vocabulary (the user asked for a slicker canvas; the old lines used five dash
    patterns, three arrowhead shapes and colours unrelated to the cards).
    - A line takes the accent of the card it lands on: Navigation `#0ea5e9` (Page), Show Dialog
      `#6366f1` (Dialog indigo), Call Service Operation `#06b6d4` (Service), Publishes and Subscribes `#e5486b`
      (App Event). Composition and Uses are slate `#94a3b8`, because they land on every kind of card.
      Every colour is one literal for both themes, a mid-tone between the card's dark and light
      accents, because association visual scripts have no `theme` (see Invariants).
    - Dash means the kind of relationship: solid for structure and flow (Composition, Navigation,
      Show Dialog), `6,4` for dependencies (Uses, Call Service Operation), `2,4` for App Events.
    - Every arrowhead and navigable indicator is `l 5 10 l -5 -2.5 l -5 2.5 Z` filled in the line's
      colour; every source marker is an 8px dot (`a 4,4 0 1,0 0,8 a 4,4 0 1,0 0,-8 Z`) filled in it.
      A hollow circle in the canvas colour was rejected: it needs `theme`.
    - Uses is the most frequent line, so it is the quietest: slate, width 1.
    - Each target end's Primary Label shows the end's name only when it doesn't end with the target
      element's name (case-insensitive). Derived names (`UsesCart`, `NavigateToCartPage`, a Call
      Service end named after its operation) are hidden; a hand-written name still shows.
    - Subscribes has `Reverse Flow Direction` on, so an App Event added to a diagram is placed left of its subscriber and the diagram reads left to right: the event
      flows into the element that reacts to it. Publishes keeps the default (event right of the
      publisher), which already reads left to right. Only placement changes; the arrow still points
      at the App Event, as the association's target end.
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
  The same layout code is also copied into the X, Y, Width and Height (and Default Size) expressions,
  which differ only in their final `return`. Module Builder offers no shared function that visual
  expressions can call (checked against 3.21.1's stereotype definitions), so the copies stay. Change
  them all in one script, by replacing text across every Region visual, never one copy by hand.
  A Region's tiles wrap in 168px columns within the Region's width. Page, Dialog, Component and Region
  sort children "by type then manually", so Regions, and the Compositions in a Region, can be
  reordered in the tree; tiles are placed by `$index`, so the diagram follows that order. An Arrangement stereotype (Placement: New Row / Beside Previous; Content Direction:
  Wrap / Horizontal / Vertical) was tried during 2.0.0-pre.0 and removed because it didn't lay out
  reliably; Regions in existing models may still carry orphaned instances of it.
- **A Page's Route is optional and the source of truth when present.** It must start with `/` and uses
  `{param}` placeholders; framework modules may require it and translate the syntax. Route-parameter
  properties never rewrite it. The 1.x script that added constraints such as `{id:guid}` and removed
  unmatched placeholders was deleted.
- **No default Route on a new Page (2.0.0).** The on-created macro and its "New Page Default Route Script",
  which built a kebab-case web route from the folder path and page name, were deleted. A guessed URL is
  wrong for modelling existing code (on ArchitectElectron it produced `/agents-shell/state` and
  `/auth/login` against the real `/agents` and `/login`) and for screens with no URL. A web framework
  module that wants defaults adds its own on-created macro to Page through an element extension, in its
  own route convention; on existing code the Page AI rules say to replace any default with the route the
  code uses. Rejected: a suggestion or setting in this module, since the convention is per framework.
- **Show Dialog was recreated here with new ids, not moved with its old ones (2.0.0).** The designer
  scripting API cannot create an element with a given id, and the only other route (copy and paste between
  Module Builder applications in the UI) wasn't available. The developer accepted new ids. Consequence:
  existing Show Dialog associations in users' models still resolve only through Intent.Modelers.UI.Core's
  definition, and while UI.Core is installed both modules offer a Show Dialog option. Retiring UI.Core's copy
  is a follow-up.
- **No migration for removed data (2.0.0).** Observed on a 1.1.6 model upgraded to 2.0.0-pre.0: the
  Software Factory runs over orphaned data with no errors; a Model Definition loads as a Contract and keeps
  its operations; Page, Dialog and Composable stereotypes stay on Components (superseded: the 2.0.0-pre.0
  Version Migration now retypes those Components to Page or Dialog and removes the Dialog and Composable
  stereotypes, so this held only before it was written; the README and release notes said otherwise until
  2026-11-26, which led Intent.Blazor.Authentication to write a redundant migration); Convert to type keeps Route
  and Title but refuses an element holding an orphaned child (a Component View) until it is deleted. Any
  designer edit that refreshes errors on a node carrying an orphaned advanced mapping throws
  "AdvancedMappingModelManager cannot be initialized without settings" (the change still applies), and the
  scripting API can't read or delete orphaned children. The release notes tell users to clear orphans.
- **A 1.x Blazor application without UI.Core is not a supported upgrade (2026-11-27, developer decision).**
  Modelers.UI 1.1.6 defined View Binding and Navigation Mapping itself, and published Intent.Blazor 2.1's
  template content gives the layout a View Binding mapping. Only MudBlazor 2.1 brought UI.Core 1.0.4, so a
  1.x Blazor application without MudBlazor upgrades to 2.0 without UI.Core. That leaves the mapping with no
  definition, and every edit touching the layout throws the error above (E2E matrix finding F4, reproduced
  on E02, E08 and E10). Upgrading such an application is out of scope. Rejected: making Intent.Blazor 3.0
  depend on UI.Core, and a migration deleting the orphaned mappings where UI.Core is absent.

- **Supported client range is `[5.1.0-a, 6.0.0-a)` (2026-11-30).** The SDK (3.11.0) alone allows
  4.5.18, and 2.0 first declared 4.6.0. It was raised to 5.1.0 for three reasons:
  - **The 1.x → 2.0 migration.** It takes an injected `IPersistenceLoader` and uses
    `Intent.Persistence.V2`, the pattern only proven on 5.x clients.
  - **The interoperability rules.** They install Blazor 3.0, MudBlazor 3.0, Authentication 3.0,
    FluentValidation 2.0 and UI.Guardrails.Contracts, all `[5.1.0-a, …)`, so on an older client
    the upgrade of any app with those modules would fail anyway.
  - **No testing below 5.5.** Nothing was ever tested on an older client.

  Intent.Modelers.UI.Core 2.0 and Intent.Blazor.HttpClients 5.0, which depend on this module, carry the
  same floor. Rejected: keeping 4.6.0, which is safe only if verified on a 4.6 client.

- **Interface-sourced members are marked on `Component` and `Contract` cards** (2.0.1, user choice "option b"
  2026-12-11, interface-modeling work item). This uses the same pattern and geometry as Intent.Modelers.Domain,
  whose `CONTEXT.md` has the reasoning. Only the `Property` and `Component Operation` rows under `Component`, and
  the `Property` row under `Contract`, draw the steel lollipop. The same row types appear under other cards, which
  cannot implement an interface, and those are left alone. On a Component `Property`, the right-aligned `Type`
  column moves left with the Text. `Event Emitter` is not synced from interfaces, so it has no mark. Each card shows
  `: IFirst +N` after the name.

## Invariants & Constraints
- **A Component Operation's children are sorted manually, never by type (2026-11-30).** Their tree order is
  persisted as each child's and association end's `<order>`, and framework modules turn it into statement
  order: Intent.Blazor's `GetProcessingActions` emits Invocations, Call Service Operations, Navigations and
  Show Dialogs in exactly that order. Under "By type then manually" the designer grouped them by type, and in
  2.0 Navigation sorted above Call Service Operation. Re-saving a 1.x model rewrote `<order>` to match, so
  `OnSaveClicked` in MudBlazor.ExampleApp navigated away before calling the service, and the tree couldn't
  be reordered back. "Save, then navigate" and "navigate, then save" are both legitimate, so no type order
  can be right. The cost is that Parameters are no longer pinned to the top of the tree; their order within
  the signature is unaffected. Only Component Operation sequences actions: Page, Dialog, Store and the other
  hosts of Call Service Operation keep their own sort.
- **Every `<interoperability>` detect rule must name a version that exists and is built for Modelers.UI
  2.0.** A detect rule's install target is a hard requirement: when the detected module is installed,
  installing this module also installs that exact version, and fails if it can't be found. The Blazor
  Authentication and FluentValidation rules first named 2.1.1-pre.0 and 1.5.1-pre.1, which were never built,
  so Modelers.UI 2.0 couldn't be installed into any application that had either module. When both were
  installed, upgrading either one alone failed on the other's rule (E2E matrix finding F3, 2026-11-27). They
  now name 3.0.0-pre.0 and 2.0.0-pre.0, the versions ported to 2.0. The section is hand-maintained; the
  Module Builder model doesn't hold it.
- **The Intent.Blazor and Intent.Blazor.Components.MudBlazor detect rules must stay (2026-11-28).** They
  were commented out while those 3.0 builds didn't exist, and the upgrade-path run showed the cost (finding
  F31): Intent.Blazor 2.1 compiles against 1.x API types this version removed (`ModelDefinitionModel`), so
  beside Modelers.UI 2.0 its plugin fails to load and the Software Factory stages deletion of every
  Blazor-owned file (77 destructive changes on a no-auth app). Only Authentication's rule raised Blazor, so
  every app without Blazor.Authentication was exposed, silently: the install reported success. Rejected:
  documenting "install Blazor 3.0 yourself" instead, since "latest compatible" resolves to 2.1 while 3.0 is a
  pre-release.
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
  visual failed to load with "theme is not defined". The client's association context declares
  `name`, `typeReference`, `association` and `getOtherEnd()` but no `theme`, so every line, marker and
  label script uses literal colours only.
- The Component Operation duplicate-signature invariant is back (2.0.0 development). It was retired earlier in
  2.0.0, when Component Operations had no parameters and name uniqueness replaced it; parameters make genuine
  overloads expressible again, so the validation is restored and `Name Must Be Unique` is off. It carries the
  1.1.6 fix for collections, value-type nullability and generic arguments. Intent.Modelers.Services'
  `CONTEXT.md` still lists this module among the copies; that listing is correct again.
- Proxy Operation allows overloads the same way (2026-12-01, the developer's request): `Name Must Be Unique`
  is off, and its Validate Function runs the same duplicate-signature check over its sibling Proxy
  Operations, after its own call checks (at most one backend operation, otherwise HTTP Request). An API
  client with `get(id: int)` and `get(slug: string)` was being rejected on name alone. The check is a copy of
  Component Operation's with the peer type swapped, so a fix to one belongs in both.

## Cross-Module Relationships
- **Intent.Modelers.Services** — design-time package reference only, so Call Service Operation can target
  backend Commands, Queries and operations and Properties can use DTOs. No `.imodspec` dependency.
- **Intent.Modelers.UI.Core** — ported to 2.0 (2.0.0-pre.0) and detected again at that version. It
  compiles against this project through a ProjectReference (2026-11-30), as it did in 1.x, so the two
  build together without a 2.0 NuGet package being published first. While it wasn't ported it briefly
  used the 1.1.5 NuGet package instead, because the 2.0 API broke its generated
  `ShowDialogSources(this IDialogModel)`.
- **Intent.Modelers.UI.ServiceProxies, ModuleBuilder.AI.Modelers, Blazorise** — not updated for 2.0.0
  and break or change against it; each is a follow-up. This module no longer detects or installs
  UI.ServiceProxies. UI.ServiceProxies still has a ProjectReference to this project, so it compiles
  against the 2.0 API.
