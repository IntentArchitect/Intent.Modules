### Version 4.5.0

- Improvement: `Domain Event` and `Domain Event Handler` cards now have square corners and a gold / violet header that shades — a soft tint fading downward into the card rather than a flat band — capped at the usual ~40px header height, matching the Domain designer's own distinct identity. Title keeps its original colour. See `Intent.Modelers.Domain`'s release notes for the reasoning.
- Fixed: The `Domain Event` card shown on a Services diagram had been left behind by the restyle — rounded corners, the old faint header and a greyed-out name — so the same event looked like two different things depending which designer you opened. It now matches the Domain card. It still shows the event's name and type only, without its properties, which is deliberate on an interaction diagram. The `Domain Event Handler` card in the same place was already correct.
- Improvement: `Domain Event` and `Domain Event Handler` are now drawn as cards matching the rest of the Domain designer, and the four event association lines share its colour and dash vocabulary. An unmapped Domain Event Origin Association is still drawn grey.
- Improvement: `Domain Event` takes gold, the colour it wore in the tree for years, shared with `Message` as the "something happened" family. `Domain Event Handler` moves to violet, the "reacts to an event" family it shares with `Integration Event Handler` — the two handlers previously shared one sea green and were told apart by shape alone, and now differ in hue as well. The handler loses the amber it wore previously: a family is one band of the colour wheel, and its two members started at opposite ends of it, so one of them had to move.
- Improvement: The `Domain Event` and `Domain Event Handler` icons have been redrawn to match their card accents — a gold bolt and a violet bolt in a rounded badge — and the tree icons now match the icons drawn on the cards.
- Improvement: Minimum supported Intent Architect version raised to 5.1. The restyled cards are built with Module Builder 3.21.1 and use the same card features as the rest of the Domain designer, which require that version; the module previously declared 4.5, which understated what it needs.

### Version 4.4.8

- Fixed: Added the missing `Intent.Modelers.Services` module dependency, which this module's code requires but did not declare.

### Version 4.4.7

- Fixed: User is now prompted to save the domain designer first when creating a domain event handler.

### Version 4.4.6

- Improvement: Domain Event mapping now supports mapping from inherited properties.

### Version 4.4.5

- Improvement: `Domain Events` support modeling inheritance.
- Improvement: Made `Source End` of domain events not navigable, this makes it possible to model Domain Events in different packages without dependencies.

### Version 4.4.4

- Improvement: `Publish Domain Event` association lines in the Services designer are now aligned with the Domain and dotted.
- Fixed: Critical issue with missing configuration of Mapping Options causing loss of metadata on save.
- Fixed: Unique name warning when modeling multiple domain events.
- Fixed: Inheritance properties not accessible in `Entity to Domain Event Mapping`.

### Version 4.4.3

- Improvement: Updated Properties icon and added syntax highlighting to visuals.
- Improvement: Added Suggestion to auto-create a `Domain Event Handler` element from the `Domain Event` directly from the Domain designer.
- Fixed: Can't reorder Processing Actions under a `Domain Event Handler`.

### Version 4.4.2

- Improvement: `Publish Domain Event` suggestion now only shows for aggregate roots

### Version 4.4.1

- Improvement: Updated module references

### Version 4.4.0

- Improvement: Added `[Processing Handler]` trait to `Domain Event Handler` elements.

### Version 4.3.0

- Improvment: Added `Suggestion` (4.4.x feature) to auto-create a `Domain Event Handler` element from the `Domain Event`.

### Version 4.2.2

- Improvement: Updated module icon

### Version 4.2.1

- Fixed: Subscribing to `DomainEvent`s was renaming Domain Event Handler if it had been given a name, it now only "Names" it if it is the default name.

### Version 4.2.0

- Improvement: Advanced mapping configurations updated to use new capabilities made available in Intent Architect 4.3 for a better experience.
- Improvement: Certain element types will now show validation errors if their name is not unique.

### Version 4.1.1

- Fixed: Made a change to Entity -> Domain Event mapping config to be forward compatible with 4.3.

### Version 4.1.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 4.0.1

- Improvement: Updated icon(s).

### Version 4.0.0

- Improvement: Upgraded module to support new 4.1 SDK features.

### Version 3.5.0

- Supports indicating Domain Events being triggered from Class Constructors and Operations in the diagrams.

### Version 3.4.2

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 3.3.5

- Update: Changed the shortcut from `CTRL + SHIFT + E` to `CTRL + SHIFT + V`. This is to avoid collisions with adding `Enums`.