### Version 5.6.0

- Improvement: `Service Proxy`'s card keeps its rounded corners but drops the shared header band for a neutral header and a 6px accent stripe running the full height of the left edge, matching the Services designer's own distinct identity. See `Intent.Modelers.Services`'s release notes for the reasoning.
- Improvement: `Service Proxy` is drawn as a card for the first time, matching the Domain and User Interface designers — accent-coloured header, icon, stereotype line and compact operation rows. It takes purple, the "call leaving the system" family it shares with `Api Gateway Route`, and the colour a Service Proxy wore in the tree for years. It no longer shares a colour with `Repository`: the two are different roles — a boundary onto another system versus stored state — and `Repository` is now a muted slate.
- Improvement: The tree icon for `Service Proxy` now matches the icon drawn on its card.
- Improvement: The `New Service Proxy` context menu option now shows that same icon, on all four menus that offer it — the Service Proxies package, a folder, the Services package and a Services diagram. It had kept a legacy PNG from before the restyle.
- Improvement: Minimum supported Intent Architect version raised to 5.1, as required by Module Builder 3.21.1.

### Version 5.5.9

- Improvement: A Service Proxy `Operation` that isn't mapped to an endpoint no longer logs a `not mapped to an endpoint` warning during parameter synchronisation.

### Version 5.5.8

- Improvement: Operations in a Service Proxy can now share a name; mapping two Operations in the same proxy to the same endpoint is reported as a validation error instead.
- Fixed: A Service Proxy `Operation` that isn't mapped to an endpoint (for example one added with **New Operation**) no longer stops parameter synchronisation with `Cannot read properties of null (reading 'getElement')`; it is now skipped with a warning.

### Version 5.5.7

- Improvement: `Service Proxies` can now be created from a Services diagram's context menu and at the package root.

### Version 5.5.6

- Fixed: Creating a `Service Proxy` programmatically (for example from an AI agent) no longer stalls on a mapping dialog with nobody to answer it.

### Version 5.5.5

- Fixed: Updated interop with ProxyInteractions module.

### Version 5.5.4

- Improvement: `Service Proxies` can now be created on a Service Package level.

### Version 5.5.3

- Improvement: Refactored `Service Proxies Package` metadata into this module, from the `Intent.Modelers.ServiceProxies` module

### Version 5.5.2

- Fixed: Parameter synchronization in Services designer no longer working since the `Intent.Modelers.ServiceProxies` module is no longer a related dependency.

### Version 5.5.1

- Improvement: Will now also recognize the UI designer's "Call Service Operation" associations to HTTP exposed endpoints such as Command's Queries and Service Operations.
- Fixed: When more than one "Perform Invocation" was targeting the same HTTP endpoint an exception would occur.

### Version 5.5.0

- Improvement: Added `[Invokable]` trait to Proxy Operations.

### Version 5.4.3

- Improvement: Services defined in sub folders can now be included when creating a `Service Proxy`.

### Version 5.4.2

- Fixed: Referenced DTOs with generic type parameters would incorrectly contain their closed generic forms ultimately resulting in incorrectly generated DTOs.

### Version 5.4.1

- Fixed: In some cases DTOs used more than once would cause duplicate registration errors in the software factory.

### Version 5.4.0

- Service Proxy elements now have the "Injectable Service" trait, allowing them to be used as targets on particular advanced mapping dialogues.
- Operation elements now have the "Processing Handler" trait, allowing them to be used as targets on particular advanced mapping dialogues.
- Improvement: Certain element types will now show validation errors if their name is not unique.

### Version 5.3.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 5.2.3

- Improvement: Enabled support for an additional endpoint type: `Message Triggered`.

### Version 5.2.2

- Improvement: Moved auto-management of proxy parameters to the "Service Proxies" modeler.

### Version 5.2.1

- Fixed: Types.ServicesProxies on-loaded on every Service Proxy causing designer to hang on open.

### Version 5.2.0

- Improvement: Support for visually representing proxies in the Service designer.

### Version 5.1.0

- Fixed: Mapping system not able to traverse into nested folders when mapping to Commands and Queries (required Intent Architect 4.1.x)

### Version 5.0.0

> ⚠️ NOTE
>
> Major version update, ensure all Service Proxy related modules are also updated.

- Removed `Service Proxy DTO` and `Service Proxy Enum` element types (these were used for "wrappers" for `DTO` and `Enum` element types).
- Removed now obsolete extension methods.
- Designer Setting to create a `Service Proxy` within a `Folder` has now been moved to this module.
- When creating a `Service Proxy`, the mapping dialogue is now automatically launched.
- After mapping a `Service Proxy` if it was still default name, then it's name is automatically changed to `<Mapped Service Name>Proxy`.

### Version 4.1.0

- Service references will allow operation selection for generating proxy clients.
- Fixed: Issue where only ever a single enum would be generated per service proxy.

### Version 4.0.2

- Fixed: DTO Model discovery ignoring generic argument types.

### Version 4.0.1

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 4.0.0

- Updated to work with `Intent.Metadata.WebApi` version 4.x.

### Version 3.3.4

- Update: Introduced new API queries. Potentially optimized DTO discovery code and prevent circular references from crashing code.

### Version 3.3.3

- Update: Querying Service Proxy metadata will provide a Service Proxy model that references the Operations and Parameter metadata from the referenced Service.
