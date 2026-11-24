### Version 4.1.0

- Improvement: Services cards keep their rounded corners but drop the shared header band — the header is now neutral, and a 6px accent stripe running the full height of the card's left edge carries the identity instead. Applies to `Service` and `DTO` here; `Command`, `Query`, `Integration Event Handler` and `Service Proxy` carry the same treatment from their own modules.
- Improvement: The header divider below the (now absent) band is a neutral grey instead of tinted, and the radial glow wash is hidden. Title and the `«Type»`/route line are unaffected.
- Improvement: An `Enum` placed on a Services diagram is now drawn as a Services card — rounded, with the 6px red accent stripe down its left edge — instead of the rounded header-band card it keeps in designers that declare no override. The override is scoped to the Services diagram; `Intent.Common.Types` still owns the enum's own look, and `Intent.Modelers.Domain` 3.14.0 does the same in its square silhouette. An enum sitting beside the Eventing pills takes this card too, because `Intent.Modelers.Eventing` extends the Services diagram rather than declaring one of its own.
- Improvement: Services diagrams have been restyled to match the Domain and User Interface designers. Every element type is now drawn as the same card — accent-coloured header, icon, stereotype line and compact member rows — with the accent colour saying what kind of type it is, and association lines share one colour and dash vocabulary. `Service` and `DTO` are drawn as cards for the first time. Cards grow to fit a long name or member, up to about 420px, past which the text clips rather than the card widening further.
- Improvement: A `Service` with Http Service Settings applied now shows its route prefix *alongside* the type, on the line under the name — `«Service»  api/catalogue` — instead of the route replacing the type. The route is set in a monospace font and picks up the editor's syntax colour, matching how a route is shown in the User Interface designer. The card widens to fit both, leaving clear space before the stereotype icons; a route too long to fit even then is shortened with an ellipsis rather than running under them.
- Improvement: `Generalization` is drawn for the first time — a hollow inheritance triangle on a solid sand elbow line. `Comment Association` keeps its elbow line, restyled to the shared slate and `2,4` dash.
- Improvement: `Perform Invocation` is now a curved cyan `6,4` line. An invocation with no mapping still draws grey with the `3,7` dash, unchanged.
- Improvement: Lines entering a card now spread evenly along its edges and stay off the corners instead of meeting at the edge midpoints.
- Improvement: The type label on the line under the title is sized more generously, so a wide type name is no longer truncated. The same sizing is used by `Command`, `Query` and `Api Gateway Route`; see `Intent.Modelers.Services.CQRS`'s release notes for what prompted it.
- Improvement: The tree icons for `Service` and `DTO` now match the icons drawn on their cards.
- Improvement: `Service` keeps its familiar icon, recoloured to the new cyan accent. The shape is unchanged from previous versions.
- Improvement: Removed the ability to place a Diagram on a diagram, added in 4.0.16. Diagrams keep their own diagram surface, their tree icon and their place in the Services tree; they are simply no longer drawn as a node on another diagram. This matches the Domain designer, which has never drawn them.
- Improvement: The `New Enum` context menu option now shows the same icon as the `Enum` element. A creation option's icon is a copy of the element type's icon taken when this module is generated, so it kept the pre-restyle glyph until the module was regenerated against the restyled `Intent.Common.Types`.
- Improvement: Now requires `Intent.Common.Types` 4.2.0-pre.0 or later, which carries the matching `Enum` tree icon. On an older version the menu and the tree would disagree again, the other way around.
- Improvement: Minimum supported Intent Architect version raised to 5.1, as required by Module Builder 3.21.1.

### Version 4.0.17

- Improvement: The DTO warning for a field without a default value after one with a default value moved to `Intent.Application.Dtos`, which generates the constructor and static `Create` method it protects. Installing this version updates `Intent.Application.Dtos` to the version that carries it.
- Improvement: Added a `Parameter Naming Convention` setting (default Camel Case) so operation parameter names follow Service Settings instead of always being camel-cased.
- Improvement: Service Operation parameters and return types can now be any element with the `Service Argument` trait (e.g. Domain `Class`, `Data Contract` and `Value Object`).
- Fixed: Service names now follow the `Entity Naming Convention` setting instead of `Operation Naming Convention` (e.g. Operation set to Camel Case renamed `OrderService` to `orderService`).
- Fixed: The duplicate operation check ignored collections, value-type nullability and generic type arguments, so valid overloads such as `Create(ids: int[*])` and `Create(id: int)`, `Get(id: int?)` and `Get(id: int)`, or `Find(PagedResult<A>)` and `Find(PagedResult<B>)` were reported as duplicates.
- Fixed: A Diagram created with a name (e.g. by a script or an AI agent) was renamed to its parent's name. Diagrams now keep the name they are created with, like other elements. The `New Diagram` context menu option still names the new Diagram after its parent and opens it for renaming, and now appears at the end of the context menu.
- Fixed: Cancelling the mapping dialog that opens when an invocation is created from a context menu (e.g. `Invoke Service`) left a half-mapped invocation with a warning. The dialog still opens pre-filled, and Cancel now leaves the invocation unmapped. Invocations created by scripts or AI agents get no mapping and no dialog, and cancelling a later `Map Call Operation` still keeps the existing mapping.

### Version 4.0.16

- Improvement: Added the ability to have Diagrams on Diagrams
- Improvement: Improved Agent guidance around diagramming

### Version 4.0.15

- Improvement: AI Modeling guidance enhancements.

### Version 4.0.14

- Fixed: Removed error which wrongfully gets applied when you have two service invocations on the same source element.

### Version 4.0.13

- Fixed: Opaque error being thrown when a DTO with two generalizations / parents is created. An user friendly `ElementException` is now being thrown.

### Version 4.0.12

- Improvement: Diagrams will now name themselves the same name as their parent and enable editing after loading the diagram.

### Version 4.0.11

- Improvement: Added AI rules to Diagrams to lay out services and their interactions.

### Version 4.0.10

- Improvement: Added AI rules to Services and Operations to help AI agents better understand how to effectively create them.
- Improvement: Changed ordering of the Designer in the Solution Explorer so that appears after the Domain Designer.

### Version 4.0.9

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.

### Version 4.0.8

- Fixed: onMapDto to use method call for isMapped and improve DTO naming logic.
- Fixed: On mapping would sometimes fail due to not finding a folder parent.

### Version 4.0.7

- Improvement: Updated module documentation to use centralized documentation site.

### Version 4.0.6

- Fixed: Visual bug on Azure Function traditional service routes.
 
### Version 4.0.5

- Improvement: DTOs will now warn if default values have been set on properties which are proceeded by properties without default values

### Version 4.0.4

- Improvement: `Perform Invocation` interactions will automatically add the Invocation mapping on creation.
- Improvement: `Perform Invocation` that execute after any Processing Actions will not appear in the Mapping dialog. 

### Version 4.0.3

- Improvement: `Perform Invocation` interactions will now color in yellow when invoking remote services from other applications.
- Improvement: Referenced `Service` visuals will have a slight teal colored to signify that they are referenced.
- Improvement: `Perform Invocation` will always launch the Invocation Mapping dialog.
- Fixed: Errors in `Display Text Function` scripts for Operations.
- Fixed: DTO Mappings that create new DTOs (e.g. for new collection mappings) would not respect the `Is Nullable` and `Is Collection` settings for the automatically added child fields.

### Version 4.0.2

- Improvement: Made `Service` visuals on diagrams slightly more compact.
- Improvement: Added HTTP information to the diagram visuals where a Service's `Operation` is exposed via HTTP.
- Improvement: Added `CursorPagedResult` to support cursor based pagination.

### Version 4.0.1

- Fixed: `Operation Parameter` mapping now working correctly (double clicking and dragging)

### Version 4.0.0

- New Feature: Generalized `Perform Invocation` interactions for indicating invocations of any accessible services in the application. This replaces legacy associations like the `Call Service Operation` and `Send Command` that existed in the `Intent.Modelers.Services.EventInteractions` module.

### Version 3.10.0

- Improvement: Services can now be associated with comments in designer diagrams.

### Version 3.9.4

- Improvement: Mapping from the Domain to `Operations` on `Services` will now add automatically add new fields to the first parameter of type `DTO`.

### Version 3.9.3

- Improvement: Added support for `Domain` and `Services` naming conventions for `Entities`, `Attributes` and `Operations`.
- Fixed: Creating DTOs off of Entities on the Advanced mapping screen will also happen consistently when done from Service Operations.

### Version 3.9.2

- Improvement: Mapping from Domain to DTO will now try to match the fields by name as opposed to just adding new fields to the DTO with the mapping information alongside the original fields.

### Version 3.9.1

- Improvement: Added `Service Proxy`s element type to `Add to Diagram`.


### Version 3.9.0

- Improvement: Added `Add to Diagram` option to the `Services` diagrams.

### Version 3.8.3

- Improvement: It is now possible to map fields on DTOs to attributes on generalized types of a _Domain Data Contract_.

### Version 3.8.2

- Improvement: Updated icons.
- Improvement: Inherited DTO fields are now displayed on the mapping screen

### Version 3.8.1

- Fixed: Operation uniqueness validation using name without consideration for parameters.

### Version 3.8.0

- Improvement: Certain element types will now show validation errors if their name is not unique.
- Improvement: `PagedResult` type altered so that it no longer gets picked up by DTO generation templates by accident.

### Version 3.7.5

- Improvement: It is now possible to create a _Comment_ element type in the _Services_ designer. Inline with comments which already existed in the _Domain_ designer, these comments can be placed on a diagram and associated with other elements.

### Version 3.7.4

- Fixed: Ensure that when the `Web Client` module is installed that it will install the Service designer package reference.

### Version 3.7.3

- Improvement: Better Rich Domain Support around `Value Object`s and `Data Contract`s.

### Version 3.7.2

- Improvement: Bringing Traditional `ServiceModel`s to have better feature parity with the CQRS paradigm.

### Version 3.7.1

- Improvement: Updated Crud scripts to not add implicit primary keys.

### Version 3.7.0

- Improvement: Updated Dto mapping script to not add implicit primary keys.

### Version 3.7.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 3.6.1

- Improvement: Removed support for implicit keys, allowing keyless entities to now be modelled.

### Version 3.6.0

- Improvement: Updated additional icons. 

### Version 3.5.1

- Improvement: Updated icons. 

### Version 3.5.0

- New Feature: Upgraded mapping system to use advanced mapping capabilities.

### Version 3.4.9

- Improvement: `PagedResult<TData>` Type-Definition moved into this module from the `Intent.Application.Dtos.Pagination` module.

### Version 3.4.8

- Improvement : Upgraded CRUD Scripts to be forwards compatible with Intent Architect v4.1.

### Version 3.4.7

- New Feature : Duplicate `Operation` validation check added.

### Version 3.4.5

- Improvement : Moved `Project to Domain` script into `Services Designer` and out of the individual CRUD modules.
- Improvement : DTOs will ignore mapping certain Class Attributes that are internally marked as `set-by-infrastructure` so as to not exposing them to the public unintentionally.

### Version 3.4.3

- Improvement : Support default values parameters for Services, Domain and Http Metadata.

### Version 3.4.2

- Improvement : Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 3.3.9

- Fixed: The shortcut keys from `DTO`s and `Type`s weren't working.

### Version 3.3.8

- Improvement : Validation added to DTO Fields to ensure that the names are unique.

### Version 3.3.7

- It's now possible to map DTOs from Value Objects.
- The default name for new DTOs has changed from `NewDTO` to `NewDto`.

### Version 3.3.6

- DTOs can now have a generalization association with other DTOs.
