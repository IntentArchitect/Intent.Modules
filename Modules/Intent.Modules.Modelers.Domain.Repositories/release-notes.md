### Version 3.7.0

- Improvement: `Repository`'s card now has square corners and a slate header that shades — a soft tint fading downward into the card rather than a flat band — capped at the usual ~40px header height, matching the Domain designer's own distinct identity (as opposed to the User Interface designer's look it previously shared). Title keeps its original colour. See `Intent.Modelers.Domain`'s release notes for the reasoning.
- Improvement: `Repository` is now drawn on Domain diagrams as a low-chroma slate card matching the rest of the designer, with its operations listed as rows. It previously had no shape at all. Slate is the colour a Repository wore in the tree for years, and the muted treatment is what marks it as stored state rather than behaviour — it no longer shares a colour with `Service Proxy`.
- Improvement: The `Repository` icon has been redrawn in the same slate as its card, and the tree icon now matches it. The previous icon was drawn in the blue used for `Class`, so a Repository read as an entity at a glance.
- Improvement: The `Model Repository` context menu option on an entity now shows that same icon. It had kept the earlier blue PNG.
- Improvement: Minimum supported Intent Architect version raised to 5.1. The restyled card is built with Module Builder 3.21.1 and uses the same card features as the rest of the Domain designer, which require that version; the module previously declared 4.5.18, which understated what it needs.

### Version 3.6.3

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.
- Improvement: Enhanced AI guidance around modeling Repositories

### Version 3.6.2

- Fixed: Updated `Intent.Persistence.SDK` to latest version to resolve compatibility issues.

### Version 3.6.1

- Improvement: Updated module documentation to use centralized documentation site.

### Version 3.6.0

- Improvement: Added [Invokable] trait to Repository Operations. A migration will add these automatically.

### Version 3.5.1

- Improvement: Added accelerator to easily create an entity repository as well as improved documentation.

### Version 3.5.0

- New Feature: Repositories can now have their own Operations modeled for both Bespoke and Entity-based Repositories.

### Version 3.4.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 3.3.3

- It is no longer mandatory to select an Entity Type for a repository.

### Version 3.3.2

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 3.3.1

- Updated supported client version to [3.2.0, 5.0.0).
