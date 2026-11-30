### Version 2.0.0

#### Breaking change

The User Interface designer now models a frontend's intention and structure only, using concepts common to every frontend stack; framework-specific concepts move to framework modules that extend it. Existing models need converting: see "Upgrading from 1.x" in the module's README.

Requires Intent Architect 5.1.0 or later.

- New: Page, Dialog and Component are separate element types, with Convert to type between them; Page carries the Page stereotype automatically.
- New: Region, a named placement point in a Layout, Page, Dialog or Component, which can compose Components and (unlike any other element) Pages and Dialogs.
- New: Store, UI Service and Utility client modules, with a Uses association. Utility's icon is a toolbox, not the wrench that marks a Property elsewhere. A UI Service is reusable client logic (a composable, hook or injectable service), distinct from a Proxy, which is an API client.
- New: A Store can hold Properties describing the state it keeps, listed on its diagram shape.
- New: Persisted stereotype, which marks a Store whose state is saved and restored across restarts.
- New: Entry stereotype on Composition (Label, Icon, Shortcut, Key), for how a placed element is presented as a tab, activity bar item or menu entry.
- New: View Model, a stateful class one element creates for its own use (a view model, presenter, tree node or the state behind a control), reached with Uses. It can hold Properties for the state other elements read, call services, and publish and subscribe to App Events. Its icon is a window resting on a gold card, so it isn't mistaken for an Operation's cube.
- New: Behaviour, reusable behaviour attached to an existing element with no UI of its own (a directive, Svelte action, React hook bound to a ref or attached behaviour), applied with Uses from the element it attaches to.
- New: App Event, an app-wide message with an optional payload, with Publishes and Subscribes associations from any `[Event Participant]`.
- New: Background Process, code that runs in its own execution context and exchanges messages with the UI through App Events (a Web or Service Worker, an Electron main process, a Tauri backend, an extension host), which can also call services and use client modules.
- New: Proxy and Proxy Operation API clients, which call backend operations or describe an external API with the HTTP Request and Base URL stereotypes.
- New: Implementation stereotype (Path, Owned Files), Enums creatable from the package and Folder menus, and Show Dialog defined in this module with new ids and no mapping.
- New: Every element type, including Layouts, Pages, Dialogs, Components, Stores, View Models, UI Services, Utilities, Background Processes, Proxies and Contracts, can be created directly under the package as well as in folders.
- New: `[UI Element]`, `[Region Host]`, `[Placeable]`, `[Service Caller]`, `[Dependent]`, `[Usable]`, `[Event Participant]` and `[Implementable]` traits, which every association end and the Implementation and Secured stereotypes target, so framework modules' element types can take part.
- Changed: Every element type the designer draws (Layout, Page, Dialog, Component, Contract, App Event, Store, View Model, UI Service, Utility, Behaviour, Background Process and Proxy, plus Services, Commands, Queries and Diagrams placed on a UI diagram) is drawn as the same card: outlined in an accent colour per type, with related types sharing a family of colours (blues and purples for Pages, Dialogs, Components and Layouts; warm for Stores and View Models; greens for UI Services, Utilities and Behaviours; cyans for Services and Proxies; reds for App Events and Background Processes), its icon on the left, its «type» with its name beneath it, then a Page's Route or a Proxy's Base URL on a line of its own, and its members as rows below. A Command or Query with Http Settings placed on a UI diagram shows its verb and route on that line too. The card widens to fit its name and Route rather than cutting them off, and a card with no members has no empty space below its header. Composed Components, Pages and Dialogs appear as tiles in the same style, tinted by their own type, inside the element or Region that composes them; a Dialog tile has an inner frame so it can be told apart from a Page. Regions appear as lightly shaded containers with a fine outline and an uppercase label.
- Changed: Lines meeting a card or a composed tile spread evenly along its edges and keep clear of its rounded corners, so several associations joining one card no longer converge on the middle of a side. Intent Architect versions that predate anchor segments keep attaching lines at each side's midpoint.
- Changed: The Composition diamond is shorter and as wide as the arrowheads, so the curved line leaves from its tip rather than its side.
- Changed: Lines share one style. Each takes the colour of what it leads to: Navigation blue (Page), Show Dialog indigo (Dialog), Call Service Operation cyan (Service), Publishes and Subscribes rose (App Event). Structure and flow are solid, dependencies (Uses, Call Service Operation) dashed and App Events dotted. Every arrowhead has the same shape and every source marker is the same filled dot. Uses lines are thin and slate grey so they recede. An App Event added to a diagram through a Subscribes line is placed to the left of its subscriber, so events read left to right into the elements that react to them.
- Changed: Property and Event Emitter rows show the name on the left and the type right-aligned in muted monospace, except on a Contract, whose rows read `name: type` like the Domain designer's Data Contract. Operation rows show the whole signature as the Services designer does, `Name(param: type): ReturnType`, ending in `: void` when there is no return type. Row icons line up under the card's icon, rows are slightly taller with faint alternate shading, a hairline separates a card's properties, event emitters and operations, and Event Emitters have their own icon.
- Changed: Member rows are syntax-highlighted like the Services designer's: parameter names are muted, primitive types are shown as keywords and other types as links that navigate to the type when clicked. Page Routes and Proxy Base URLs are highlighted as route strings. Proxy Operations with an HTTP Request, and the operations of a Service placed on a UI diagram that have Http Settings, show their verb and route on a small line above the signature. Proxy and Service cards use the Services designer's text sizes, so their signatures read the same in both designers.
- Changed: A line's end name is shown only when it says more than the target's name, so derived names such as `UsesCart` or `NavigateToCartPage` no longer clutter the diagram.
- New: Contracts can be added to a diagram, drawn as a card listing their properties.
- New: A Layout, Page, Dialog or Component shows each Store, View Model, UI Service, Utility and Behaviour it Uses as a tile inside its card, alongside its composed Components, so a card shows what it is made of. The tiles appear in the same order as in the model tree, and reordering them in the tree reorders them on the diagram. The tile has a dashed outline in the used element's colour, because it is a dependency rather than something placed there. The used element can still be added to the diagram on its own, with the Uses line. A Proxy it Uses is not shown as a tile.
- New: Regions are drawn side by side in their order in the host, sharing its width and resizing with it, or stacked vertically when the host is too narrow for them to fit side by side. The order can be changed by hand on Pages, Dialogs and Components, and the order of the Compositions in a Region likewise.
- Changed: Model Definition is renamed Contract (`ContractModel`) and holds properties only, and its icon is the Domain designer's Data Contract icon in sand rather than the Class icon; Layout is the app shell only.
- New: A Component Operation has a signature again: an optional Return Type, Parameters added with Add Parameter (ctrl + shift + a), and Invocations added with Add Invocation (ctrl + shift + v). Parameter, Return and Invocation are defined in this module, along with the Invocation Mapping, Call Service Mapping and Call Service Response Mapping advanced mappings and the mappable element trees they walk, so a framework module needs only this module to read an operation's full signature. The mappings that bind controls — View Binding, Open Dialog Mapping and Navigation Mapping — remain in Intent.Modelers.UI.Core. Existing models bind straight through: every element and mapping id is unchanged.
- Fixed: Add Parameter creates a Common Types Parameter, matching the parameters existing models already hold. Intent.Modelers.UI.Core's Component Operation Extension created, and read, the Services designer's Parameter instead, so `Parameters` always came back empty and Add Parameter produced a type unlike the ones already on the operation.
- Changed: Duplicate Component Operation signatures are reported again, replacing name uniqueness, now that parameters make overloads expressible. Collections, value-type nullability and generic arguments are compared as of 1.1.6.
- Changed: A Page's Route is optional, uses `{param}` placeholders and is never rewritten by the designer. A new Page no longer gets a default Route from its folder and name; a framework module may supply one.
- Changed: The AI modelling rules are rewritten for this model and ask for a behavioural comment on every Layout, Page, Dialog and Component.
- Changed: The fixed Layout regions (Layout Header, Sider, Body, Footer and Profile Menu) are replaced by Region. Updating converts each one in place, keeping its name and its id, so a region named "Header" stays a Region named "Header" and the Compositions, View Bindings and diagram visuals pointing at it still resolve.
- Changed: Updating converts existing screens in place. A Component carrying the Page stereotype becomes a Page, keeping its Route and Title; one carrying the Dialog stereotype becomes a Dialog. Each keeps its id, so Navigations, Show Dialogs and diagrams pointing at it still resolve. The Dialog and Composable stereotypes are removed.
- Removed: Component View, Display Component, the Layout, Dialog and Composable stereotypes, the control mappings (View Binding, Open Dialog Mapping and Navigation Mapping, now in Intent.Modelers.UI.Core) and their mappable packages, and Command and Query as Property types, with their API models and accessors. Apart from the stereotypes above, there is no migration; their data stays in existing models until removed.
- Removed: Installing this module no longer installs Intent.Modelers.UI.Core and Intent.Modelers.UI.ServiceProxies, neither of which is updated for this release.
- Changed: Updating this module in an application that has Intent.Blazor or Intent.Blazor.Components.MudBlazor also updates them to 3.0, as it already did (to 3.0 and 2.0) for Intent.Blazor.Authentication and Intent.Blazor.FluentValidation. Intent.Blazor 2.x can't load beside this version, and the Software Factory then removes every Blazor file it had generated.

### Version 1.1.6

- Fixed: The duplicate Component Operation check ignored collections, value-type nullability and generic type arguments, so valid overloads such as `Load(ids: int[*])` and `Load(id: int)` were reported as duplicates.
- Fixed: A Diagram created with a name (e.g. by a script or an AI agent) was renamed to its parent's name. Diagrams now keep the name they are created with, like other elements. The `New Diagram` context menu option still names the new Diagram after its parent and opens it for renaming, and now appears at the end of the context menu.

### Version 1.1.5

- Improvement: Improved context for AI modeling instructions for better results when AI agents are modeling UI.
- Improvement: Added PaymentManagement API script to handle modelling of Authentication (or any) pages
- Improvement: Renamed the `Add to Sider Menu` context menu item to `Add to Menu` to better reflect the fact that it can be added to any menu, not just a sider menu.

### Version 1.1.4

- Improvement: Can model Diagrams on Diagrams

### Version 1.1.3

- Improvement: Tighten up AI modeling instructions for better results when AI agents are modeling UI.
- Improvement: Cleanup modelled elements by removed `View Layout` as a default for all components.
- Improvement: Added explicit `Dialog` stereotype to align with how the `Page` stereotype works.
- Improvement: `Show Dialog` context menu will only allow selection of components with the `Dialog` stereotype.

### Version 1.1.2

- Improvement: Added menu item to invoke a service from a page (not just an operation).
- Improvement: Added AI Modeling guidance for modeling service calls.

### Version 1.1.1

- Improvement: Enhanced the AI settings for Pages

### Version 1.1.0

- Improvement: `Call Service Operation Action` can now be directly connected from `Components`.
- Improvement: Added AI modeling instructions for better results when AI agents are modeling UI.

### Version 1.0.7

- Improvement: Diagrams will now name themselves the same name as their parent and enable editing after loading the diagram.

### Version 1.0.6

- Improvement: Updated designer ordering to appear after the Services designer.

### Version 1.0.5

- Improvement: "Add to Sider menu" suggestions now only shows when there is a sider menu present.
- Improvement: Added icons for certain stereotypes

### Version 1.0.4

- Fixed: Suggestions for `Call Backend Service` not processing correctly from an asyc/await microtask perspective when launching dialogs.

### Version 1.0.3

- Improvement: Service call mappings not have `Re-map Service Call` accelerators, for when you change your service contracts.

### Version 1.0.3

- Improvement: Route parameters now support nullable.
- Improvement: Updated error messaging when Route of a `Page` contains incorrect route parameters.

### Version 1.0.2

- Improvement: Navigations between Pages will be bidirectional by default.
- Fixed: Color of light-mode navigations is hard to see (too light).
- Fixed: Navigations can only target pages.

### Version 1.0.1

- Improvement: Created common TypeScript structure for calling backend services.
- Improvement: Added support for adding multiple services.
- Improvement: Made non-nullable Model Definition types nullable for UI concerns.
- Fixed: Traditional service mapping are now working correctly for writes.
- Fixed: `Call Backend Service` will no longer have errors when used without a diagram being open.

### Version 1.0.0

- Initial release.
- Improvement : Configured `Service Call Invocation` parameters to be traversable for mapping child elements.
- Improvement : Dialog Defaults name based on Operation
- Fixed : Applied the `Component` stereotype to custom component.
- Improvement : Remove entity name from route not just suffixes for default route
- Improvement : Menu Sider Suggestion for pages to add to menu