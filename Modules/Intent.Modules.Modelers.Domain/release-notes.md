### Version 3.14.0

- Improvement: Updated the element visuals on Domain diagrams to a new card style. Each element type has its own colour, aggregate roots stand out clearly from child entities, and association lines share one consistent style.
- Improvement: Restyled the `Class` card on Domain diagrams:
  - The card body is now neutral, with no blue tint in dark mode and white in light mode. Aggregate roots are told apart by a blue header, outline and rail.
  - Corners are more rounded, rows are more compact, and the separator between attributes and operations is clearer.
  - A `Class` card sizes its width to its members when it is added to a diagram. After that, you can make it narrower or wider by hand and it keeps that width. Members that don't fit are clipped, and the height still follows the members.
  - A new `Fit to Members` option on the `Class` context menu re-measures a card's width from its members.
- Improvement: `Class` and `Data Contract` cards show which members come from an interface (with `Intent.Modelers.Types` installed). Each member copied from an interface has a small lollipop icon at the right of its row, shown once even when several interfaces declare it. The card's name is followed by the first interface it implements, such as `: IAuditable`, with `+N` when it implements more.
- Improvement: Added support for drawing `Data Contract` and `Enum` as cards on Domain diagrams. A `Diagram` can no longer be placed on another diagram. Requires Intent Architect 5.1 or later.
- Improvement: `Data Contract` elements now carry the `Data Transfer Type` trait, so they can be used as the type of DTO fields, Command and Query properties and return types, and integration event and command properties. Requires `Intent.Common` 3.11.11. This is meant for modelling existing systems that already expose a Domain type on these contracts; `Data Contract` now carries AI modelling rules saying so, and that new designs should use DTOs or Eventing DTOs.
- Improvement: Added a `Parameter Naming Convention` setting to Domain Settings (default Camel Case). Operation and constructor parameters now follow it when they are created and when they are renamed, instead of always being camel-cased on creation. Choose Manual to keep parameter names exactly as typed. With the default, renaming a parameter to `OrderId` now gives `orderId`; previously the new name was kept as typed.
- Fixed: Installing or upgrading the module in an application whose Domain Settings already contained `Entity Naming Convention` or `Operation Naming Convention` added a second copy of that setting.

### Version 3.13.4

- Improvement: Entity associations and generalization now only show in the Domain Designer, not the Services Designer.
- Improvement: `Data Contract` elements can now be added to diagrams, by dragging them on or through `Add to Diagram`, and show their attributes and any inheritance line.

### Version 3.13.3

- Improvement: `Class` and `Data Contract` elements now carry the `Service Argument` trait, so they can be used as Service Operation parameter and return types.
- Improvement: Minimum supported Intent Architect version raised to 5.0, as required by `Intent.Common` 3.11.8.
- Fixed: The duplicate operation check on Class operations never reported anything. It now flags operations whose C# signatures clash, taking collections, value-type nullability and generic type arguments into account.
- Fixed: A Diagram created with a name (e.g. by a script or an AI agent) was renamed to its parent's name. Diagrams now keep the name they are created with, like other elements. The `New Diagram` context menu option still names the new Diagram after its parent and opens it for renaming, and now appears at the end of the context menu.

### Version 3.13.2

- Improvement: Added basic steering for how to lay out domain diagrams.

### Version 3.13.1

- Improvement: Can model Diagrams on Diagrams

### Version 3.13.0

- Improvement: Improved AI Modeling and understanding rules.

### Version 3.12.15

- Improvement: Diagrams will now name themselves the same name as their parent and enable editing after loading the diagram.

### Version 3.12.14

- Improvement: Changed ordering of the Designer in the Solution Explorer so that appears first.

### Version 3.12.13

- Improvement: Documented standard rules for AI-implemented Domain model changes.

### Version 3.12.12

- Fixed: Updated `Intent.Persistence.SDK` to latest version to resolve compatibility issues.

### Version 3.12.11

- Fixed: Added missing association accelerators.

### Version 3.12.10

- Improvement: The `[Static Constructor]` trait can now be applied to static methods that return a type other than the containing entity, as long as that return type has a generic type parameter matching the containing entity.

### Version 3.12.9

- Fixed: A validation error that class names must be unique would show even when classes had a different number of generic type parameters.

### Version 3.12.8

- Fixed: `[Static Constructor]` script removing stereotype on edit incorrectly.

### Version 3.12.7

- Improvement: Added `[Static Constructor]` trait, which automatically applies itself to static `Operations` that return the `Class` type.
- Improvement: Show static operation icon in the diagrams.
- Fixed: Syntax highlighting now appearing when domain `Operations` and `Constructors` are referenced from other packages (e.g. from Services designer).

### Version 3.12.6

- Improvement: Subscriptions and Publishes are now colored with a yellow line to indicate that they are pushing the messages externally.

### Version 3.12.5

- Fixed: Default Values set on `Attributes` and `Parameters` not showing in the tree-view Model and diagram.

### Version 3.12.4

- Improvement: Associations can now be changed via a `Change Association` submenu with options to invert the relationship, update cardinality, and update navigability.

### Version 3.12.3

- Improvement: Improved `Aggregate` and `Package referenced` visualizations.

### Version 3.12.2

- Improvement: Newly created entities now have a default name of _NewEntity_ and not _NewClass_.
- Improvement: Added support for `Domain` and `Services` naming conventions for `Entities`, `Attributes` and `Operations`.
- Improvement: Updated help topics.

### Version 3.12.1

- Improvement: Added additional help topics.

### Version 3.12.0

- Improvement: Added `ctrl + space` and `double-click` shortcuts to `Operation` and `Constructor` mappings.

### Version 3.11.1

- Fixed: `Attributes` under `Classes` able to reference `DataContracts`. This shouldn't be allowed since `DataContracts` should not be related to what actually is persisted.
- Improvement: Updated icons

### Version 3.11.0

- Improvement: Added icons to the `Attributes`, `Operations` and `Constructors` on domain entities in the diagrams.
- Improvement: Changed colour of `Operations` in syntax highlighting to help with cognitive load.
- Improvement: Changed default colour of entities in diagrams to make text more readable with syntax highlighting now available in 4.3.2 of Intent Architect.
- Fixed: `Operations` uniqueness validation not taking parameters into account.

### Version 3.10.0

- Improvement: Certain element types will now show validation errors if their name is not unique.

### Version 3.9.1

- Improvement: It is now possible to use Data Contracts as Attribute types.
- Fixed: Data Contracts with generalizations would show as `TypeName` as opposed to `TypeName : DerivedType`.

### Version 3.9.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.
- Fixed: Renamed `New Domain Object` to `New Domain Contract`.

### Version 3.8.0

- Improvement: `Data Contract` elements no longer use the `Base Type` (since its a Type Reference) for doing inheritance but now it has its own `Generalization` association.

### Version 3.7.0

- Improvement: Updated icons.

### Version 3.6.0

- Improvement: Added support for [Syntax Highlighting introduced in Intent Architect 4.2](https://docs.intentarchitect.com/articles/release-notes/intent-architect-v4.2.html#syntax-highlighting-and-ctrl--click-navigation).

### Version 3.5.1

- Fixed: Minor fixes in visual and mapping settings.

### Version 3.5.0

- Fixed: Making a self-referencing association will no longer default to the Class name but suffix with `Reference`. Example: `Node` -> `Node` will have an association of `NodeReference`.

### Version 3.4.6

- Update : Ability to map from association source ends for `Constructor` and `Operation` mappings.

### Version 3.4.5

- Update : Ability to map from base classes for `Constructor` and `Operation` mappings.

### Version 3.4.4

- Added creation option for `Enum`s to `Diagram`s as it only existed in the tree view before.

### Version 3.4.3

- Parameters can now have default values.

### Version 3.4.2

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 3.4.0

- Added concept of `Data Contract`: a generic contract type that has attributes. This type is particularly useful in DDD environments where we want to pass data into constructors and operations.

### Version 3.3.10

- Updated display text of classes to show base class if inheriting.

### Version 3.3.8

- Update: `IsAggregateRoot()` will no longer consider `IsAbstract` models as Aggregate Roots.

### Version 3.3.6

- Domain settings: Allows specifiying default naming conventions for Attributes (e.g. `camel-case` or `pascal-case`).
- Validations to warn of duplicate Attributes and Classes names.