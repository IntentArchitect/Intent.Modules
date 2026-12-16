### Version 2.0.1

- Improvement: With `Intent.Modelers.Types` installed, `Component` and `Contract` cards show a lollipop on each property or operation copied from an interface.
- Improvement: Show Dialog can now be drawn from a View Model, for one no screen uses, and is on the View Model's context menu.
- Improvement: The AI rules draw Show Dialog and Navigation from the Layout, Page, Dialog or Component they happen in, whichever of its operations or View Models opens the Dialog or moves to the Page, so a screen's links show the scope of what it does. A Component Operation is no longer modelled just to hold one.

### Version 2.0.0

> ⚠️ **NOTE**
>
> Breaking release, requiring Intent Architect 5.1.0 or later. The designer now models frontend concepts common to every stack, and framework-specific concepts move to the framework modules that extend it. Updating converts existing models where it can. See "Upgrading from 1.x" in the [module documentation](https://docs.intentarchitect.com/articles/modules-common/intent-modelers-ui/intent-modelers-ui.html).

- New Feature: Support for new element types, including Page, Dialog, Region, Store, View Model, UI Service, Behaviour, App Event, Background Process and Proxy.
- Improvement: Updated the designer's visuals: elements are drawn as colour-coded cards that list their members and show what they are made of (composed elements and the View Models they create) inside them, with consistent, colour-coded association lines. Stores, UI Services, Utilities, Behaviours and Proxies are shown only by their lines.
- New Feature: An `Unsecured` stereotype, and `Secured` and `Unsecured` can now be applied to folders and the package as well as to elements, working as they do in the Services designer: an element's security is every `Secured` on it, its folders and its package, up to the first `Unsecured`. Framework modules read the result with `GetSecurity()`.
- Improvement: A Component Operation's Parameters, Invocations, Call Service Operations, Navigations and Show Dialogs are now ordered manually in the tree, rather than grouped by type. Their order is the order of the statements generated for the operation, so a service call can be placed before the Navigation that follows it.
- Improvement: Updating an application that has Intent.Angular.Components.Material installed now also updates that module to 2.0.0, its first version built on this designer.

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
