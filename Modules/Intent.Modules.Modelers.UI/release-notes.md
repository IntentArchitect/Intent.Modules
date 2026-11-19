### Version 2.0.0

#### Breaking change

The User Interface designer now models a frontend's intention and structure only, using concepts common to every frontend stack; framework-specific concepts move to framework modules that extend it. Existing models need converting: see "Upgrading from 1.x" in the module's README.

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
- Changed: Every element type the designer draws (Layout, Page, Dialog, Component, Contract, App Event, Store, View Model, UI Service, Utility, Behaviour, Background Process and Proxy, plus Services, Commands, Queries and Diagrams placed on a UI diagram) is drawn as the same card: outlined in an accent colour per type, with related types sharing a family of colours (blues and purples for Pages, Dialogs, Components and Layouts; warm for Stores and View Models; greens for UI Services, Utilities and Behaviours; cyans for Services and Proxies; reds for App Events and Background Processes), its icon on the left, its name with its «type» beneath it, then a Page's Route or a Proxy's Base URL beside the «type», and its members as rows below. The card widens to fit its name and Route rather than cutting them off, and a card with no members has no empty space below its header. Composed Components, Pages and Dialogs appear as tiles in the same style, tinted by their own type, inside the element or Region that composes them; a Dialog tile has an inner frame so it can be told apart from a Page. Regions appear as lightly shaded containers with a fine outline and an uppercase label.
- Changed: Lines meeting a card or a composed tile spread evenly along its edges and keep clear of its rounded corners, so several associations joining one card no longer converge on the middle of a side. Intent Architect versions that predate anchor segments keep attaching lines at each side's midpoint.
- Changed: The Composition diamond is shorter and as wide as the arrowheads, so the curved line leaves from its tip rather than its side.
- Changed: Lines share one style. Each takes the colour of what it leads to: Navigation blue (Page), Show Dialog indigo (Dialog), Call Service Operation cyan (Service), Publishes and Subscribes rose (App Event). Structure and flow are solid, dependencies (Uses, Call Service Operation) dashed and App Events dotted. Every arrowhead has the same shape and every source marker is the same filled dot. Uses lines are thin and slate grey so they recede. An App Event added to a diagram through a Subscribes line is placed to the left of its subscriber, so events read left to right into the elements that react to them.
- Changed: Property and Event Emitter rows show the name on the left and the type right-aligned in muted monospace, except on a Contract, whose rows read `name: type` like the Domain designer's Data Contract. Operation rows show the whole signature as the Services designer does, `Name(param: type): ReturnType`, ending in `: void` when there is no return type. Row icons line up under the card's icon, rows are slightly taller with faint alternate shading, a hairline separates a card's properties, event emitters and operations, and Event Emitters have their own icon.
- Changed: Member rows are syntax-highlighted like the Services designer's: parameter names are muted, primitive types are shown as keywords and other types as links that navigate to the type when clicked. Page Routes and Proxy Base URLs are highlighted as route strings. Proxy Operations with an HTTP Request, and the operations of a Service placed on a UI diagram that have Http Settings, show their verb and route on a small line above the signature. Proxy and Service cards use the Services designer's text sizes, so their signatures read the same in both designers.
- Changed: A line's end name is shown only when it says more than the target's name, so derived names such as `UsesCart` or `NavigateToCartPage` no longer clutter the diagram.
- New: Contracts can be added to a diagram, drawn as a card listing their properties.
- New: Regions are drawn side by side in their order in the host, sharing its width and resizing with it, or stacked vertically when the host is too narrow for them to fit side by side. The order can be changed by hand on Pages, Dialogs and Components, and the order of the Compositions in a Region likewise.
- Changed: Model Definition is renamed Contract (`ContractModel`) and holds properties only, and its icon is the Domain designer's Data Contract icon in sand rather than the Class icon; Layout is the app shell only; Component Operations are named actions with no signature.
- Changed: A Page's Route is optional, uses `{param}` placeholders and is never rewritten by the designer. A new Page no longer gets a default Route from its folder and name; a framework module may supply one.
- Changed: The AI modelling rules are rewritten for this model and ask for a behavioural comment on every Layout, Page, Dialog and Component.
- Removed: Component View, Display Component, Invocation, Return, the fixed Layout regions, the Layout, Dialog and Composable stereotypes, every mapping and mappable package, and Command and Query as Property types, with their API models and accessors. There is no migration; their data stays in existing models until removed.
- Removed: Installing this module no longer installs Intent.Modelers.UI.Core and Intent.Modelers.UI.ServiceProxies, neither of which is updated for this release.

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