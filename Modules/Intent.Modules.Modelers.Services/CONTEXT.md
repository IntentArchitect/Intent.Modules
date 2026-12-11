# Context: Intent.Modelers.Services

## Purpose
Defines the Services designer: Services, Operations, Parameters, DTOs and DTO-Fields, plus the
Service Settings group whose naming conventions rename those elements as users create and edit them.

## Architectural Decisions
- **Naming conventions go through one shared script.** Every naming handler calls
  `applyNamingConvention(element, "<field title>")` from the `Naming Convention Scripts` Script element
  under the Services Types designer settings, declared as the handler's dependency. Rejected: the previous
  per-handler copies that looked up the settings group and field by raw GUID. They were unreadable, and
  they drifted: Service had picked up the Operation field by copy-paste.
- **Fields are looked up by title; the settings group by id.** The group id is held as a named constant
  inside `applyNamingConvention`. Rejected: looking the group up by its title ("Service Settings"),
  because group titles are not guaranteed unique across installed modules.
- **Parameters name themselves.** The Parameter element has its own On Created and On Name Changed
  handlers using `Parameter Naming Convention`, the same pattern as the Domain designer's Attribute.
  Rejected: the former Operation On Changed handler. It camel-cased every child Parameter on any
  Operation change and ignored settings. It was added incidentally in 2022 with no recorded reason.
- **`Parameter Naming Convention` defaults to Camel Case.** This was a user decision, to preserve the
  behaviour apps had before the setting existed. The other naming fields default to Manual.
- **Services follow `Entity Naming Convention`.** This was a user decision; previously they followed
  `Operation Naming Convention`. "Entity" is a legacy title carried over from the Domain designer. It
  is kept, with only the hint reworded, because renaming the title would rename the generated
  `EntityNamingConvention()` C# accessor that downstream code may call.
- **Operation parameter and return types target the `[Service Argument]` trait.** Other modules opt their
  elements in by implementing the trait, so Services lists no foreign element types. Rejected: adding
  each element type to the target types directly, because that would need Services to depend on every
  module that owns one.
- **DTO-Field types target the narrower `[Data Transfer Type]` trait** (4.1.0), not `[Service Argument]`. DTO-Field
  is also the property element of Commands and Queries, so this one setting covers DTO, Command and Query properties.
  Only Domain `Data Contract` implements the trait, so a DTO can hold a Data Contract but never a Domain entity or
  Value Object. Rejected: targeting `[Service Argument]` here, which would offer entities on public contracts.
- **A Data Contract on a DTO-Field is a brownfield accommodation, not a recommended pattern** (user decision
  2026-12-01). It exists so an existing system whose DTOs, Commands or Queries already expose a Domain type can be
  modelled as it is. On new designs it couples the API contract to the Domain (a Domain edit silently changes the
  API), so `DTO-Field`'s `AI Settings` rules tell a modelling agent to use it only when the code already does, and
  otherwise to create a DTO and map in code. Rejected: blocking it with a validation warning, which would fire on the
  brownfield models the feature exists for. The same rule sits on CQRS `Command`/`Query`, Eventing `Property`/`Eventing
  DTO-Field` and Domain `Data Contract`; keep the wording in step across all of them.
- **Mapping a Data Contract field is left to code** (user decision 2026-12-01). The Domain Interactions mapping
  designer can't map a Data Contract-typed field (it isn't a mappable leaf, and has no mappable children as a source).
  That's accepted: new applications don't get the CRUD modules by default and mapping code is written by AI agents, so
  the handler passes the value through, or converts it, in code.
- **Services keeps its `Intent.Common` dependency and client floor where they were.** This holds for
  `[Data Transfer Type]` too (from Intent.Common 3.11.11). It refers to the
  trait by id only in designer settings, with no code reference. With an older `Intent.Common`, nothing
  implements the trait and no extra types are offered, but nothing fails. Rejected: raising the dependency
  to 3.11.8, because that would raise Services' minimum client to 5.0 for no functional gain.
- **Diagrams keep the name they are created with, like every other element.** `New Diagram` is a Run
  Script Option that names the Diagram after its parent and opens it for renaming. The original Element
  Creation Option is kept but hidden, so Diagram stays a creatable child type for scripts. This matches
  Intent.Modelers.Domain: see its `CONTEXT.md` for the reasoning and invariants, and change all three
  modules together.
- **The creation-time mapping dialog is driven from `Invocation Mapping`'s Is Required Function.** The 5.x client
  (checked 5.0 to 5.4) evaluates a mapping setting's Is Required Function in one place only: about 100 ms after a user
  creates the association from a context menu. When it returns true, the client opens that mapping's dialog without
  waiting on it. Scripts, AI agents and a later `Map Call Operation` never reach it. The function:
  - creates the mapping and its invocation end, so the dialog opens pre-filled;
  - opens the dialog itself;
  - takes the mapping straight back out of the model, since the dialog has already taken its snapshot (Done saves the
    dialog's result as the mapping, and Cancel leaves the invocation unmapped rather than half-mapped with a warning);
  - returns false, so the client opens no dialog of its own.

  This function is the only place the mapping is created. `Perform Invocation` has no On Created handler, so an
  invocation created by a script or an AI agent is unmapped (a grey line, no warning), and no dialog opens for it.
  Helpers that need a mapped invocation (the CQRS proxy and repository helpers in `DesignerMacros`) call
  `createAdvancedMapping` and add the invocation end themselves.
  Rejected: keeping On Created's mapping pre-creation. It ran for every creation, so every AI- or script-created
  invocation got a mapping the agent never asked for, and the hook needed a "put it back if no dialog was shown"
  fallback.
  Rejected: On Created owning the dialog. It cannot tell a user from a script. The dialog is blocked for AI agents, so
  the handler deleted the mapping and restored only the bare pre-created one, losing an AI script's own mappings. Bulk
  scripts also needed an opt-out tag across ProxyInteractions and DomainInteractions; that was tried and reverted.
  Rejected: deleting the mapping on Cancel while it stayed in the model. When the function returns false, the client
  calls `goToError()` on a new association that has warnings. On an association end, that runs the first error's
  click action, which opens the dialog for the half-mapped mapping. Angular Material's show cancels an open dialog, so
  ours flashed and closed. Rejected: waiting for a client fix, which the user decided against for now.

- **Every drawn type uses one card visual, and its accent colour is the only thing that varies.** Ported
  from `Intent.Modelers.UI`'s 2.0.0 system via `Intent.Modelers.Domain` 3.14.0 — read both CONTEXT.md
  files for the card geometry, the row segments and zebra, the anchors, the line vocabulary and the OKLCH
  normalisation rule, none of which is repeated here. The governing principle is **the accent names the
  role; the icon and the guillemet line name the type** — but a role is now a **BAND of the hue wheel, and
  each type takes its own hue inside that band**. This is the one palette table for all three designer
  families; it supersedes the per-family one that used to live here, and nothing else should re-derive it.

  | Family | What it means | Band | Types (dark / light) |
  |---|---|---|---|
  | Type definitions | a named set of values | red, 355–5° | `Enum` + `Enum-Literal` `232,104,109`/`189,32,37` |
  | Data shapes | a plain data payload, muted | tan–sand–gold, 25–51° | `Data Contract` `210,158,120`/`140,96,54`, `DTO` `211,185,151`/`136,108,74`, `Eventing DTO` `214,204,150`/`140,126,78` |
  | Events | something happened, saturated | orange–gold, 21–47° | `Message` `240,130,70`/`190,78,20`, `Domain Event` `242,206,74`/`158,128,8` |
  | Outbound integration | a command leaving the process | yellow-green, 86° | `Integration Command` `154,217,74`/`96,160,28` |
  | Domain behaviour | logic you invoke | green, 100–136° | `Stored Procedure` `140,200,110`/`74,134,46`, `Domain Service` `86,187,113`/`5,135,61` |
  | Operations | an inbound contract | mint–cyan, 158–188° | `Query` `100,208,168`/`30,138,110`, `Command` `55,190,211`/`11,123,140`, `Service` `7,182,207`/`7,125,153` |
  | Model structure | the model itself | blue, 194° (`Value Object` excepted, see below) | `Class` `9,196,255`/`0,112,192`, `Value Object` `245,162,74`/`184,102,15` (orange, 31°) |
  | Persistence | stored state, low chroma | muted violet, 260° (S ~46) | `Repository` `167,144,214`/`92,69,154` |
  | Reactions | logic that responds to an event | violet, 245–261° | `Domain Event Handler` `146,138,238`/`76,64,180`, `Integration Event Handler` `170,130,246`/`104,54,196` |
  | External boundary | a call leaving the system | purple, 279–297° | `Service Proxy` `190,134,220`/`126,66,170`, `Api Gateway Route` `208,132,212`/`148,60,156` |

  **Every element type has a colour of its own — no two share an exact value.** That requirement is what
  forced role coding from "same role, same value" into "same role, same band": the two were previously
  expressed as identical literals (`Repository` and `Service Proxy` were the same teal; both event
  handlers the same sea green), which the uniqueness rule makes impossible. A band carries strictly more
  information than a shared literal did — which family, *and* which member of it.
  - **The angles are sRGB HSL hue, not OKLCH hue.** Checking a value against its band in the wrong space
    reports almost every type as out of band. OKLCH is still what the L/C normalisation rule uses; only
    the band membership is HSL.
  - **Verify the palette mechanically, not by reading it.** Neither a build nor model validation can see a
    colour. Extract every `const acc` pair from the generated `*.designer.settings`, group by element
    type, and assert each type has exactly one pair across all its copies and that no pair is used by two
    types; then convert each to a hue and check it against the band above.
- **`Repository` is purple and `Value Object` orange because the maintainer asked (2026-11-27).** Both
  were in band before: Repository slate `#93a3c6` (221°) and Value Object blue `#50aafa` (208°). Each now
  sits in another family's hue band, accepted knowingly, and is told apart some other way.
  - **`Repository` at 260° is inside the Reactions band (245–261°).** It is separated from the two event
    handlers by chroma, about S 46 against S 75–90. That keeps the "stored state is low chroma" idea; the
    hue moved, not the muting. It sits closest to `Integration Event Handler` (262°, S ~88), and both can
    appear on one Services diagram. If they get confused there, drop Repository's saturation further
    rather than rotating it back towards slate, which is the colour the maintainer asked to leave.
  - **`Value Object` at 31° (S ~90) is in the warm region, between `Message` (21°) and `Domain Event`
    (47°), 6° from `Data Contract` (25°, muted).** On a Domain diagram it is told apart from
    `Data Contract` by chroma, and from `Domain Event` by 16° of hue. `Message` lives on Eventing and
    Services diagrams, where a Value Object is not drawn.
  - **The Value Object glyph's blue ring took the new orange** (`#09c4ff` / `#0070c0` became
    `#f5a24a` / `#b8660f`). Its amber cube (`#fee04f` → `#f99f21`) was kept, so the icon is now one warm
    family.
  - Changed in `Intent.Modelers.Domain.Repositories` (card, `repository.svg`, tree and menu icons),
    `Intent.Modelers.Domain.ValueObjects` (card, `value-object.svg`, tree icon) and
    `Intent.Modelers.Services.DomainInteractions` (the Services-diagram `Repository` card and
    `respository.svg`).
- **Data shapes and Events share a hue region and are separated by CHROMA, not hue.** `Message` 21° sits
  4° from `Data Contract` 25°, and `Domain Event` 47° sits 4° from `Eventing DTO` 51°. Legacy put all four
  in the warm band and all four have strong colour memory, so rather than move two of them the families
  overlap and separate by saturation: data shapes are muted (~S 40–50), events fully saturated (~S 85–90),
  roughly a 2× chroma difference in OKLCH. Silhouette separates them again — Eventing cards are bounded
  pills, Domain cards square with a shaded header, Services cards rounded and frameless (see below). **This is
  the weakest join in the design and the first thing to check on a canvas**; if it ever fails, move a
  family rather than compressing the chroma gap further.
- **Resolved: `Eventing DTO` is a pale gold, and the prose now matches the model.** It previously shipped
  terracotta while both the 6.2.0 release note and the table here said it matched `DTO`'s sand — an
  inconsistency that sat open for a maintainer decision. It is now neither: it takes its own hue inside
  the Data shapes band, the release note was corrected to match, and the Eventing `Generalization` line
  (which connects two `Eventing DTO`s and had been drawn in `DTO`'s sand) now follows it.
- **The shipped Services card is frameless: a rounded body with no fill and no outline, and its accent
  appears only on the tinted glyph disc behind the type icon.** This applies to `Service` and `DTO` in
  `Services Types.designer.settings` since `462589fa2` (2026-11-30, "Modeler restyle follow-ups"). The
  record below describes the earlier stripe card that the frameless card replaced. Keep it as history,
  and check the settings before copying either pattern to a new Services card. The `Interface` card in
  `Intent.Modelers.Types` keeps an approved framed stripe for Services on purpose: it marks an
  abstract type, not a Services type (team decision, 2026-12-09).
- **Superseded: Services' card identity was a neutral header with a 6px accent stripe running the full
  height of the left edge, keeping the rounded corners `Intent.Modelers.UI` draws everywhere.** Unlike
  Domain's solid band, this repurposes the existing `Header Band` layer rather than adding a new one:
  its path became a vertical bar at the left edge and its fill went from a translucent wash to solid
  `rgb(acc)`.
  - **The stripe traces the card's own left edge rather than being a plain rectangle**, which is what
    lets it reach the very top and bottom without poking out of the rounded corners:
    `M${x + 6},${y} a6,6 0 0 0 -6,6 v${h - 12} a6,6 0 0 0 6,6 v-${h} z` — down the top-left arc, down
    the left side, round the bottom-left arc, then straight back up the inner edge at `x + 6`. The
    two arcs are the card's own corner arcs reversed (sweep flag `0` instead of `1`), so the stripe
    can never disagree with the body outline. Width is 6px because it is bounded by the 6px corner
    radius; that is not a free parameter — a narrower bar cannot follow the curve.
  - It was originally a plain inset rectangle (`M${x},${y + 6} h5 v${h - 12} h-5 z`, 5px wide, held
    6px clear of the corners top and bottom). That stopped visibly short of both ends, which read as
    unfinished. Do not "simplify" it back to a rectangle. `Header Divider`
  was recoloured to the same flat neutral grey the row-level `Group Separator` already used elsewhere
  in this file, instead of a tinted accent line, and `Header Wash`'s gradient is hidden
  (`Condition: return false`), not deleted. Title is unchanged — unlike Domain, Services' identity
  does not knock out the title colour, since the header stays neutral rather than becoming solid
  accent. Applies to `Service` and `DTO` here, and from their own modules to `Command`, `Query`,
  `Integration Event Handler` and `Service Proxy` — copy the pattern there, not the band.
  - Domain's silhouette is square + a shaded gradient header; Eventing's is fully rounded ends
    (capped at a 25px radius) with a solid body and a dashed accent border. The three designers were
    given different treatments on purpose, so a
    diagram is identifiable by silhouette alone, not just by hue. See `Intent.Modelers.Domain`'s
    `CONTEXT.md` for the full three-way comparison and the "home shape wins" rule for a type drawn on
    a foreign designer's diagram.
- **The `«Type»` caption sits ABOVE the name, as a kicker (maintainer's call, 2026-11-27).** Type first,
  then name, so the kind of element reads before its identity. The caption's accent colour
  (`sh(g, theme.isDark ? 0.05 : -0.05)`) was already Services' own; the Domain cards adopted it in the
  same change.
  - **Geometry:** the caption is at `y + 10` (14px tall), the title at `y + 24` (17px). The two-line
    block still spans `y + 10` to `y + 41`, so the symbol and the header height did not move. Only the
    two `Y` positions swapped.
  - **Applied everywhere the Services layout appears:** `Service`, `DTO` and `Enum` here;
    `Command` / `Query` (CQRS); `Integration Event Handler`, `Message`, `Integration Command` and
    `Eventing DTO` (EventInteractions); the Domain types on a Services diagram (DomainInteractions);
    and `Domain Event` / `Domain Event Handler` (Domain.Events' Services extension). A new Services card
    should copy this order.
  - **The first sweep missed six cards, caught later from a screenshot:** `Api Gateway Route`
    (Metadata.ApiGateway) and `Service Proxy` (Types.ServiceProxies), both global compact cards, and the
    global header cards for `Message`, `Integration Command` and `Eventing DTO` (Eventing) and `Enum`
    (Common.Types). They were missed because the sweep followed the Services-diagram overrides, and these
    six are **global** visuals in modules whose cards were never on that list. The compact cards follow
    `Command`: `Api Gateway Route` always has a third (route) line, so caption `y + 12`, title `y + 24`,
    symbol and glyph disc on `y + 17.5`; `Service Proxy` has none, so caption `y + 10`, title `y + 24`.
    The header cards follow the Domain card: caption `y + 4`, title `y + 19`. To check for stragglers,
    compare the `Y` of the `return getName();` text draw with the plain-guillemet one across every
    `modelers/*.designer.settings` — the caption's must be the smaller. The UI designer's cards put the
    caption below the name by their own convention and are deliberately excluded.
  - **A `DTO` card lists every field (maintainer's call, 2026-11-27).** It previously drew a header
    only.
    - **How it was built:** a `DTO-Field Visual` child row was cloned from `Service`'s
      `Operation Visual`, with three changes: the type list is `["DTO-Field"]`, the rows start at
      `parent.y + 54` (the DTO's head has no route line, as on `Enum`), and the icon is `field.svg`.
    - **Same as an operation row otherwise:** 22px rows, a 16px icon at `x + 6`, and 12px text at
      `x + 28`. The text has no colour of its own, so the `DTO-Field` display function's syntax
      highlighting colours name and type.
    - `Group Separator` was not copied: a DTO has one child row type, so it would never draw.
    - `Eventing DTO` (EventInteractions) was not changed in this step.
  - **Member rows start flush with the header glyph disc (maintainer's call, 2026-11-27).** The disc's
    left edge is `x + 5`, so every row's `Icon` is at `x + 6`. `Group Separator` runs from `x + 6` to `w - 12`.
    - **The icon-to-text gap is 6px** (16px icon at `x + 6`, so text at `x + 28`), on Services and Domain
      cards alike. It was 14px (12px on `Enum` literals), which the maintainer called "very large". The
      16px glyphs carry about 1px of internal padding, so the gap reads as about 7px. Each row's `Text`
      Width grew by the same amount. Applied by the same visual walk as the row shift, in every module
      listed below.
    - Before, rows were indented 10px or more past the disc: `Icon` at `x + 16` on native cards, `x + 14`
      on `Enum` literals, and `x + 24` on the Domain types (DomainInteractions). The maintainer read that
      as too much left gap.
    - Applied to every visual that has a `Glyph Disc` layer, across `Intent.Modelers.Services`,
      DomainInteractions, EventInteractions, Domain.Events' Services extension and
      `Intent.Modelers.Types.ServiceProxies`. The header text stays at `x + 54`, so a row now starts left
      of the name. That is intended: the rows hang from the icon, not from the title.
  - **A card with an HTTP route is balanced optically, not by box centre (2026-11-27).** `Service`,
    `Command` and `Query` add a third, monospace route line at `y + 41`. The maintainer said those cards
    "appear aligned too high". Measured on a render, the three text boxes were exactly centred on the
    glyph disc (both at `y + 32.5`), but the text didn't look it:
    - **The line gaps were uneven:** 8px of empty space between the caption and the name, but only 5px
      between the name and the route.
    - **The weight sat low:** the bold name and the bright route put the ink's weighted centre about 4px
      below the disc centre, so the disc looked high.
    - **The fix, on route cards only, with no text change:** the disc and `Symbol` move down 3px (glyph
      top from `y + 14.5` to `y + 17.5`, so the disc centre is at `y + 35.5`), and the caption moves
      down 2px (`y + 12`), which evens the gaps. Cards without a route are unchanged (glyph `y + 7.5`,
      caption `y + 10`). The disc's bottom, `y + 58.5`, stays inside the card's 60px rounded height and
      above `Service`'s first operation row at `y + 64`.
- **`Command` and `Service` now sit at the SAME hue (188°), and are separated by chroma alone.** This is
  a deliberate, user-made call: `Command` was asked to read as blue as possible, and 188° is the top of
  the Operations band. Hue does no separating work for this pair any more — what distinguishes them is
  **saturation and lightness only** (`Command` `55,190,211` at S 64, `Service` `7,182,207` at S 93, with
  `Command` the lighter of the two). That was judged viable while the Services silhouette drew its
  accent as a **solid, full-opacity 6px left stripe**, where a saturation difference survives intact.
  The frameless card now in use carries the accent only on a translucent glyph disc (0.18 / 0.14
  opacity), which is the low-opacity case where the two become hard to tell apart. Re-check this pair
  on a canvas. **This
  is the single most fragile pair in the palette** — more so than Data shapes against Events, which at
  least differ in hue — and the first thing to re-check if the Services card treatment ever changes.
  - **188° is the ceiling, not a preference.** Past it lies `Class`'s brand blue at 194°, only 6° away;
    a cross-family collision with the Domain hero type is worse than an in-family one with `Service`, and
    `Class` cannot move. If `Command` must be distinguished from `Service` again without giving up blue,
    **lower `Command`'s chroma further rather than rotating its hue** — the band has nothing left above.
  - The old teal that `Service Proxy` and `Repository` shared is gone — they are now purple and muted violet,
    in different families — so the *former* three-way crowding (Service/teal/Class) no longer exists.
    This is a different, deliberately accepted one.
- **Other pairs sit close and are accepted:** `Repository` 260° against `Integration Event Handler` 262°,
  separated by `Repository`'s deliberately low chroma rather than by hue (see the bullet on Repository and
  Value Object above); and `Integration Event Handler` 261° against `Service Proxy` 279°, which are adjacent bands by design.
- **Five types could not keep their legacy hue, and each was escalated rather than absorbed.** Role
  banding costs four types their familiar colour that pure legacy anchoring would have kept (13 of 18
  types keep it, against 17 of 18); `Domain Service` moves either way. Three of the five are pairs whose
  two members started at opposite ends of the wheel, so exactly one of each had to move whichever way the
  band was drawn:
  - `Data Contract` teal → muted tan — teal is 176°, inside the Operations band, and `Data Contract`
    belongs with `DTO`. Moving it to blue instead would still have lost teal, so it bought nothing.
  - `Stored Procedure` orange → green, because the warm region is fully taken by Data shapes and Events.
    The alternative was making Domain behaviour the warm family and moving `Domain Service` instead.
  - `Domain Service` cyan → green — cyan at 189° is inside the Operations band and 5° from `Class`.
  - `Command` blue → a blue-leaning cyan at 184°, because `Class` holds brand blue and splits the cool
    region, so Operations has to sit entirely below it. Putting Operations above `Class` at indigo would
    have cost `Query` its mint *and* pushed `Service` out of the family — two types instead of one.
    - **188° is a maximal concession toward the legacy blue, reached in two steps, not a free choice.**
      It first shipped at 177°, where the green channel still led the blue one (G-B = +8) and the card
      read as a green-teal. Asked to read bluer, it went to 184° (B-G = +10, just past the 180° point
      where blue overtakes green), then to **188°** (B-G = +21) when that was still not blue enough —
      the user explicitly accepting that this makes it near-identical to `Service`. The legacy blue was
      **210°**, which is unreachable: `Class` sits at 194° and `Value Object` at 208°, so the band does
      not extend there and no amount of nudging will reach it. Do not read "cyan" in older notes as
      meaning it should sit mid-band, and do not "restore" it to 177° or 184° to recover separation from
      `Service` — that separation was knowingly traded away.
  - `Domain Event Handler` amber → violet, the pair case above.

  **Do not quietly "restore" any of these to its legacy hue.** Each one has a band that depends on it, and
  reverting one re-creates either a duplicate value or a cross-family collision.
- **An element visual resolves in two scopes, and a diagram-scoped one wins.** A visual under
  `elementSetting` → `visualSettings` is global and renders wherever the type is shown; one under an
  `elementExtension type="Diagram"` → `diagramSettings` → `elementVisualSettings` overrides it on that
  diagram only. The bare icon-and-caption that `Class`, `Domain Service`, `Stored Procedure`,
  `Integration Command` and `Message` showed on the interaction diagrams were diagram-scoped overrides
  **masking finished global cards**, so the fix was to delete them, not to author five more cards. The
  deletions are in `Intent.Modelers.Services.DomainInteractions` and `.EventInteractions`.
  - `Repository` is the exception: its teal card is scoped to the **Domain** diagram, so Services has no
    global to fall through to. Its override is restyled, not deleted. Check for a global before deleting
    an override.
  - `Class` is the second exception, found by review. Falling through to the global card made entities
    list their attributes on a Domain Interactions diagram, where they grew tall enough to crowd it, so
    a **simplified** override was authored back — the same card, listing constructors and operations
    only. See `Intent.Modelers.Services.DomainInteractions`' `CONTEXT.md` for why that shape, and for
    the duplication it costs.
- **A `Diagram` is not drawn on a diagram, and has no element visual at all.** 4.0.16 added one; the
  restyle gave it a neutral grey card; 4.1.0 removed both, on the decision that diagram-on-diagram is
  not functionality this designer needs. `Diagram{Element Settings}` now holds only its
  `Diagram Settings`, which is what makes a Diagram *be* a diagram — deleting the
  `Element Visual Settings` takes away only the card, so existing diagrams, the tree node and the
  `Comment Association` target list are untouched. `Intent.Modelers.Domain` 3.14.0 removed its own at
  the same time, so the two designers match. Its visual was **diagram-scoped**, under
  `Diagram{Element Settings}` → `Diagram Settings` → `Element Visual Settings`, where Services' was
  global — so a check that reads only the Element Settings' direct children reports Domain as having
  none when it has one. Grep the generated `.designer.settings` for `visualSettings type="Diagram"`
  instead; that finds both scopes. `Intent.Modelers.UI` still declares one and keeps it deliberately: it
  is diagram-scoped, so it does not leak into any other designer — do not "align" it away.
  `resources/diagram.svg` is kept because it is the source of the base64 tree icon on the `Settings`
  stereotype, which is independent of the card.
- **`Enum`'s global card lives in `Intent.Common.Types`, the module that owns the type — and each
  restyled family now overrides it on its own diagram.** The Common.Types global is still the single
  source for the type's own look and is what UI, Module Builder and any designer without an override
  draw. On top of it, this module scopes a gold `Enum` card in the Services silhouette to the Services
  `Diagram`, and `Intent.Modelers.Domain` 3.14.0 does the same in its square one, so an enum reads as
  part of the diagram it sits on rather than as the one rounded card among square or striped neighbours.
  - **This reverses an earlier decision, deliberately — but a very recent one.** Domain briefly
    declared an `Enum` visual; it was diagram-scoped, not a competing global, so there was never a
    race, but it was removed because it put a type's appearance in a module that does not own it,
    and because Common.Types' own global was then the legacy filled rectangle. **Do not go looking
    for that override in git history — it was built and deleted inside this same unpublished
    restyle line and was never committed**, so `git log -S 'visualSettings type="Enum"'` on either
    module's generated `.designer.settings` returns nothing, and the only committed Enum visual has
    always been Common.Types' global. (The orphaned pre-restyle `enum.svg` left in Domain's
    `resources/`, itself never committed, was the only physical trace.) Treat the removal as a
    working note rather than settled precedent. Both halves of its reasoning have since moved:
    the global is now the finished gold card, so an override is an addition rather than a stand-in
    for a missing one, and the restyle gave each family a silhouette that did not exist when the
    call was made — which is precisely what an enum now fails to match. The ownership objection
    still stands and is simply accepted as the price.
  - **The cost is the duplication `Class` already pays.** Each override is a copy of that family's
    own hero card — Domain's of `Data Contract`, this one of `DTO` — so a change to either
    silhouette has to be mirrored into its enum card by hand. Restyle the hero first, then copy.
  - **Eventing cannot have one.** It extends the Services `Diagram` rather than declaring its own,
    so its pill-shaped `Message`, `Integration Command` and `Eventing DTO` share a diagram with
    `Service` and `DTO`. One diagram means one override, so an enum beside a pill wears this card.
  - **`Type-Definition` needs nothing**: it has no element visual at all in Common.Types, so it is
    never drawn as a card and there is nothing to override.
  - **Each overriding module needs its own `enum.svg` and `enum-literal.svg` under `resources/`,**
    because a `Draw Svg Resource`'s `Resource Path` resolves against the declaring module. Domain's
    `enum.svg` was still the pre-restyle red glyph left behind by the removed override and had to be
    refreshed from Common.Types — re-copy both files into both modules whenever Common.Types redraws
    them, or the card and the tree icon drift apart.
  Do the owning module's card first and confirm it renders before removing a foreign declaration, so
  the type is never left with no visual. Rejected: retargeting a declaration into a module that does
  not own the type as a substitute for the global — `Intent.Modelers.UI`'s CONTEXT.md carries a
  standing warning about foreign-element visuals being "corrected" into the wrong place.
- **Row 2 shows the type AND the route, side by side, copying `Intent.Modelers.UI`'s `Page` card.**
  `«Command»` then `POST api/orders`, on one 15px line at `y + 21`, under the name. The header stays
  **40px / two rows** on every card. Applies to `Command`, `Query`, `Service` and `Api Gateway Route`.
  - **Match UI's implementation, do not re-derive it** (`User Interface Core Types.designer.settings`,
    the `Page` visual). Two details are not guessable and were got wrong first time by inventing them:
    - The route's `X` is `x + 46 + <the same expression that sizes the type label> + 6`. Both must use
      the *identical* width expression or you get a visible gap or an overlap as the type name varies.
    - The route is **monospace** (`'Cascadia Mono', Consolas, monospace`, 11px) and returns the
      rich-text form `[{ text: label, cssClass: "function" }]`, which picks up the theme's **syntax**
      colour — that is why a route is orange rather than the card accent. Drawing it in `rgb(acc)`
      looks deliberate and is wrong: a route should read the same wherever it is drawn.
  - **Rejected: a three-row header (name / type / route) at 56px.** Built and reverted. It worked —
    the height was a conditional *constant* (`hasRoute ? 56 : 40`), never `h`, so it did not
    reproduce the self-referential collapse — but it needed the divider, every row group's `Y` and the
    icon's `Y` to follow it, and the UI already had a one-row answer. Reverted in favour of parity.
    If it is ever revisited, the icon must centre as `y + (hdr - 28) / 2`, which gives the existing
    `y + 6` at 40 and `y + 14` at 56.
  - Rejected: shortening the route to its tail (`…/{id}`), which is ambiguous between two routes
    differing only in their prefix.
- **The type half is now the plain guillemet on ALL cards, and only the route half varies.** Moving the
  Http logic onto its own layer made `Type` the same one-line expression on every one of the ~24 cards,
  which *shrank* the drift surface: the four-copy problem below applies to the Route line alone.
  - **These Route expressions CANNOT be consolidated — a visual draw script cannot declare a Script
    dependency.** `Text Settings` carries only `Text`, `Condition` and `Style`, and no `drawText` /
    `drawPath` block in any designer carries `<dependencies>`, though 60 such blocks exist elsewhere
    (event handlers, suggestions, context-menu options). So the shared-Script pattern that fixed the
    naming-convention drift is **not available here**: it is four hand-maintained copies, times two
    (`Text` and `Width` are separate properties with separate scripts).
  - **`Service` reads `Http Service Settings`, NOT `Http Settings`** (a service has a route prefix and
    no verb); the other three read `Http Settings`. **The invariant that matters: a type's `Text` and its
    `Width` must name the SAME stereotype.** If they diverge, the slot is sized for one thing and renders
    another — silently, since both halves still evaluate without error.
  - **The check:** parse each `<visualSettings type=…>` block out of the generated `*.designer.settings`,
    pull the `<text>` and `<size width=…>` of the `Route` `drawText`, and assert per type that both name
    the same stereotype. Grep is NOT sufficient and actively misleads: these are multi-line script
    blocks, and matching a single line containing `u00AB` returns only the *final* `return`, which makes
    a fully route-aware expression look like the plain guillemet one. That misreading happened once and
    produced a confident bug report for a defect that did not exist — parse the block, never the line.
  - **`Api Gateway Route` is the one asymmetry.** Its label needs a 40-line `getMethodAndRoute()` (and
    shows `[Disconnected]` / `[Aggregate]` as well as a route), so that function is duplicated into its
    `Text` and `Width`. It is therefore **capped-only and does NOT auto-widen** — adding row 2 to its
    `Title` would mean a third copy, and `«Api Gateway Route»` is ~143px of type label on its own, so the
    card would hit the 380px title ceiling before a route fitted. A long route there ellipsises.
- **The card auto-widens for row 2, with a 28px right-hand buffer, and only then ellipsises.** Two
  cooperating expressions, and both are needed:
  - The `Title` layer (the card's only auto-width driver) takes a further `Math.max` term of
    `typeW + 6 + route + 4 + 28`. **That trailing 28 is the buffer** — it matches the reserve the
    `Title`'s own *name* term has always used (`+ 28`), and without it the card grows to exactly the
    route's width and the route lands flush against the stereotype-icon strip.
  - The route box itself is `Math.max(24, Math.min(natural, w - (46 + typeW + 6) - 28))`, plus
    `overflow: hidden; text-overflow: ellipsis`. **Note `Math.min`, not `Math.max`** — UI's `Page` uses
    `Math.max(available, natural)`, which lets the box grow *past* the card; that never shows on a short
    route like `/cart` but ran straight under the icons on `PUT api/orders/{orderId}`.
  - So: a reasonable route widens the card and renders in full with clear space; a very long route caps
    at the 380px title ceiling and ellipsises, still holding that 28px clear.
- **The Type slot is sized at `Math.ceil((element.specialization.length + 2) * 6.6) + 4`.**
  It was `* 6 + 4`, which at 10.5px Segoe UI gives 58px for the 9-character `«Command»` against the
  ~59px its glyphs actually need — **the only label of the twelve where the estimate fell short**,
  because `C`/`m`/`m`/`d` are wide where `«Service»`'s `S`/`e`/`r`/`v`/`i` are narrow (same character
  count, ~45px rendered). A per-character estimate is fine until one unlucky label.
  - **Every other Type slot still uses the old `* 6 + 4`** (41 occurrences across the generated
    settings — `Class`, `DTO`, `Enum`, `Repository`, `Message`, `Value Object`, …). None clips today;
    they carry 10–30px of slack. They share the defective metric and are latent. **UI's `Page` is also
    still on `* 6`**, so it will clip the same way given a wide enough type name.
- **The CRUD distinction moved from the whole Entity Action line to its source dot.** Under the shared
  vocabulary a line's colour says *what it connects to* — here, an entity — so all four Entity Actions
  take `Class` blue and the verb moves to the 8px dot at the source: Create `#56bb71`, Update `#eb9c55`,
  Delete `#e05252`, Query `#5f7af4`. Accepted cost: on a dense diagram the verb reads at a glance less
  well than a fully-coloured line did. It is recoverable by reading the mapping, and it buys the
  consistency that is the point.
- **Interaction and message lines are `Curved`; `Generalization` and `Comment Association` stay
  `Elbow Connector`.** Same split as the Domain designer: orthogonal means a structural relationship,
  curved means a flow. `Generalization` is drawn for the first time in both Services and Eventing — a
  hollow triangle on a solid sand line.
- **A type's tree icon is the same SVG as its card icon.** Each new card SVG is also base64-encoded into
  its Element Settings `Icon`, so the two cannot drift. The Domain port did this only in
  `Intent.Modelers.Domain` itself and missed its satellite modules, so `Repository`, `Domain Service`,
  `Stored Procedure`, `Domain Event`, `Domain Event Handler` and `Value Object` shipped a restyled card
  over a legacy tree icon until it was corrected — see the two-declaration decision in that module's
  `CONTEXT.md` for the designer-script recipe. `Class` is the one remaining mismatch and is benign: its
  `Icon` is a bulkier Illustrator export of the same polygon and the same gradient stops as
  `resources/class.svg`, so nothing reads differently.
- **A context-menu creation option's icon is a generated copy of the target type's, not a third
  declaration.** `Option Settings` on an Element Creation Option has no `Icon` property; the Software
  Factory bakes the target element type's icon into `Services Types.designer.settings` at generation
  time. For a type this module owns that can never drift. For a **foreign** type it is taken through
  this module's package reference and freezes at the version installed here — `New Enum` kept the
  pre-restyle glyph until `Intent.Common.Types` was updated to 4.2.0-pre.0 here and the module
  regenerated, and the `.imodspec` floor was raised to match. Full rules in `Intent.Modelers.Domain`'s
  `CONTEXT.md`.
- **`Service`, `Command` and `Query` keep their original glyphs, recoloured — they were not redrawn.**
  The restyle first replaced all three with simplified glyphs drawn to the new system. That was reverted
  at the user's request: these are the three most-recognised shapes in the designer, and existing clients
  navigate by them. Only one of the three had a real conflict to solve — `Query`'s glyph was teal, and
  teal now *means* `Repository` / `Service Proxy`, so a teal glyph on an indigo card pointed at the wrong
  family. `Command`'s blue merely sat close to `Class` blue, and `Service`'s cyan→navy gradient was
  already essentially the new Service cyan. Familiarity outweighed all three. Same call the Domain port
  made for `Data Contract`: keep the shape, change the colour.
  - **Recolour means the path data is untouched.** Each file's `d` attributes are byte-identical to what
    shipped; only the gradient `stop-color` pairs were swapped to the family accent — stop 0 a tint above
    the dark-theme accent, stop 1 the light-theme accent hex exactly. `service.svg` additionally had its
    six Illustrator gradient ids shortened to `svc-*` slugs, because a typo inside a 60-character
    generated id kills a fill silently; its two reversed-stop gradients (`Arrow_A`, `Circle_A`) were left
    reversed deliberately.
  - **The accepted cost is 16px legibility.** These are detailed multi-path exports, fine at the 28×28
    the card header draws them at, but they will go muddy if ever reused in a 16px member row. That
    constrains future reuse rather than being a problem today.

- **Interface-sourced members are marked on `DTO` and `Service` cards** (4.1.0, user choice "option b"
  2026-12-11, interface-modeling work item). This uses the same pattern and geometry as Intent.Modelers.Domain;
  its `CONTEXT.md` has the reasoning and the rejected alternatives. Each `DTO-Field` and `Operation` row with
  `interface-member-id` metadata draws a steel `Interface Mark` lollipop at `x + w - 17`, and its Text, `Http Route`
  and `Stereotype Icons` move left to clear it. On an `Operation` with an Http Settings verb, the icon is centred on
  the signature line (`y + 25`), not the row. The card shows `: IFirst +N` after the name. The suffix's right edge
  stops at the header's stereotype-icon gutter (`28 + 18` per stereotype), which the Title already reserves. The
  Title's width estimate grows by the suffix's width, plus 12px for each marked row.

## Invariants & Constraints
- **A card icon must centre in its disc optically, inside its own SVG — not by moving the draw position
  (2026-11-30).** The disc and the icon box share one centre in every card, so an off-centre look always
  comes from the glyph's own composition. Correct it with a `translate` group inside the SVG (with a
  comment saying why), never by nudging the `drawSvgResource` position — the tree icon uses the same SVG
  with no position to nudge. Then re-encode the file into its Element Settings `Icon`, which is the only
  source copy the tree and creation-menu icons derive from.
  - **How to check:** rasterise each card SVG on its 50×50 viewBox and compare two centres against
    (25, 25): the ink bounding box and the alpha-weighted mass centre. Both within about 1 unit (≈0.7px
    at 36px) is centred. When they disagree — a lopsided glyph — shift by roughly half the gap between
    them, then confirm by rendering the candidates in a crosshaired disc; numbers alone over-correct.
  - **Corrected so far:** `api-gateway-route.svg` (−3 x; a fork whose dots carry the weight),
    `integration-event-handler.svg` (−4 x; the bolt's handling arc ran to x = 46) and `stored-procedure.svg`
    (−1.5 y, both copies — Domain.StoredProcedures and DomainInteractions; the run badge sat low).
    `command.svg` was already corrected the same way for its ring.
  - **Deliberately left:** `repository.svg` — its box is centred and the hand's weight belongs to the
    original glyph the maintainer asked to keep unchanged. Every other card icon measured within a unit
    of centre on both measures.
- Renaming a Service Settings naming field's **title** requires updating every
  `applyNamingConvention(..., "<title>")` call in this module. Otherwise the lookup returns nothing and
  naming silently stops being applied.
- Service Settings **field ids** are a cross-module contract (see Module Interactions). Never delete and
  recreate a field.
- `OnInstallMigration` and `Migration_03_09_03_Pre_00` seed only the Property, Entity and Operation
  fields. `Parameter Naming Convention` is not seeded and relies on its Default Value.
- The duplicate-operation check is compiled TypeScript. Its source is
  `DesignerMacros/src/services-operation-validation`, with shared logic in `common/`. Build it with
  `tsc -p tsconfig.json` in the `operation/` and `operation-parameter/` folders. Each `dist/dist.js` is
  pasted into the **Validate Function** of the Operation and Parameter element settings respectively.
  In the pasted copy, comment out the `validate…(element);` line and uncomment `return validate…(lookup(id));`.
  Fix the source first: a change made only in the designer is lost on the next recompile.
- The duplicate-operation signature follows C# overload rules. It counts each parameter's type name,
  generic type arguments (recursively) and collection flag, but never the return type. Nullability counts
  only for a non-collection value type (an Enum, or a Type-Definition named in `isValueType`). That list
  mirrors `CSharpType.NonNullableValueTypes` in Intent.Modules.Common.CSharp and must be kept in step with it.
  Rejected: counting nullability on every type. `string`/`string?` and DTO/DTO? are not distinct C# overloads,
  so the check would pass overloads that fail to compile. A nullable collection stays nullable-insensitive
  because the type resolver applies nullability to the collection itself (`List<int>?`), not to its elements.
- Three hand-pasted copies of the compiled `calculateSignature` / `calculateTypeSignature` / `isValueType`
  block also exist. They are in the Operation Validate Function of Intent.Modelers.Domain and of
  Intent.Common.Types, and in the Component Operation Validate Function of Intent.Modelers.UI. Their
  `findPeerOperations` differs: UI looks up `Component Operation`. When the signature logic changes,
  re-paste the block into all three and bump each module. Nothing enforces this, so the copies drift silently.
- `Invocation Mapping`'s Is Required Function must take the mapping out of the model before it returns, and must
  return false. A half-mapped mapping left in the model lets the client's `goToError()` open a second dialog that
  replaces the first. Returning true opens a second dialog too.
- Is Required Function does not mean "required" here. A future client that evaluates it anywhere else (validation,
  the mapping dialog) would open dialogs at those points. Re-check the client's call sites whenever the supported
  client range moves, and move this logic to a proper creation-time hook if the client gains one.
- The `association` an Is Required Function receives is not the one an On Created macro receives. The function gets
  the association's raw API context, which has no `getOtherEnd()` (checked on 5.4). Calling it threw, and the client
  re-throws any error from this function, so no dialog opened at all. The function therefore maps the source root to
  the target root with empty paths (`addMappedEnd(id, [], [])`) and uses only `createAdvancedMapping`,
  `launchAdvancedMappingDialog` and `getAdvancedMapping`. If pre-filling fails, it still opens the dialog empty.
  A failure here is visible only in the client log, `%TEMP%\IntentArchitect\logs\electron\electron-*.log`
  ("Failed to evaluate:").
- The function must copy `association` (and `console`) into locals before calling anything. Every designer function
  runs in one shared sandbox whose globals are deleted and replaced on each evaluation. Creating the mapping refreshes
  errors synchronously, which evaluates other designer functions, so afterwards the global `association` is gone
  ("ReferenceError: association is not defined"). The dialog never opened and the mapping stayed in the model.
- Do not reintroduce an On Created mapping pre-creation on `Perform Invocation`: AI and script creations must stay
  unmapped.
- The function uses `delete?.()`. A client without mapping `delete()` keeps the mapping in the model while the dialog
  is open, so Cancel leaves it half-mapped instead of failing.

- **`Perform Invocation` and the four Entity Actions encode an unmapped mapping in their colour and
  dash.** Both compute `Line Color` as
  `getMappings()[0] || !association.typeReference.isTypeFound() ? <accent> : "gray"` and `Line Dash Array`
  as `getMappings()[0] ? "6,4" : "3,7"`. Grey means *this invocation has no mapping*, and that is
  deliberate: a script- or AI-created `Perform Invocation` is unmapped by design (see the Is Required
  Function decision above). Replacing either expression with a flat literal silently deletes a documented
  signal — substitute only the non-grey branch.
- **An association visual script has no `theme`.** Its context declares `name`, `typeReference`,
  `association` and `getOtherEnd()` only; referencing `theme` is a load failure visible only in the client
  log. Every line colour in this family is therefore a single literal for both themes, taken as the
  **arithmetic midpoint of the accent pair** of the card the line lands on. The `Perform Invocation`
  remote-reference branch was a latent `theme.isDark` reference that could only ever have thrown; it is
  now the literal `#cba83c` — that one is a standalone "remote reference" indicator, not derived from any
  type's accent, so it does **not** move when a palette changes.
  - **These hex literals are a THIRD colour surface, and the usual checks are blind to all of them.** A
    `const acc` extraction only sees card layers and a grep for an old `R,G,B` triple only sees the `R,G,B`
    form, so a line keeps its old colour through both while visibly disagreeing with the card it touches.
    Ten of them moved in the band-per-role change, across six modules. Sweep association visuals by hex
    whenever an accent moves, and **scope the replacement to the association type** — several literals are
    shared by unrelated things.
  - **Two had already drifted off the midpoint convention and were regularised:** `Stored Procedure
    Invocation` held the bare *dark* accent rather than the midpoint, and `Domain Event Association` held
    a value a few points off it. Derive from the pair rather than copying a neighbour.
  - **`#eb9c55` is the trap.** It is the `Update` CRUD verb dot in
    `Intent.Modelers.Services.DomainInteractions` **and** was `Data Contract`'s old dark accent, byte for
    byte. The CRUD dots (`#56bb71` create, `#eb9c55` update, `#e05252` delete, `#5f7af4` query) are a
    deliberate independent vocabulary that must **never** move with a type's accent. Never run a
    module-wide find-and-replace on a colour value.
  - **Three line visuals have a DANGLING type reference** and render as `[visual]: void` with no resolvable
    association name — `Domain Event Generalization` in `Intent.Modelers.Domain.Events` and two copies of
    the subscribe lines in `.EventInteractions`. They are still live and still drawn, so a sweep driven by
    the association's *name* silently skips them. Drive it by the colour within each association visual's
    subtree instead, which finds them regardless.
- **`Anchor Segments` and `Hide Label` need Module Builder 3.21.1 or later** to model, which puts every
  module in this family at a minimum client of 5.1. Older clients ignore segments and fall back to edge
  midpoints — the behaviour users had before — so the degradation is not a regression.
- **A Service Operation row shows its HTTP verb and full route on a line above its signature (restored
  2026-12-01, the maintainer's request).** The card restyle first made every row a uniform 22px and dropped
  that line, leaving only the Service's route prefix in the header; the maintainer missed seeing each
  operation's URL. A row is now `22 + 14` tall when its `Http Settings` has a Verb, and rows stack with
  `getPreviousVisual()` (`prev.y + prev.h`, the first at `parent.y + 64`) instead of `$index * 22`. The icon,
  signature text and stereotype icons move down 14px on such a row. The route line is 10px Helvetica at
  `x + 28, y + 3`, the verb in the `keyword` class and the quoted route in `function`, the same as
  Intent.Modelers.UI draws a Service card's rows.
  - The route is the Service's `Http Service Settings` Route joined to the operation's `Http Settings` Route
    path to path, with any query string after both (split at `?`, queries joined with `&`), and a `~/`
    operation route ignores the Service route as ASP.NET does. So `api/catalog?api-version={version}` +
    `items` shows `api/catalog/items?api-version={version}`. The 4.0.x expression
    `removeSuffix(a ?? "" + "/" + b, "/")` bound as `a ?? ("/" + b)` and showed only the Service route
    whenever the Service had one. Intent.Modelers.UI's Service card uses the same join; change both together.
    Intent.Metadata.WebApi's `HttpEndpointModelFactory.GetRoute` still joins the whole strings (a follow-up).

## Module Interactions
- **Intent.Modelers.Services.CQRS** and **Intent.Metadata.WebApi**: their Command/Query
  on-name-changed handlers read `Entity Naming Convention` by hardcoded field id
  (`625c6211-0dc7-4190-af49-6eadb82c7015`). They do not use `Naming Convention Scripts`.
- **Intent.Common** owns the `[Service Argument]` trait (`8b78644d-8b44-48c7-8c13-68255e2252c0`,
  `IServiceArgumentModel`). **Intent.Modelers.Domain** (`Class`, `Data Contract`) and
  **Intent.Modelers.Domain.ValueObjects** (`Value Object`) implement it. The trait id is a cross-module
  contract: never delete and recreate the trait.
- **Intent.Application.Dtos** owns the DTO "default value order" warning (a field without a default value after one
  with a default value). Until 4.0.16 this module's DTO Validate Function held it, reading Dtos' DTO Settings by
  GUID. It moved because the DTO template is what drops out-of-order defaults, and the check fired in applications
  without that module. Dtos adds it as a DTO Element Extension. This module's `<interoperability>` entry updates
  Dtos to 4.6.2 (written against `4.6.2-pre.0`), and Dtos' dependency floor on this module is 4.0.17. Together they
  stop an application running both copies (a duplicate warning) or neither. Don't re-add a Validate Function for
  this to the DTO element settings.
