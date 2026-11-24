### Version 6.2.0

- Improvement: `Message`, `Integration Command` and `Eventing DTO` now draw with fully rounded ends — a corner radius of half the card's own height, capped at 25px — instead of the rounded rectangle shared with the Domain and Services designers, giving Eventing its own distinct identity. A short, header-only card reads as a true pill; a card with several properties settles into a strongly rounded rectangle rather than stretching into a lozenge whose curved ends swallow the icon and title. The body is solid, like the other designers' cards, and the dashed accent border carries the identity on its own; the header band, divider and glow wash are hidden, and the `«Type»` line is a fully solid accent colour instead of 90%-opacity.
- Known limitation: `Anchor Segments` (where association lines attach) still assumes straight edges rather than a curved end, so a connector can meet the card slightly off its curve. Much less noticeable now the radius is bounded, but not reworked.
- Improvement: `Integration Command` and `Message` have moved from the old flat filled rectangle to the accent card used by the Domain and User Interface designers — accent-coloured header, icon, stereotype line and compact property rows. `Integration Command` takes yellow-green, its own "command leaving the process" family, sitting between the domain greens and the warm event hues; `Message` takes orange, the colour it wore in the tree for years, shared with `Domain Event` as the "something happened" family.
- Improvement: `Eventing DTO` is drawn as a card for the first time, in a pale gold. It belongs to the "plain data shape" family with `DTO` and `Data Contract`, all three deliberately muted so they read as data rather than as events — which is what keeps it distinct from `Domain Event`'s saturated gold, the hue nearest to it. This also settles an inconsistency carried through earlier builds of this version, where the release note and the palette table said `Eventing DTO` matched `DTO`'s sand while the model actually drew it in terracotta; it is now neither, and the note matches what ships.
- Improvement: `Generalization` is drawn for the first time — a hollow inheritance triangle on a solid pale gold elbow line, following `Eventing DTO`, which is what it connects. It was previously drawn in `DTO`'s sand, which no longer matched the cards at either end.
- Improvement: The tree icons for `Integration Command`, `Message` and `Eventing DTO` now match the icons drawn on their cards.
- Improvement: The `New Enum` context menu option now shows the same icon as the `Enum` element. A creation option's icon is a copy of the element type's icon taken when this module is generated, so it kept the pre-restyle glyph until the module was regenerated against the restyled `Intent.Common.Types`.
- Improvement: Now requires `Intent.Common.Types` 4.2.0-pre.0 or later, which carries the matching `Enum` tree icon. On an older version the menu and the tree would disagree again, the other way around.
- Improvement: Minimum supported Intent Architect version raised to 5.1, as required by Module Builder 3.21.1.
- Fixed: The module now declares its `Intent.Modelers.Services` dependency. Its API extensions compile against the Services designer API and it installs its own metadata into the Services designer, but the dependency was never listed, so a standalone install could leave it without that module.

### Version 6.1.0

- New Feature: Link an application's own copy of another application's integration event or command to the message it copies, with **Link To Published Integration Event** / **Link To Sent Integration Command**. These associations move here from Intent.Services.Guardrails.Contracts with their ids unchanged, so existing links keep working; installing this version updates Intent.Services.Guardrails.Contracts to 1.1.1 where it is installed.

### Version 6.0.6

- Fixed: Removed the obsolete Eventing Package on-load script, which marked every Services designer package as changed when it loaded.

### Version 6.0.5

- Improvement: Added AI Context (`Rules`) to the eventing designer settings, `Message`, `Integration Command`, and `Eventing Package` types, guiding AI modeling agents on ownership, cross-application saving, and to wire only the minimum for validation (`// IntentIgnore` + hand-write the rest) unless the user explicitly asks for full field mapping.

### Version 6.0.4

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.

### Version 6.0.3

- Improvement: Updated module documentation to use centralized documentation site.

### Version 6.0.2

- Improvement: Updated documentation and help topics

### Version 6.0.1

- Improvement: Improved the Eventing Designer Migration.

### Version 6.0.0

> ⚠️ WARNING
>
> This version removes the Eventing Designer and any integration message modeling will now need to be performed in the Services Designer.
>
> Any existing messages in the Eventing Designer can simply be used as is in the Services Designer, but existing subscriptions will need to be re-modeled by creating subscription associations from the messages to Integration Event Handlers.
>
> For more information refer to the [migration documentation](https://docs.intentarchitect.com/articles/application-development/modelling/services-designer/message-based-integration-modeling/message-based-integration-modeling.html#migrating-from-the-eventing-designer) or otherwise reach out to [Intent Architect Support](https://github.com/IntentArchitect/Support).

- Removes the `Eventing` designer from the application. All eventing related design work must now happen in the `Services` designer.
- Improvement: Added help documentation.

### Version 5.1.1

- Improvement: Updated module icon

### Version 5.1.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 5.0.3

- Improvement: `${application.name}.Eventing.Messages` package will now be created in the Services designer.

### Version 5.0.2

- Improvement: Added support for `Integration Command`s.

### Version 4.0.4

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 4.0.3

- Fixed: Updated package names from `Eventing.${application.name}` and `Eventing.${application.name}.Messages` to `${application.name}.Eventing` and `${application.name}.Eventing.Messages`.

### Version 4.0.2

- It is now possible to define and use DTOs.
- Utility methods for module authors to retrieve all used `EnumModel`s, `DTO`s or `Message`s.

### Version 4.0.1

- Fixed: Creating a new package will no longer create a new Application element. Only the first package will have an Application element.

### Version 4.0.0

- New: Designer rebuilt so that it now works off of a Diagram. Application is also now part of diagram and publish/subscribe metaphors are now associations.

### Version 3.3.3

- Eventing designer supports Messages, Publishers and Subscribers with this release.