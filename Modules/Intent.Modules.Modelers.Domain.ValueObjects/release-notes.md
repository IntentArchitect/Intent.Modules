### Version 3.7.0

- Improvement: `Value Object`'s card now has square corners and a blue header that shades — a soft tint fading downward into the card rather than a flat band — capped at the usual ~40px header height, matching the Domain designer's own distinct identity. Title keeps its original colour. See `Intent.Modelers.Domain`'s release notes for the reasoning.
- Improvement: `Value Object` is now drawn as a blue card matching the rest of the Domain designer, with its attributes listed as rows. Blue is the "model structure" family's hue, shared with `Class`: blue reads as "a type in your domain model", and a Value Object sits a little away from `Class`'s brand blue so the two are still told apart.
- Improvement: The `Value Object` icon is now drawn entirely in its own blue, and the tree icon matches it. It previously mixed blue and amber, and its ring used `Class`'s exact brand blue, so it read as two unrelated things at once.
- Improvement: Minimum supported Intent Architect version raised to 5.1, as required by Module Builder 3.21.1.

### Version 3.6.5

- Improvement: `Value Object` elements now have a `New Association` context menu option (`ctrl + shift + c`) for composite associations to other Value Objects; associating a Value Object to an entity is now a validation error.

### Version 3.6.4

- Improvement: `Value Object` elements now carry the `Service Argument` trait, so they can be used as Service Operation parameter and return types.
- Improvement: Minimum supported Intent Architect version raised to 5.0, as required by `Intent.Common` 3.11.8.

### Version 3.6.3

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.

### Version 3.6.2

- Improvement: Added stereotype descriptions in preperation for Intent Architect 4.5.

### Version 3.6.1

- Improvement: Updated module icon

### Version 3.6.0

- Improvement: Upgraded module to use Intent Architect 4.3 metadata improvements.
- Improvement: Updated Value Object icon.

### Version 3.5.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 3.4.1

- Fixed: Operation return types can also now be Value Objects.

### Version 3.4.0

- New: Serialization Settings stereotype added.

### Version 3.3.1

- Fixed: Parameters not able to reference Value Objects.
