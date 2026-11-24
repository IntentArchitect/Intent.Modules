### Version 3.14.0

- Improvement: Domain cards now have their own distinct silhouette instead of sharing the User Interface designer's look — square corners instead of rounded, and a header that *shades*: a soft accent tint that fades downward into the card rather than a flat band of colour, always capped at the usual ~40px header height. It is blended in the same way the User Interface designer's headers are, but noticeably stronger, so the two designers stay easy to tell apart. Title and the `«Type»` stereotype line keep their original colours. Applies to `Class`, `Data Contract` and the Domain-diagram `Enum` here; `Repository`, `Domain Service`, `Stored Procedure`, `Domain Event`, `Domain Event Handler` and `Value Object` carry the same treatment from their own modules.
  - Two earlier passes in this same line of work were replaced, neither of them published. The first used a fully solid band with a knockout (light/dark) title; a real rendered diagram showed the saturated "glow" accents, built for a 7–14% wash, read as harsh at 100% opacity, and a memberless type's whole card turning solid colour was worse still. The second softened that to a flat 55%/70% tint, which fixed the harshness but still read as a hard block of colour against the rest of the card. The gradient replaces both.
- Improvement: The header's gradient wash layer — previously hidden behind the flat band — now carries the header itself: a vertical accent gradient over a light base tint, squared off to match the card's corners.
- Fixed: A type's name is no longer greyed out when it comes from a referenced package. The muting was a second signal on top of the dashed outline, and on a Services or Domain Interactions diagram — where every domain type is referenced — it fired on all of them, making the cards look disabled and the same entity look different depending which diagram you opened. The dashed outline still marks a referenced type.
- Improvement: An `Enum` placed on a Domain diagram is now drawn as a Domain card — square corners and a red accent-tinted header — instead of the rounded card it keeps everywhere else. The override is scoped to the Domain diagram, so the same enum shown in the User Interface or Module Builder designer is unaffected and `Intent.Common.Types` still owns the enum's own look. `Intent.Modelers.Services` 4.1.0 does the same in its own silhouette.
- Fixed: `resources/enum.svg` and `resources/enum-literal.svg` were left behind when an older Enum override was removed, so the new enum card would have disagreed with the tree icon. Both are now the current red glyphs taken from `Intent.Common.Types`.
- Improvement: On a diagram, `Data Contract` is now a card in a muted tan, replacing the flat purple-filled box 3.13.4 introduced. It joins `DTO` and `Eventing DTO` as the "plain data shape" family — all three now read as deliberately low-chroma next to the fully saturated `Domain Event` and `Message`, which is what separates the two families where their hues overlap. `Data Contract Generalization` takes the same tan. This costs `Data Contract` the teal it wore in the tree previously; teal sits in the operations part of the wheel and is no longer part of the data-shape story.
- Improvement: Domain diagrams have been restyled to match the User Interface designer. Every element type is now drawn as the same card — accent-coloured header, icon, stereotype line and compact member rows — with the accent colour saying what kind of type it is, and association lines share one colour and dash vocabulary. `Repository`, `Data Contract` and `Enum` are drawn as cards for the first time. Cards grow to fit a long type name or member, up to about 420px, past which the text clips rather than the card widening further.
- Improvement: Removed the ability to place a Diagram on a diagram. Diagrams keep their own diagram surface, their tree icon and their place in the Domain tree; they are simply no longer drawn as a node on another diagram. `Intent.Modelers.Services` 4.1.0 does the same.
- Improvement: The `New Enum` context menu option now shows the same icon as the `Enum` element. A creation option's icon is a copy of the element type's icon taken when this module is generated, so it kept the pre-restyle glyph until the module was regenerated against the restyled `Intent.Common.Types`.
- Improvement: Now requires `Intent.Common.Types` 4.2.0-pre.0 or later, which carries the matching `Enum` tree icon. On an older version the menu and the tree would disagree again, the other way around.
- Improvement: Minimum supported Intent Architect version raised to 5.1, as required by Module Builder 3.21.1.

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