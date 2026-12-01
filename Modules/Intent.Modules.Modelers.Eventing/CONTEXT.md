# Context: Intent.Modelers.Eventing

## Purpose

Defines the `Core Eventing Types` designer settings that extend the Services designer with message-based integration modeling: the `Eventing Package`, `Message` (Integration Event), `Integration Command` and `Eventing DTO` element types, plus their publish/subscribe associations. As of `6.0.5` it also carries the AI Context (`AI Settings.Rules`) that steers an AI _modeling_ agent's decisions about those elements.

## Architectural Decisions

- **AI Context lives on the designer/element settings, not only in a bundled skill.** `Intent.Eventing.Contracts` already ships a coding-agent skill (`MessageBasedIntegrationSkillTemplate` → `.agents/skills/message-based-integration-modeling/SKILL.md`) that states the same ownership and reuse rules. That channel reaches the wrong audience: a coding agent reads it from a consumer's generated output, _after_ the modeling decisions are already made. The agent that actually decides _where_ to create a `Message` or `Integration Command` is a modeling agent reading the model through `get_designer_schema` / `get_designer_element_details`, which surfaces `AI Settings.Rules` and never sees a consumer's `.agents` folder. So the guidance was added to the model itself, following the convention already used by `Intent.Modelers.Domain`'s `Domain Types` and `Intent.Modelers.Services.CQRS`' `Query`.
- **Both channels kept, deliberately.** The `Intent.Eventing.Contracts` skill was explicitly _not_ removed or migrated. The two serve different agents at different points in the lifecycle; `Intent.Eventing.Contracts` was left untouched (no version bump, no doc change) as part of this work.
- **Split by scope, not kept as one document.** Cross-cutting workflow (search the whole solution first, Package Reference over duplication, publish/subscribe wiring order, anti-patterns) sits on the `Core Eventing Types` **Designer Settings**. Narrow ownership rules sit on the **element types** they govern, so they appear exactly when an agent is about to create that kind of element: `Message` → owned by the publisher; `Integration Command` → owned by the _receiver_, which is the opposite of what the "Publish Integration Command" quick-create option does and therefore marked CRITICAL.
- **Eventing's card identity is a true pill (stadium), not the rounded rectangle Domain and Services
  share.** `Outer Rim`/`Body`/`Outline`/`Outline (Referenced)` all switched from the fixed-radius
  rounded-rect arc formula to one where the radius is **half the card's own height, capped at 25px**
  (`const r = Math.min(h / 2, 25);`, and `Math.min((h + 3) / 2, 26.5)` for the 1.5px-outset `Outer Rim`),
  so a short header-only card is still a true pill, while a taller one settles at a 25px radius. The body
  fill is solid (`#0d1117` / `#ffffff`, the same as Domain and Services), and the border is
  a dashed accent line (`Line Dash Array: "4,3"`, same pattern for both `Outline` and
  `Outline (Referenced)` — the referenced/local distinction still reads through `Title`'s existing
  muted-vs-full colour, so the two outlines no longer need their own different dash to carry it), and
  `Header Band`, `Header Divider` and `Header Wash` are all hidden (`Condition: return false`), not
  deleted. The `«Type»` stereotype line went from `rgba(acc,0.9)` to solid `rgb(acc)`. Applies to
  `Message`, `Integration Command` and `Eventing DTO` — all three live in this one module, unlike
  Domain and Services' satellites. Domain's silhouette is square + a shaded gradient header,
  Services' is rounded + a full-height left accent stripe; see `Intent.Modelers.Domain`'s `CONTEXT.md` for the
  full three-way comparison and the "home shape wins" rule for a type drawn on a foreign designer.
  - **The 25px cap exists because an uncapped `h / 2` does not survive content.** Shipped that way
    first, and a three-property `Eventing DTO` (~120px tall) drew a 60px radius: each cap became a
    60px semicircle, so ~120px of the card's width was pure curve, and the icon (`x+10`) and title
    (`x+46`) both landed *inside* the left cap. It read as a lozenge rather than a card. Capping at
    25 keeps a short header-only card a genuine pill while a taller one settles into a strongly
    rounded rectangle, and 25 < 46 guarantees the icon and title always clear the curve — so the
    icon/title positions never needed moving. Do not remove the cap.
  - **Still open: `Anchor Segments` assume straight edges**, so a connector can meet the card slightly
    off its curve. Less visible now the radius is bounded, but not fixed.
  - **Eventing deliberately has no header separation.** `Header Band`, `Header Divider` and
    `Header Wash` stay hidden, so the title and the property rows sit on one uninterrupted body —
    unlike Domain (shaded header) and Services (stripe + divider). Chosen over restoring the header
    when the silhouette was reworked; the dashed outline alone carries the family identity.
- **`Eventing DTO`'s shipped accent is terracotta (`216,138,116`/`158,72,48`), not the sand this
  module's own 6.2.0 release note and `Intent.Modelers.Services`' `CONTEXT.md` table both describe.**
  Found by reading this module's live Module Builder visual directly, not by trusting the prose. Left
  as-is here — recolouring it to match `DTO`'s actual sand, or correcting the words instead, is a
  maintainer call this change didn't make. See `Intent.Modelers.Services`' `CONTEXT.md` for where the
  table itself was corrected.
- **No `On Loaded` script on `Eventing Package` (removed in `6.0.6`).** The script (source was `DesignerMacros/src/eventing-designer-on-load`) existed to place the old Eventing designer's `Application` element on its diagram. That element type went with the Eventing designer in `6.0.0`, so the lookup never matched and every run just stamped `initialized-version=1` metadata on each package and expanded it. Because it looped over `getPackages()` rather than the package that loaded, and `Eventing Package` now lives in the Services designer, it dirtied every Services-designer package that lacked the key — including any created later. Narrowing it to Eventing packages was rejected: with no `Application` element left there is nothing for it to do. Nothing reads `initialized-version`; the copies already saved on consumer packages, and the one seeded by the `Intent.Modules.Modelers.Eventing.Metadata` sample harness, are inert and were left in place.

- **Integration Command Subscription and Integration Event Subscription moved here from Intent.Services.Guardrails.Contracts in `6.1.0` (user decisions, 2026-11-17).** Guardrails 1.0.0 introduced them (Integration Command → Integration Command, Message → Message, from an application's own copy of another application's message to the original), in its own `Guardrails Eventing Extension` designer settings. They belong with the element types they join, and keeping them in Guardrails was the only reason Guardrails depended on this module for designer metadata. Both move together: they are one feature, and splitting them would leave Guardrails depending on this module for half of it.
  - **IDs kept (hard constraint).** Consumer Services designers store an association by its type id, and the Link To options reference the target ends by id, so the association and end ids (`9073c828-…`, `ed77d7e5-…`, `855b4897-…` for commands; `75e953ed-…`, `0d828a77-…`, `cb3c248d-…` for events) are the ones Guardrails 1.0.0 shipped. Module Builder's cut and paste and copy and paste both issue new ids, so the elements were created by script and their ids then edited by hand in `Intent.Metadata`, which needs a reload in Intent Architect afterwards. Anything that re-creates these elements must keep the ids.
  - **No element extensions.** The Link To options sit directly in the `Integration Command` and `Message` element settings' context menus, since this module owns those element types. Settings, display functions and visuals are otherwise unchanged from Guardrails 1.0.0.
  - **AI rules reworded as this module's guidance.** The association rules say when to model a copy (only when the code keeps its own class for another application's message), copy → original, one per copy, same kind only, add the missing package reference before linking, and leave the copy unlinked when the original isn't modelled anywhere. The `Message` and `Integration Command` ownership rules ("never a copy") gained an Exception line pointing at these associations, so the two rule sets don't contradict each other.
  - **Interoperability with Guardrails.** Guardrails 1.0.0 and the published 1.1.0 still define the same association ids, and their dependency on this module (≥ 6.0.5) is met by `6.1.0`, so updating only this module would leave two definitions of each association. The hand-maintained `.imodspec` `<interoperability>` block therefore detects `Intent.Services.Guardrails.Contracts` and installs at least `1.1.1-pre.0`, the first version without them. The floor is a minimum, so it must sit above every published Guardrails version that still defines them: it was `1.1.0-pre.1` until Guardrails 1.1.0 shipped with the associations, which the floor then accepted. Verified in a sample consumer from both 1.0.0 and 1.1.0: updating this module moved Guardrails to `1.1.1-pre.0`, the links kept resolving with unchanged metadata, and only `Core Eventing Types` defined the types. The other direction is Guardrails' own `<dependency>` on this module at `6.1.0-pre.0`. Without it, updating only Guardrails left Eventing at 6.0.5, where neither module defined the associations and the package holding the copies failed to load (updating this module afterwards recovered it, with no data lost). With it, updating only Guardrails from 1.0.0 or 1.1.0 pulled this module to `6.1.0-pre.0` and the links resolved as above. Promote the interop version to `1.1.1` together with this module's release.

- **Message `Property` and `Eventing DTO-Field` types target the `[Data Transfer Type]` trait** (6.2.0, user decision 2026-11-27; written against 6.1.0-pre.1, but 6.1.0 was published without it). `Property` is shared by `Message` and `Integration Command`, so one setting covers both. Only Domain `Data Contract` implements the trait. The trait is referenced by id only, so the `Intent.Common` dependency is unchanged (see Intent.Modelers.Services' `CONTEXT.md`). No validation warns about using a Data Contract on a message: `Intent.Eventing.Contracts` generates a subscriber's own copy of it, the same way it copies the enums a message uses. Rejected: a warning that a subscriber can't see the publisher's Domain type, chosen at first and replaced once the copy was in scope.
- **A Data Contract on an integration message is for brownfield modelling only** (user decision 2026-12-01). Integration messages are cross-service contracts; typing one with a Domain Data Contract ties the wire shape to the publisher's Domain, so a Domain edit silently changes the message even though each subscriber generates its own copy. The capability exists to model existing systems whose messages already do this. `Property` and `Eventing DTO-Field` therefore carry `AI Settings` rules telling a modelling agent to use a Data Contract only when the existing code already does, and to use an Eventing DTO otherwise. Rejected: a validation warning, which would flag the brownfield models the feature is for. The matching rules on Services, CQRS and Domain are described in Intent.Modelers.Services' `CONTEXT.md`; keep the wording in step.

## Invariants & Constraints

- **`Package Settings` has no `Rules` in the generated designer settings.** `PackageSettingsPersistable` (in `Intent.Modules.ModuleBuilder/Model/Settings/`) declares no `Rules` property — unlike `DesignerSettingsPersistable`, `ElementSettingPersistable`, `AssociationSettingsPersistable` and the extension persistables. An `AI Settings` stereotype _can_ be applied to a `Package Settings` element (the stereotype definition allows it) but it is never serialized into `*.designer.settings`, so it never reaches a consuming agent. The `Eventing Package` naming/sharing guidance is therefore ALSO written into the `Core Eventing Types` designer-level rules, where it is actually emitted. The stereotype on `Eventing Package` itself is retained as documentation of intent and will start working for free if the persistable ever gains `Rules`.
- Element-level `<rules>` serializes as the **last** child of its `<elementSetting>`; the designer-level `<rules>` serializes immediately after `<name>`. This follows `XmlSerializer` property declaration order in the persistables — relevant if the generated file is ever inspected or diffed by hand.

## Module Interactions

- **Intent.Eventing.Contracts** — ships the parallel coding-agent skill; intentionally unchanged (see above).
- **Intent.Modelers.Services / .EventInteractions** — host designer and interaction wiring the rules refer to (Publish/Subscribe Integration Event/Command, Integration Event Handler).
- **Intent.Services.Guardrails.Contracts** — defined the subscription associations up to 1.1.0; depends on this module from 1.1.1 and names the Link To menus in its reverse-engineering skill and README. Detected through `<interoperability>` (see above).

## Superseded

- **"`modelers/Core Eventing Types.designer.settings` is intentionally left stale; a Software Factory run is still owed."** The `6.0.5` AI Settings work was applied straight to the Module Builder model without a Software Factory run. That run happened during the `6.0.6` work: the generated file differed only by the removed `On Loaded` macro, so the AI rules were already in it and nothing is owed.
