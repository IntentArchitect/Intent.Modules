### Version 2.0.0

- Breaking: Requires Intent Architect 5.1.0 or later, and Intent.Modelers.UI 2.0.
- Improvement: The `Secured` stereotype is no longer declared here. Intent.Modelers.UI declares it with the same id and makes it available on every UI element (Page, Dialog, Component and Layout), so existing models are unaffected. It is no longer offered on individual controls (Button, Link, Menu Item and the rest), which no current generator renders it on.

### Version 1.0.4

- Improvement: Updated Dialog relationship creation

### Version 1.0.3

- Improvement: Cleanup modelled elements by removed `View Layout` as a default for all components.
- Improvement: Added explicit `Dialog` stereotype to align with how the `Page` stereotype works.
- Improvement: `Show Dialog` context menu will only allow selection of components with the `Dialog` stereotype.

### Version 1.0.2

- Improvement: Updated script to cater for possible null stereotype property value

### Version 1.0.1

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.

### Version 1.0.0

- Initial release.
- Improvement : Support for mapping `Menu Item`s which are children of `Menu Item`s.
- Improvement : Add `On Selected` event for `Select` components.
- Improvement : Support for `Radio Button Group`
- Improvement : Support for `Disabled` binding on The `Button` component.