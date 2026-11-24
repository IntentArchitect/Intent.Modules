### Version 1.3.0

- Improvement: `Stored Procedure`'s card now has square corners and a green header that shades — a soft tint fading downward into the card rather than a flat band — capped at the usual ~40px header height, matching the Domain designer's own distinct identity. Title keeps its original colour. See `Intent.Modelers.Domain`'s release notes for the reasoning.
- Improvement: `Stored Procedure` is now drawn as a green card matching the rest of the Domain designer, with its parameters listed as rows, and `Stored Procedure Invocation` lines are now styled in the same green. Neither was drawn before. Green is the "domain behaviour" family's hue, shared with `Domain Service` — a stored procedure is logic you invoke. This costs it the orange it wore in the tree previously; the warm part of the palette is now reserved for data shapes and events.
- Improvement: The tree icon for `Stored Procedure` now matches the icon drawn on its card.
- Improvement: Minimum supported Intent Architect version raised to 5.1. The restyled card is built with Module Builder 3.21.1 and uses the same card features as the rest of the Domain designer, which require that version; the module previously declared 4.5.18, which understated what it needs.

### Version 1.2.4

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.

### Version 1.2.3

- Fixed: Updated `Intent.Persistence.SDK` to latest version to resolve compatibility issues.

### Version 1.2.2

- Improvement: Updated module documentation to use centralized documentation site.

### Version 1.2.1

- Fixed: Removed incorrectly added `Map Result` option on a Stored Procedure.

### Version 1.2.0

- Improvement: Added `[Invokable]` trait to Stored Procedures.

### Version 1.1.5

- Improvement: Added stereotype descriptions in preperation for Intent Architect 4.5. 

### Version 1.1.4

- Improvement: Added documentation.

### Version 1.1.3

- Improvement: It is now possible to map Custom Repository operations to Stored Procedures calls and results so that Service Operations, Commands and Queries can now interact with Stored Procedures with output parameters.

### Version 1.1.2

- Fixed bug in script for Stored Procedure Parameter Settings for Target Filter Function.

### Version 1.1.1

- Improvement: It is now possible to use stereotypes on a repository Operation to make it call a stored procedure. A future release of this module will automatically migrate existing `Stored Procedure` elements into the stereotype paradigm and remove the `Store Procedure` element type.

### Version 1.1.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 1.0.0

- Improvement: Made stored procedure its own module.