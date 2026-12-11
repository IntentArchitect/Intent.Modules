# Context: Intent.Modelers.Domain

## Purpose
A domain designer based on UML class diagrams for expressing entity relationships.

## Architectural Decisions
- **Naming conventions go through one shared script (3.14.0).** The `Class`, `Attribute`, `Operation` and
  `Parameter` naming handlers call `applyNamingConvention(element, "<field title>")` from the `Naming
  Convention Scripts` Script element under the Domain Types designer settings, declared as each handler's
  dependency. This is the pattern `Intent.Modelers.Services` adopted in 4.0.17; see its `CONTEXT.md`. Rejected:
  the previous per-handler copies that looked the field up by raw GUID. `Class` On Name Changed keeps its
  extra line that refreshes the class's constructors after the rename.
- **Fields are looked up by title; the settings group by id.** About fifteen scripts across modules already
  read `Attribute Naming Convention` by title (Services CQRS, DomainInteractions, WebApi, RDBMS, the
  `DesignerMacros` helpers), so the field titles were already a contract before this change. Rejected: ids,
  which survive a title rename but would have diverged from Services and from those readers. Consequence: see
  the invariant below.
- **Parameters name themselves, and `Parameter Naming Convention` defaults to Camel Case.** Before 3.14.0 the
  `Parameter` On Created handler camel-cased unconditionally and there was no On Name Changed handler, so a
  rename to `OrderId` stuck while a new `OrderId` did not. Camel Case keeps what every existing app got on
  creation. Rejected: Manual as the default, which fixes the complaint with no action but silently changes
  behaviour for every existing app. The handler sits on the shared `Parameter` type, so it covers `Class`
  operations, `Class Constructor`s and Repository operations alike (all verified in the Accelerators test
  app); Domain Service operations use the same type but were not exercised.
- **The new field needs no seeding migration.** Updating the module adds a missing field to an app's Domain
  Settings with its default (verified: Accelerators gained `Parameter Naming Convention = camel-case` on the
  update from 3.14.0-pre.0, with no migration). So an unset field, which the script treats as Manual, is not
  reached on upgrade.
- **The On-Install and 3.12.2-pre.1 migrations look settings up by `Id` (fixed in 3.14.0).** They compared
  `s.Title` against a GUID, so their "already present?" guard never matched and always appended (and
  On-Install's Operation lookup used the Entity id). The fix was gated on a fresh install into a C# app with
  and without it: both gave Entity and Operation `pascal-case`, Attribute `manual`. So the always-append was
  not what delivered `pascal-case` to C# apps, and the fix only stops duplicate entries where the field
  already existed.
- **Diagrams keep the name they are created with, like every other element.** The user-facing `New
  Diagram` options are Run Script Options. They create the Diagram named after its parent, load it and call
  `enableEditing()`, the same pattern as the UI designer's `New Page`. The original Element Creation
  Options are kept but hidden (`Is Option Visible Function` returns false), so Diagram stays a creatable
  child type for scripts. The Diagram element has no On Created handler, and the package's On Created
  handler names its first Diagram after the package directly.
  Rejected: an On Created handler that set the parent's name and called `enableEditing()`. It ran on every
  creation, after `loadDiagram()` resolved, so it replaced the name a script (e.g. an AI agent) had already
  set. Also rejected: keeping that handler but renaming only default names (`NewDiagram`, `Default Diagram`).
  That fixed scripts, but guessed intent from the name, and no other element works that way. Trade-off:
  Run Script Options render after Element Creation Options, so `New Diagram` moved to the end of the
  context menu.
- **Association and Generalization visuals live on the Domain `Diagram`'s Diagram Settings, not on the
  association types.** A diagram takes an association's visual from its own Diagram Settings first and falls
  back to one on the Association Settings, which every diagram in every designer can use. With the visual on
  the type, Services diagrams (which show Domain classes from referenced packages) drew these lines, and
  expanding a class there pulled them in. On the Domain `Diagram` only Domain diagrams can draw them; Domain
  Events, Repositories, Value Objects and Domain Services extend this same `Diagram`, so their visuals are
  unaffected. Rejected: keeping the type-level visual and excluding it per designer. A diagram has no way to
  opt out of a type-level visual. `Comment Association` and `Data Contract Generalization` still carry
  type-level visuals; only the entity lines were in scope.
- **`Data Contract` has its own Element Visual Settings: the shared Domain card with the `Class` Constructor
  and Operation rows left out, in a muted tan accent (below).** It reads as a sibling of an entity. The
  visual is element-level, like `Class`'s, so a Data Contract can also be drawn on any other diagram that
  accepts it (e.g. a Services diagram, since it is a `Service Argument`). `Data Contract` is also listed in
  the Domain `Diagram`'s `Add to Diagram` picker. 3.13.4 shipped a first, flat Data Contract visual (a
  rounded box with a fixed `#efe9f7` / `#3b3550` fill). It was developed alongside the 3.14.0 restyle, and
  rebasing the restyle onto 3.13.4 left two Element Visual Settings for one type. The flat one was deleted
  and the card kept.

- **`Class` card, neutral restyle (3.14.0-pre.3, work item ME-217). Read this first: it supersedes the
  fill, radius, row-pitch and width-cap details in the bullets below, for `Class` only.** The developer
  raised five critiques of the shipped card. Each one was checked against the visual code before changing
  anything:
  - the cards grew on upgrade (header 44, rows 22, plus padding, so `StockItem` went from about 300px to 372px);
  - a card could not be made narrower than its longest member label (the `Title` width was fed by member labels);
  - the separator was invisible (14% opacity and inset);
  - dark mode was too blue, and light mode had about 1.08:1 contrast;
  - the corners were too tight.

  Three options were mocked up in HTML. The developer approved **Option A, neutral**. A tinted-body variant
  ("more of the border blue") was tried and rejected in favour of the neutral one. What shipped:
  - **Untinted bodies.** Dark mode uses `#252a31` for a root and `#24272c` for a child; light mode uses
    `#ffffff` for both.
  - **Root versus child is now carried by the header band, outline and rail, not the body.** The band is
    `#1f3347` / `#e4eefa` on a root and `#2c3036` / `#f2f4f6` on a child. The outline is `#4f8fb8` /
    `#5aa9cf` on a root and `#3d434b` / `#c6cdd5` on a child. The rail is the glyph colour on a root and
    `#3f7f9f` / `#8cc9e0` on a child.
  - **Corner radius 10**, applied as `__r = 10 - …`. Anchor segments use `r = 12`.
  - **Rows are 20px, not 22px**, with 4px top padding and 10px bottom padding. Zebra stripes are rounded
    pills at 4.5% (dark) or 5% (light). The group separator runs the full width at 26% opacity.
  - **Members size a card once, when it is added. After that, the user owns the width.** The developer
    asked that a new card fit its members, but that a card resized by hand keep its width. Two client
    facts shape how:
    - While auto-resize is on, `TypeVisual.resizeToFitContent` re-fits the card on every update. It
      takes the union of the *current* width and every layer's extent. So any layer that measures
      members pushes a dragged width straight back out.
    - A drag turns auto-resize off only when it changes the *height*
      (`ElementSelectionViewModel.applyTransform`). A side-handle drag leaves it on.

    So the member measurement moved off the `Title` layer and onto the **Class visual's own `Position
    Settings` → `Width`**. The client evaluates a root size only once, when a visual is created with
    no stored size (`TypeVisual` constructor; for later updates it re-evaluates `size` only for child
    visuals). The width is `max(200, ceil((46 + min(380, max(name, members)) + 4) / 10) * 10)`: Title
    at `x + 46`, the client's 4px margin, snapped to 10, never under the 200px a new card got before.
    The `Title` width is now just `max(w - 74, min(380, name))`. Because auto-resize only ever grows
    from the current width, a dragged width sticks, and the height still follows the rows. In eShop
    this gives StockItem 420, Order 340, Customer 220 and Wishlist 200.
  - **Re-measuring means re-adding the visual.** Scripts cannot resize a visual. The 11 member-visibility
    scripts (Toggle Members' modes, and Show/Hide on Diagram for attributes, operations and
    constructors) now *always* hide the card and re-add it at the same position, with its lines.
    Previously they did so only when auto-resize was off. A new **Fit to Members** option on the
    Class menu does the same on demand. Consequence: toggling members resets a hand-set width and
    height. That was already true for a card with auto-resize off.
  - **Rejected: making the client turn auto-resize off on a width-only drag.** It worked, but it also
    freezes the height after any drag, and it needs a new Intent version. Platform follow-ups are in
    ME-220: honour `defaultSize`, which is generated but never read by the client; track user width and
    height separately; and a script API to resize or re-fit a visual.

  **Scope is `Class` only, at the developer's request.** The other Domain card types, and the five sibling
  modules the radius note below lists, still use radius 6, 22px rows and their tinted fills, so they now
  differ from `Class`. Rolling the style out to them is a separate decision.

  **Not implemented from the mockup:** the 4px gap either side of the operations separator. The separator
  sits on the row boundary with no extra spacing, so adding the gap would move every operation row.

  **Platform behaviour seen while verifying:** switching the Intent theme does not repaint a diagram that
  is already open. Close and reopen the tab to see the other theme.

- **`Class` has LEFT the accent palette and taken back the designer's original entity fills. Read this
  before the two bullets below it — it supersedes them for `Class`, and only for `Class` so far.** Team
  feedback on the restyle was that every diagram had become homogeneous ("it is not obvious which diagram
  you are on"), and that an aggregate root and a child entity differed only by a slight change of
  background colour. The decision taken with the developer: colour no longer carries a family meaning in
  this designer, and the pre-restyle fills come back because they are what made a Domain diagram
  recognisable — `#1e2a38`/`#edf4fb` for an entity, `#363d4d`/`#dbe7f5` for an aggregate root. Every
  colour on the card (header band, wash, divider, outline, top band) is now **derived from that one
  fill** by a small lighten/darken helper inlined into each expression, so there is a single value to
  change per state and the layers cannot drift apart.
  - **Root versus child is carried by FOUR signals, deliberately, because tone alone cannot carry it.**
    The two old fills are both dark slate, and on the dark canvas a drop shadow or a translucency shift is
    invisible — this was demonstrated in HTML mockups against the app's real stylesheet before any model
    change, and the first three attempts all failed on exactly that. What originally shipped: header height (44px with
    a `«Class»` caption above the name, versus 26px with just a name), a header tinted with the type's glyph
    colour and a 3px bar of that colour at full strength along the top edge, on the root only, a 2px ring
    versus a 1px hairline, and the lighter root fill.
    - **Superseded 2026-11-27: the header LAYOUT is now the same for both; only its COLOUR differs.** The
      maintainer asked for a non-root entity (e.g. `OrderLine`) to have "a more grey header … like the
      aggregate root (same size and same type added), but without the highlight in the band".
      - **Same for both:** a 44px header, the 28px `Symbol` at `x + 14, y + 8`, the `«Class»` caption at
        `y + 5`, a 13.5px/700 title at `y + 20`, and member rows from `y + 44`. Every `? 44 : 26` switch
        was collapsed to `44`, the `Type` and `Symbol` conditions were removed, and `Symbol (Child)` (the
        16px icon at `x + 16`) was deleted.
      - **Root only:** the `Header Band` takes the root's bluer base (`sh(base, 0.07)` →
        `#324359` / `#d0dcec`). There is also the solid turquoise `Root Cap` on the rail beside the header
        (the "highlight in the band"), the brighter 2px outline and the lighter body fill.
      - **Child:** a grey band with a hint of the body's blue, `#2b313a` dark / `#e3e8ee` light, over
        the child's blue-slate body. The first value, a fully neutral `#30343b` / `#e5e7ea`, read as a
        separate grey slab sitting on a blue card; the maintainer chose "blend with the body" over darker
        or lighter neutral greys.
      - So "is this an aggregate root?" is now answered by colour, the Root Cap and the outline, not by
        the size of the header. A child card is 18px taller than before.
  - **A root's header is the type's own glyph colour mixed 30% into the card, shaded in that same hue,
    with a 3px bar of the colour at FULL strength along the top edge — copy that rule, not the literals,
    to every other type.** `class.svg` is a gradient from turquoise `#64ccef` down to blue `#406ab3`, and
    everything here derives from its highlight stop: `#64ccef` dark, darkened to `#2f9ec4` for the light
    theme so it still reads against the pale card. When `Repository`, `Domain Service`, `Value Object`,
    `Domain Event`, `Data Contract` and `Stored Procedure` follow, each takes **its own** glyph's
    highlight stop, which gives every type a recognisable header without reintroducing a colour *family*
    — the hue means "this is the icon you already know", nothing more.
    - **A SOLID header of the full-strength colour has now been tried twice and rejected twice. Do not
      try it a third time.** The first attempt (recorded in the older bullet below as "first attempt,
      not shipped") used the neon accent literals. The second was this work: built deliberately, on
      request, in the softer glyph turquoise and with the title colour computed from the header's own
      luminance rather than hand-picked — i.e. with both of the first attempt's known faults fixed. It
      still failed, and for a reason neither attempt's notes had isolated: at full strength the colour
      stops reading as a header and becomes the card, and because every root carries the same hue, a
      board of them goes uniform again — which is the very complaint ("all the diagrams look the same")
      that this whole line of work exists to answer. **The saturated colour only works confined to a
      line.** Four treatments were rendered side by side against the app's real stylesheet before the
      decision (`intent/.specs/designer-diagram-distinctness/mockups/domain/header-options.html`);
      keep that file, it is the cheapest way to settle the next one of these.
    - **The bar is a Path and the shading is a Text, so the shading MUST start below the bar.** The wash
      runs from `y + 4` with height `Math.min(44, h) - 4`, clearing the 3px bar at `y + 1`. This is the
      draw-order invariant below, and it has already cost one round trip on this exact pair of layers —
      a wash starting at `y + 1` silently paints the bar out, because every Path is emitted before every
      Text whatever the model order says.
    - **The title and `«Type»` keep the card's normal ink, not a knockout.** Against a 30% tint they read
      fine, so the luminance-derived `ink()` helper the solid version needed is gone again. Reintroduce
      it only if a type's glyph is light enough to wash the tint out.
    - **The memberless-card failure mode from that first attempt is NOT yet disproven, and it will bite
      on the copy pass, not here.** A card with no members measures ~50px against a 44px header, so a
      memberless root is very nearly a solid block of its glyph colour with a ~6px strip of body under
      it. No `Class` in the `Styling.Demo` sandbox is memberless, which is why this looks fine today —
      but `EmptyService`, `EmptyContract` and `EmptyValueObject` exist there precisely to catch it, and
      they are in the next six types. Check them on a real diagram before calling the sweep done; if it
      reads badly, the lever is the header height for a memberless card, NOT letting the band grow to
      `h` (see the bounded-height invariant below, which breaks the designer outright).
    - **The glyph sits on a header tinted with its own colour**, which is survivable at 30% — `class.svg`
      keeps its darker `#406ab3` half to read against. It was NOT survivable at full strength, and that
      is a second reason the solid version failed. Watch it per type as the sweep proceeds: a type whose
      glyph is a flat single colour has no darker half to fall back on.
  - **The aggregate-root fill is NOT the pre-restyle `#363d4d`, and that is deliberate.** The old value is
    R54 G61 B77 — so close to neutral that every tone lightened out of it (header band, wash, top bar)
    came out grey, which is exactly what the developer saw on the first build. It is now `#23354d`, the
    same family pushed back toward the designer's blue. The child entity keeps the original `#1e2a38`
    untouched. Do not "restore" the old root literal on the grounds that it is the historical one.
  - **Three things in the approved mockup were NOT implemented, each for a recorded reason.** Do not
    "finish" them without re-reading this:
    - **Rounded 6px corners.** Rejected at the time: square corners were this designer family's
      identity, and rounding `Class` was felt to move it toward the Services silhouette. **Reversed
      later by the maintainer, who asked for the Domain cards to be rounded.** See the corner bullet
      under the silhouette decision below.
    - **Drop shadows under the card.** Rejected: a shadow layer offset 7–14px below the card extends the
      measured bounds, and an auto-sized card takes its height from the union of its layers. That is the
      same circularity trap documented below for `Header Band`, and it would also add the offset to every
      card's height before the 10px grid rounding.
    - **A centred name and centred `«Class»` line.** Rejected: the card's auto-width is driven by the
      `Title` layer's measured width (see the cap invariant below). Centring needs the text box to span
      the card, i.e. `Width = w`, which either kills auto-growth or makes the width depend on itself.
      Left-aligned at `x + 46` is also what the developer cited as the reference ("similar to the UI
      designer"), so this is not purely a constraint.
  - **Member rows were left exactly as they were, on purpose.** The mockup drew name-left / type-right as
    two columns; that is the regression the "A member row must not set its `Text`" invariant below
    records and 3.13.x fixed. Confirmed with the developer: keep the platform row. Only the rows' `Y`
    changed, to follow the new header height.
  - **The designer is knowingly half-migrated.** Only `Class` has moved; `Repository`, `Domain Service`,
    `Value Object`, `Domain Event`, `Data Contract`, `Stored Procedure` and the diagram-scoped `Enum`
    still carry accent cards, as do `Services.DomainInteractions`' copies of `Class` and `Repository` and
    the Services-diagram `Domain Event` / `Domain Event Handler`. That is a deliberate review checkpoint,
    not an oversight — but a diagram showing both reads as mixed until the sweep finishes, and the
    seven-module warning below applies in full when it does.
- **Every drawn type uses one card visual, and its accent colour is the only thing that varies.** Ported
  from `Intent.Modelers.UI` 2.0.0 — see that module's `CONTEXT.md` for the geometry, the eleven draw
  layers and the normalisation rule for a new hue (OKLCH L 0.71 / C 0.14 dark, L 0.55 / C 0.22 light;
  warm hues need L 0.78–0.80 / C 0.60 or they go brown on the dark body). UI's `Page` visual is the
  template: `Class` was built from it first, and every other card is a copy with the accent pair swapped,
  so change `Class` first and copy from it. **The accent values themselves are NOT listed here any more —
  `Intent.Modelers.Services`' `CONTEXT.md` carries the single band-per-role palette table for all three
  designer families, and it is the only place that defines them.** Do not re-derive or restate them here;
  an earlier per-designer list in this file drifted out of step with the model and had to be corrected
  against the live visuals. What still belongs here: `Class` takes Intent Architect's brand blue because
  each designer's hero type does, so every other accent must stay clear of that hue, as UI's must; and
  `Value Object` sat in the blue "model structure" family rather than beside `Data Contract`, so blue
  read as "a type in your domain model" and the muted warm hues as "a plain data shape". (Superseded
  2026-11-27: at the maintainer's request `Value Object` is now a saturated orange and `Repository` a
  muted violet. It is told apart from `Data Contract` by chroma; see the palette section of
  `Intent.Modelers.Services`' `CONTEXT.md`.) `Comment` keeps its folded sticky-note shape and is
  not a card.
- **Each designer family now has its own silhouette and header treatment, on top of the shared hue
  system above — this is the point at which "one card visual" (the previous bullet) stopped being
  literally true.** Domain's identity is **a left rail + a shaded accent header**. It was first square
  corners as well; the corners are now rounded (next bullet). Applies to `Class`, `Data Contract` and
  the Domain-diagram `Enum` here, and from their own modules to `Repository`, `Domain Service`,
  `Stored Procedure`, `Domain Event` and `Value Object`. Copy this pattern there rather than
  reinventing it.
  - **Corners are rounded at `R = 6`, on every layer that touches the card's edge.** The maintainer
    reversed the square-corner decision. Square corners had been chosen to tell Domain apart from the
    rounded UI and Services cards; the rail and the shaded header now carry that difference on their
    own.
    - **`Body`, `Outline` and `Outline (Referenced)`:** a rounded rectangle with radius 6, starting at
      `x + 6` with `a6,6` corner arcs.
    - **`Outer Rim` and `Aggregate Rim`:** removed. They were first outset (radius 7.5 / 9), then
      drawn inward, then deleted; see the "single border" bullet below.
    - **`Header Band`:** top corners rounded. When the band reaches the drawn bottom (`Math.min(hdr, B)
      >= B`, where `B` is `__h` on `Class` and `h` elsewhere) it is a full rounded rectangle, so a
      collapsed card has no square corners poking out. On `Class`, the `Body` layer's `__h` lines are
      prefixed into `Header Band` and `Root Cap` to compute this. The band's extent is unchanged
      (`[y, y + Math.min(hdr, …)]`), so the "never size a layer from `h`" invariant below still holds.
    - **`Rail` (4px) and `Root Cap`:** they follow the corner circle instead of being a rectangle. The
      path is `M x+rail, y+o  A6,6 0 0 0 x, y+6  V y+H-6  A6,6 0 0 0 x+rail, y+H-o  Z`, where
      `o = 6 - sqrt(36 - (6 - rail)²)` (0.34 for a 4px rail) is where the corner curve crosses
      `x + rail`. `Root Cap` uses the top arc only, and both arcs when the card is collapsed to its
      header.
    - **Not changed:** `Header Divider` sits at `y + hdr`, far from the corners. `Anchor Segments`
      already kept lines 8px clear of the corners. Member rows sit inside the body.
  - **Member rows: 16px icon at `x + 10`, text at `x + 32`, so a 6px gap (maintainer's calls,
    2026-11-27).** Two steps, both reported as too much space:
    - The icon-to-text gap went from 14px to 6px (text from `x + 46` to `x + 38`).
    - The left padding before the row icon was then cut by 6px: the icon from `x + 16` to `x + 10`, and
      the text with it.
    - **Result:** the icon now starts about 4–5px clear of the left rail (the rail ends at `x + 5` on a
      child, `x + 6` on a root).
    - Each row's `Text` Width grew by both shifts, 14px in all: a plain `Math.max(w - K, 24)`, or the
      `w - K` term inside `Attribute`'s two-column width script (`w - 58`, now `w - 44`). This covers
      every Domain card in all six modules; the Services-diagram cards are separate (see
      `Intent.Modelers.Services`' `CONTEXT.md`).
    - The header `Symbol` stays at `x + 14`, so the row icons now sit 4px left of it.
  - **The `«Type»` caption sits ABOVE the name, in the card's glyph accent (maintainer's call,
    2026-11-27).** This matches the Services cards, which already coloured it
    `sh(g, theme.isDark ? 0.05 : -0.05)`. Domain now uses the same expression: `g` on the satellite cards,
    and `glyph` (`#64ccef` / `#2f9ec4`) on `Class`. It was muted text, `rgba(text, 0.78)`.
    - **Geometry:** the caption is at `y + 4` (15px tall), the title at `y + 19`. The block still ends at
      `y + 36`, so the header height did not change.
    - **`Class`:** the caption is at `y + 5` and the title at `y + 20`, on every card. The caption was
      first root-only, but child entities got it too in the same change (see "Root versus child"). The
      parked `Mode Icon` sits inline after the caption at `y + 12.5` (it was `y + 30.5`).
    - Services' half of this decision is in `Intent.Modelers.Services`' `CONTEXT.md`.
  - **A Domain card has ONE border, the `Outline`, sitting exactly on its bounds; there are no glow
    rims.** Everything a card draws stays inside `[x, x + w] × [y, y + h]`.
    - **Current geometry.** `__D` is the outline width: 1, or 2 on an aggregate-root `Class`
      (root-aware in each `Class` layer). `Body`, `Outline` and `Outline (Referenced)` share one
      path at inset `__D / 2` (radius `6 - __D / 2`), so the stroke's outer edge is the bounds with
      a 6px corner. `Header Band`, `Rail`, `Root Cap` and `Header Divider` are inset by `__D`
      (radius `6 - __D`), just inside the line.
    - **Why the rims went (2026-11-27).** Drawn inward, the rims left three bands at the edge:
      `Aggregate Rim` (lightest), `Outer Rim` (mid) and the `Outline` (light again). The maintainer
      saw that as "an odd double border". It had the same banding when outset; it just read as a halo
      off the card. A single outline is what the maintainer asked for. An aggregate root still has
      the brighter 2px outline, `Root Cap`, lighter base and two-line header.
    - **History of the edge, so it isn't retried.**
      1. Rims outset 1.5 / 3px past the bounds. Every elbow line ends on the bounds, so arrowheads
         landed inside the ring; the maintainer saw them as "touching inside the border".
      2. Anchors pushed outward. That failed for the reason in the next bullet.
      3. Rims drawn inward at a `__D` inset of 3 / 4.5. That fixed the arrowheads but produced the
         double border.
      4. Rims deleted, outline on the bounds (current).
    - **Elbow connectors ignore `Anchor Segments`.** That is why moving the anchors failed. In the
      client renderer (`app.asar`), only the `curve` path type reads `anchorSegments`
      (`curveEnd` → `AnchorSpread.positions`). `elbow-lines` routes from the bounding box
      (`createLinkPath`, then `connectAutoElbowToPrefPoint` clamps to its edges). Entity
      `Association` and `Generalization` are elbow lines. An attempt to push the anchors outward
      by 3 / 4.5px moved only the curved lines, and was reverted to the original dimensions-only
      anchors.
    - **Every shape is concentric with the 6px outer corner**, so its radius is `6 - inset`. On a
      root the rail is as wide as that inner radius, so it takes the whole corner curve
      (`rail >= __r` branch).
    - **Content positions never moved** through any of these steps. Shifting content to make room
      for a border was rejected: it grows every card and touches every row position.
    - **Applied by matching the exact path text** (the `const __D = …` line and `const __i = __D,`)
      on visuals with an `Outer Rim` layer whose `Body` carried `__D`. That left the borderless
      Services-diagram copies alone.
    - **The radius is a literal in every path.** The transform that applied it, a script run in each
      of the six Module Builder designers, matched the square path strings exactly. To change the
      radius, rewrite the arcs in all six modules: `Intent.Modelers.Domain` ×3,
      `.Domain.ValueObjects`, `.Domain.Repositories`, `.Domain.Services`, `.Domain.StoredProcedures`
      and `.Domain.Events`.
    - **The Services-diagram copies were deliberately left alone.** `Services.DomainInteractions`'
      cards and the `Domain Event` / `Domain Event Handler` cards in `Domain.Events`' Services
      extension are borderless Glyph cards. Their invisible `Body` paths matched the transform and
      were reverted on purpose.
  - **There is no `Header Wash` layer any more.** The wash notes below describe an earlier stage.
    `Header Band` alone now carries the header fill, and nothing on the card draws with CSS
    `border-radius`.
  - **A Domain card restyle is a SEVEN-module change, and three of the copies are easy to miss
    because they are not on a Domain diagram at all.** Every one of these drifted during this work
    and was caught by a user looking at a diagram, never by a check:
    - The six Domain-family modules' own cards (`Intent.Modelers.Domain` ×3 incl. the diagram-scoped
      `Enum`, `.Repositories`, `.Domain.Services`, `.StoredProcedures`, `.Events` ×2, `.ValueObjects`).
    - **`Intent.Modelers.Services.DomainInteractions`** holds hand-made *copies* of `Class` and
      `Repository`, diagram-scoped to its own diagram, which draw the entity on a Services diagram.
    - **`Intent.Modelers.Domain.Events`** holds a second `Domain Event` card and the only
      `Domain Event Handler` card, both diagram-scoped to the **Services** diagram under
      `Services Diagram Extension` → `Diagram Settings`. A handler is therefore never drawn on a
      Domain diagram at all.
    After any change to the family silhouette, sweep the generated `.designer.settings` for drift
    rather than trusting that it propagated — walk each `<visualSettings type="…">` block and flag
    any Domain-family type whose block still contains a square box path
    (`h${w} v${h} h-${w} z`, now that the corners are rounded), a
    `rgba(${acc},0.07)` header fill, a `#8b949e` muted title, or the superseded
    `kids ? base : h` header branch. (That last one legitimately survives in `Intent.Common.Types`,
    `Intent.Metadata.ApiGateway`, `Intent.Modelers.Eventing` and `Intent.Modelers.UI`, whose faint
    washes make a whole-card header invisible — do not "fix" those.)
  - **First attempt, not shipped: a fully solid `rgb(acc)` band with a knockout title** (dark text on
    the bright dark-theme accents, white on the more saturated light-theme ones), and the header's
    whole-card-when-no-rows branch left as-is. A screenshot of the live diagram showed two real
    problems: the "glow" accent literals were tuned for a 7–14% wash and read as harsh/neon at 100%
    opacity, and a type with no members (`EmptyService`, `EmptyContract`, `EmptyValueObject` in the
    `Styling.Demo` sandbox) turned into a solid colour block with nothing to break it up, since the
    header-height branch (`hdr = kids ? base : h`) let the band cover the entire card when there was
    nothing to draw below it.
  - **Second attempt, also not shipped: a flat `rgba(acc, theme.isDark ? 0.55 : 0.7)` band.** It
    fixed the harshness, but a single opacity across the whole header still read as a hard block of
    colour butting up against the body rather than belonging to the card.
  - **What shipped: a two-layer shaded header.** `Header Band` is now only a soft base tint,
    `rgba(acc, theme.isDark ? 0.16 : 0.18)`, and `Header Wash` draws the shading on top as a
    vertical gradient — `linear-gradient(180deg, rgba(acc,0.38|0.40) 0%, rgba(acc,0.10|0.11) 55%,
    rgba(acc,0) 100%)` — so the accent is strongest at the very top edge and has faded to nothing by
    the divider. Composite peak is ~0.48, against the User Interface designer's ~0.19: the same
    *blended* idea (UI uses a faint radial glow), reapplied at Domain strength, which is what keeps
    the two families distinguishable while both read as shaded rather than banded.
    - The wash is sized to the band — `x+1, y+1, w-2, Math.min(40,h)-1` — inset by 1px because it is
      a Text layer drawn *after* `Outline` and would otherwise paint over the card's border. It
      carries **no `border-radius`**; that, not the path, is what keeps the header's corners square,
      so do not reintroduce the rounded radii the pre-restyle wash had.
    - **`Header Band`'s height is `Math.min(base, h)` and MUST stay bounded by a constant.** A draw
      layer's extent may read `h`, but it must never *equal* `h` on any branch: an auto-sized card
      takes its height from the union of its layers, so a layer whose height is `h` makes the card's
      height depend on itself. `Math.min(40, h)` is safe because it saturates at 40. **`h <= 50 ? h : 40`
      is not**, and shipping it broke the designer outright — a memberless element could no longer be
      placed on a diagram at all, by drag or by *Add to Diagram*, because the solver had no fixed
      point and collapsed the shape. Reverted. The same rule binds `Header Wash`'s
      `Height` (`${Math.min(40, h) - 1}`), and any future layer sized from `h`.
      - **Known, accepted cosmetic cost:** the platform rounds an auto-sized card's height up to a
        **10px grid**, and a memberless card measured ~43px when `Outer Rim` overshot by 1.5px top
        and bottom (that rim is now gone, so re-measure before relying on this), so it is allotted 50px and shows a ~10px strip of bare body colour
        under the header. Every card has the same rounding slack; rows merely hide it. Removing it
        by letting the header grow into the strip is the circular trap above, so a real fix has to
        come from the measured content instead — e.g. trimming `Outer Rim`'s vertical overshoot so
        a memberless card measures ≤40 and rounds to 40. Not attempted; it changes every card's
        glow ring, so it needs a deliberate design decision rather than an incidental one.
    - `Title` and the `«Type»` line keep their pre-restyle colours (`#e6edf3`/`#0f172a` for Title,
      `rgba(acc,0.9)` for Type) rather than a knockout — against a gradient that peaks below 0.5 and
      fades, the colours used everywhere else in the card read fine with no special-casing.
  - `Intent.Modelers.Services`' identity is a neutral header with a 6px full-height accent stripe down the left
    edge, keeping its rounded corners. `Intent.Modelers.Eventing`'s is fully rounded ends (radius =
    half the card's own height, capped at 25px) with a solid body, a dashed accent border and no
    header band at all. Neither
    reader-facing decision belongs in this file; see each module's own `CONTEXT.md`.
  - **A type drawn on a foreign designer's diagram keeps its own designer's silhouette ("home
    shape"), not the host diagram's.** `Class` and `Repository` stay square+banded when drawn on a
    Services diagram (via `Services.DomainInteractions`); `Service` stays rounded+striped if ever
    drawn on a Domain diagram. This was a deliberate call, not a default: the alternative (host shape)
    would keep one diagram visually uniform at the cost of the same type looking like two different
    things depending where it's viewed. Keep it in mind before diagram-scoping an override for a
    foreign type's visual — it fights this rule, and is only worth it for a type whose own home has
    no identity to keep. `Enum` is the one accepted case (next bullet).
  - **`Type-Definition` and `Api Gateway Route` are deliberately left out of this sweep — `Enum`
    was, and no longer is.** All three are owned outside the three restyled designer families, so
    under "home shape" their home has no new identity to take on. `Type-Definition` has no element
    visual at all in `Intent.Common.Types`, so it is never drawn as a card and there is nothing to
    style; `Api Gateway Route` belongs to `Intent.Metadata.ApiGateway`, its own designer family.
    **`Enum` is the exception that forced the issue**: it *is* drawn, so on a restyled diagram it was
    the single rounded "Glow" card among square or striped neighbours. It now carries a
    diagram-scoped override per family — square and gold here, rounded with a left stripe in
    `Intent.Modelers.Services` — while UI, Module Builder and any designer without an override still
    fall through to Common.Types' global gold card, which is unchanged and remains the type's own
    look. That reverses an earlier decision deliberately; see `Intent.Modelers.Services`'
    `CONTEXT.md` for the reasoning, the duplication it costs, and why Eventing cannot have one.
- **A `Diagram` has no element visual and is not drawn on a diagram (3.14.0).** The restyle gave it a
  neutral grey card first; it was then removed outright, on the decision that diagram-on-diagram is not
  functionality these designers need. The visual was diagram-scoped — `Diagram{Element Settings}` →
  `NewDiagramSettings{Diagram Settings}` → `Element Visual Settings` — not a child of the Element
  Settings, so a check that only reads the Element Settings' direct children will report it absent when
  it is not. `Diagram Settings` itself is what makes a Diagram *be* a diagram and stays; deleting the
  visual takes away only the card, leaving existing diagrams and the tree node untouched.
  `Intent.Modelers.Services` 4.1.0 removed its own at the same time (its was global, not diagram-scoped).
  `Intent.Modelers.UI` still declares one, diagram-scoped, and keeps it deliberately.
- **`Data Contract` is a muted tan, and its glyph is a single stroke recoloured to match.** It does not
  borrow UI's literal: UI's `Contract` had itself borrowed Domain's Data Contract glyph, so the two ended
  up sharing both the artwork and a tan `#9a7a50` stroke. They are not the same concept, and reading as
  though they were is worse than losing the borrowed literal. The glyph is still shared with UI — only
  the colour separates them. `resources/data-contract.svg` is a **single `stroke` attribute, not a
  gradient**, so it takes the midpoint of the accent pair rather than two stops; the tree `Icon` carries
  the same recoloured SVG, so card and tree cannot drift.
  - **It passed through Amber on the way and that step is superseded.** Amber was chosen to stay clear of
    `Domain Event`'s Rose and to read as orange against `Enum`'s yellow Gold. **Both of those premises are
    gone** — `Domain Event` is now gold and `Enum` is red — so do not reason from that note if you find it
    quoted elsewhere. Tan is now chosen for the opposite reason: it is deliberately *low chroma*, because
    muted-versus-saturated is what separates the Data shapes family from Events where their hues overlap.
    Amber also had to go because `Api Gateway Route` shared the identical value, and no two types may.
- **The two states the `Class` visual used to carry in fill and outline were re-homed, because the accent
  now owns both.** An aggregate root was a brighter, thicker Outer Rim rather than a lighter fill; a
  referenced class is a dashed outline rather than an amber/azure outline. The muted title that
  originally accompanied that dash was **removed**: on a Services or Domain Interactions diagram every
  domain type is referenced, so it fired on all of them, read as "disabled" rather than "from another
  package", and made the same entity look different depending which diagram it was opened on. The dash
  carries the state on its own. The
  aggregate-root detection expression (no incoming required single-valued `Association` end) is preserved
  verbatim — only what it returns changed. Rejected for aggregate root: a header badge, which collides
  with the Stereotype Icons strip — on a Domain diagram almost every `Class` carries the RDBMS `Table`
  stereotype with `displayIcon` on, so that corner is rarely free. (Superseded: the rims were later
  removed, see "A Domain card has ONE border". A root now shows as a brighter 2px `Outline` instead of
  a brighter rim.)
- **Superseded: association lines are colourless again, in every Domain and Services designer
  module.** The maintainer asked for all association lines to be the default grey. On every
  association visual, every `Line Color` (line, end point and navigable indicator) is now unset, which
  is what draws the client's default grey. That matches the pre-restyle `Association`, which had no
  Line Color. Filled end markers that carried an accent now `return 'gray'`. The UML hollow-and-filled
  vocabulary (`#ffffff` / `#000000` triangle and diamond fills) is untouched. The colour-by-target
  rule in the next bullet no longer applies; its notes on dash, curve and UML markers still do. The
  mapped-versus-unmapped colour branch (Entity Actions, `Perform Invocation`,
  `Domain Event Origin Association`) went with it. Unmapped is now told only by the `3,7` dash where a
  line has one. Modules swept: Domain, Domain.Events, Domain.StoredProcedures, Services,
  Services.DomainInteractions, Services.EventInteractions, Metadata.ApiGateway. Services.CQRS,
  Services.ProxyInteractions and Types.ServiceProxies had no coloured association visuals. The
  Eventing designer's own lines were deliberately left alone.
- **Lines take the accent of the card they land on, as a single literal for both themes.** Association
  scripts expose only `name`, `typeReference`, `association` and `getOtherEnd()` — referencing `theme`
  there is a load failure. Dash says the kind of relationship: solid for structure and inheritance, `6,4`
  for a dependency or invocation, `2,4` for event flow and annotation. **UML markers survive the
  unification**: unlike UI, which reduced every line to one arrowhead and one source dot, the Domain
  designer is a UML class diagram, so the hollow generalization triangle and the filled/hollow
  composition diamond are kept, along with the multiplicity secondary labels on both `Association` ends.
  Everything else is UI's vocabulary — the arrowhead path, the closed 8px source dot (replacing an
  unclosed leaky circle), and hiding an end's primary label when it only restates the target's name.
- **A type's glyph is declared twice, and the second declaration is the one that gets forgotten.** The
  card draws `Draw Svg Resource` → `Path` pointing at a file in the module's own `resources/` folder; the
  tree node draws the `Icon` property of the `Settings` stereotype on its `Element Settings`, which is the
  SVG **base64-embedded into the model**, not a path. Changing one does not touch the other. The restyle
  kept them in step in `Intent.Modelers.Domain` itself but not in the satellite modules — those got a new
  card and kept a legacy PNG tree icon — so a `Repository` was a teal card in the diagram and a blue
  PNG in the tree, and `Domain Service`, `Stored Procedure`, `Domain Event`, `Domain Event Handler` and
  `Value Object` drifted the same way. Fixed in `Domain.Repositories` 3.7.0, `Domain.Services` 1.4.0,
  `Domain.StoredProcedures` 1.3.0, `Domain.Events` 4.5.0 and `Domain.ValueObjects` 3.7.0. **When you
  change or recolour a card glyph, re-embed it in the `Icon` in the same pass.** The write is a designer
  script, not a file edit: the `Icon` property's `getValue()` returns a JSON string
  `{ source, type, absolutePathRelativeTo }`, so parse it, replace `source` with
  `data:image/svg+xml;base64,<the file, base64-encoded>`, and `setValue(JSON.stringify(...))` — mutating
  only `source` preserves the other two fields. **Two glyph files were also wrong at the source**:
  `repository.svg` carried `class.svg`'s own blue gradient stops and a `data-name="Query"`, and the two
  Domain.Events glyphs were ~16 KB of multi-colour legacy art; all three were redrawn flat in their card
  accent. `Domain Event Handler` and `Integration Event Handler` are **no longer the same colour** — they
  take neighbouring violets inside the Reactions band — but keep being told apart by shape as well, a
  bolt in a rounded badge versus a bolt with an arc. The shape distinction was load-bearing when they
  shared one sea green; it is now redundant reinforcement, and worth keeping for exactly that reason.
- **Recolouring an embedded `Icon` does not need the file re-encoded by hand, and the decode PROVES there
  was no drift.** The designer script sandbox has no `atob`/`btoa`/`Buffer`, so implement base64 both
  ways in ~15 lines of plain JS, then: decode the `Icon`'s existing payload, assert it round-trips
  (`encode(decode(x)) === x`), string-replace the old hexes for the new, and re-encode. Two checks fall
  out for free and are worth asserting every time:
  - **the decoded byte length equals the SVG file's byte length** — which is what proves the embedded
    glyph was the same artwork as `resources/`, rather than a stale revision being silently recoloured;
  - **the old hex was actually present** — a zero-replacement result means you targeted the wrong element.

  A hex-for-hex swap of equal length leaves the byte count unchanged, so the two lengths should match
  exactly. If they differ, re-embed the file instead of patching the payload.
- **A grep for an old colour CANNOT see inside an embedded icon, and that is how icon drift survives every
  other check.** The generated `.designer.settings` carry ~180 base64 SVG payloads; a text search for the
  old `R,G,B` or `#rrggbb` passes cleanly while a stale glyph sits inside one of them. **Decode every
  `data:image/svg+xml;base64,` payload and grep the decoded text.** That check, and only that check,
  caught 16 stale icons at the end of the band-per-role palette change — the four `New Service Proxy`
  options, `Model Repository`, and nine baked `New Enum` copies — after the card colours, the line
  literals, the build and model validation had all gone green.
- **Association-end and context-menu `Icon`s are a third surface.** Each association end and each
  context-menu option carries its own `Icon`, mostly still legacy PNGs. The restyle deferred them as a
  separate change; the **context-menu half of that sweep was done afterwards**, association ends were
  not and are still legacy PNGs (`Domain Event Association`'s ends, `Publish Domain Event`, …).
- **A context-menu option's icon comes from one of two places, and only one of them is yours to set.**
  This is the thing to check first when a menu icon disagrees with the element it creates:
  - An **Element Creation Option** has **no `Icon` property at all** — its `Option Settings` stereotype
    carries `Default Name`, `Allow Multiple`, `Type Order`, `Menu Group` and the rest, but no icon. The
    icon is resolved from the **target element type** when the Software Factory runs and baked into this
    module's `.designer.settings`. Nothing in the model to fix, and nothing drifts while the type is
    local. When the type belongs to **another module**, the copy is taken through this module's package
    reference, so it freezes at whatever version is installed *here* and goes stale the moment the owner
    restyles the type. `New Enum` was the case in point: `Intent.Common.Types` restyled `Enum` to an
    894-byte SVG for 4.2.0-pre.0 while Domain still referenced 4.1.2, so the menu kept the old
    7174-byte glyph. **The fix is to update the owning module here and regenerate — never to hand-edit
    the generated icon.** Also raise the `.imodspec` dependency floor, or a consumer on the old
    `Intent.Common.Types` gets the new menu icon against the old tree icon — the same mismatch reversed.
  - A **Run Script Option** *does* have an `Icon` on its `Option Settings`, hand-set and copied from
    nothing, so it drifts independently and silently. Set it from the element type's own `Settings` →
    `Icon` value (copy the whole JSON string; see the glyph-declared-twice decision above). `Model
    Repository` and `New Service Proxy` ×4 were swept this way.
  - Still outstanding at the time of writing: `New Enum` in `Modelers.UI` and `ModuleBuilder`,
    `New Service Proxy` and `Service Proxy (type registration)` in `Modelers.UI.ServiceProxies`,
    `Add Component` in `Modelers.UI.Core`, and `New Output Anchor` in `Modelers.CodebaseStructure`.
    `Modelers.CodebaseStructure`'s `Template Output` has the reverse defect — a blank element `Icon`
    under a menu option that carries a real SVG.
- **Entity lines stay `Elbow Connector`; event and invocation lines are `Curved`.** Orthogonal means a
  structural relationship and is the UML class-diagram convention that keeps a dense entity diagram
  readable; curved means a flow. So `Association`, `Generalization`, `Data Contract Generalization` and
  `Comment Association` stay orthogonal, while the Domain.Events lines and `Stored Procedure Invocation`
  are curved. Reversible in one property per line if one line type throughout is preferred.
- **Every Spine rail is the quiet one: 4px wide, the accent mixed 55% into the card base.** The
  maintainer found the full-strength rail too prominent. That was the 10px solid-glyph rail on an
  aggregate root, and the 7px solid-accent rail on every other Domain card. All of them first took the
  treatment a child entity (e.g. `OrderLine`) already had, `rail = 6` with `return mix(base, g, 0.55)`.
  The width was then narrowed to `rail = 4` on request ("even more subtle"). The `Root Cap` and
  `Class`'s `Header Divider` follow the same 4px.
  This covers the `Rail` layer on `Class`, `Data Contract` and `Enum` here, and on `Value Object`,
  `Domain Service`, `Repository`, `Domain Event` and `Stored Procedure` in their satellite modules.
  Only the `Rail` layer's own `rail` constant changed. Other layers still declare `rail = 7` in their
  shared prelude, which is harmless except where a layer positions against it. `Class`'s
  `Header Divider` did, and was moved with the rail so it still meets it.
  - **The aggregate root needed a new rail signal, because the rail had been its loudest one.** It
    keeps the other root signals: the lighter base, the 2px outline and the
    two-line header. On top of those, a conditional `Root Cap` draws a **solid glyph-turquoise** cap
    (`#64ccef` / `#2f9ec4`) over the rail for the header height only (`min(44, h)`). It uses the same
    aggregate-root expression as every other root layer. A root therefore reads as "rail starts loud,
    then goes quiet", and a child entity as "quiet all the way". Rejected: a header badge, for the same
    Stereotype Icons collision noted above.

- **Member-row Text styles declare no `color`, so the syntax highlighting shows.** Attribute,
  constructor, operation, enum-literal and property display functions emit `keyword` / `typeref` /
  `muted` / `annotation` tokens, and **any** `color` in the row's Style flattens them to one ink. The
  restyle had given every row `color: #c9d1d9 / #334155`. The result was a wall of muted grey that the
  maintainer reported as "harder to read". The colour was removed from every member row in this module
  and its satellites (`Value Object`, `Domain Service`, `Repository`, `Domain Event`,
  `Stored Procedure`). The `Comment` card's text keeps its colour, because it has no tokens. This is
  the same invariant `Intent.Modelers.Services` and `Intent.Modelers.Domain.Events` record for Service
  operations. Still open: rows use `'Segoe UI'` 12px where the pre-restyle rows used `Helvetica`
  (Arial on Windows). Segoe's smaller x-height reads thinner at the same size, so if rows still feel
  light, revisit the row font before touching colour again.

- **PARKED (current state): all the member-filtering features below are disabled for now, at the
  maintainer's request.** That covers the `Toggle Members` modes, `Hide from Diagram` /
  `Show on Diagram` / `Show Hidden Members`, and the mode icon. The drawing code is left in place;
  the features are switched off at two points:
  - **Every option's `Is Option Visible Function` begins with a `// Parked …` comment and
    `return false;`.** Seven options carry it: `Toggle Members`, which hides its whole submenu, and
    `Hide from Diagram` / `Show on Diagram` on each of `Attribute`, `Class Constructor` and
    `Operation`. The original visibility check follows, unreachable.
  - **`Diagram Display` targets `filter-function` with a body of `return false;`, so no Class carries
    it.** Every card script then reads `Mode` as `All` and `Hidden Members` as empty, so cards draw in
    full and the mode icon never shows. Its definition comment says the same.
  - **A Target Filter Function is a function BODY, and it must `return`.** The first park set it to
    `element => false`. As a body, that is a bare expression that returns `undefined`, and the
    designer treated `undefined` as "applies". Combined with Apply Mode `Always`, the stereotype
    stamped itself onto every element the designers touched:
    - every Module Builder element in this module, saved to 38 metadata files;
    - every element in the Module Builder designers of `.ValueObjects`, `.Repositories`,
      `.Domain.Services`, `.StoredProcedures` and `.Events`, which see the definition through their
      reference to this package. `.ValueObjects` then failed its Software Factory run with
      "Stereotype Definition Diagram Display could not be found".

    Changing the body to `return false;` removed the stamps in this module's designer. In the other
    five, a script calling `removeStereotype(<definition id>)` on every element removed them. All
    metadata was then re-saved, and only the definition file mentions the id. **Every other filter
    function in the repo uses `return …`; copy that form.** The history note below says the first
    park used `element => false` too. That park probably had the same latent bug, unnoticed because
    the Apply Mode was not `Always` then.
  - **To re-enable:** set the target back to elements-of-type `Class`, delete the two `Parked` lines
    from each option, and restore the two "New Feature" release-note bullets. They were removed while
    the features are hidden.
  - **Leftover values stay inert while parked.** A consumer whose classes already got the
    stereotype, while `Always` targeted `Class`, may still have it stored. Styling.Demo's `Order` had
    hidden members; they were cleared before parking.
  - **This is the second time the feature has been parked.** The first, as a trait, used the same
    two switches.

- **`Toggle Members` is the only way to change a Class's display mode. The `Diagram Display`
  stereotype behind it is deliberately hidden from the user.** The `Class` card's member rows read
  `Diagram Display` → `Mode`. A hidden row gets zero height, sits at the header line and draws
  nothing, so the visible rows close up beneath it:

  | Mode | Shows |
  |---|---|
  | `All` | every row |
  | `Connectable` | `Operation` and `Class Constructor` rows |
  | `Connected` | rows whose element has at least one association (`getAssociations().length > 0`) |
  | `None` | no rows; the card collapses to its header |

  `Toggle Members` is a submenu with one Run Script Option per mode. Each option hides itself when its
  mode is already active, so the menu offers only the other three. The maintainer wanted no way to
  apply or edit the stereotype by hand, so its definition is set as follows:
  - **Apply Mode `Always`, targeting `Class`.** Every Class carries it from the start. It never
    appears in *Add Stereotype* and cannot be removed.
  - **`Mode` has Is Active Function `return false;`.** The field never shows in the Properties panel.
    The `Toggle Members` Run Script Option flips it with `setProperty`, and a script write to an
    inactive property does take effect (verified in Styling.Demo).
  - **Icon display `return false;`, no display text, Order 1000.** The stereotype draws nothing on the
    card or tree, and sits at the bottom of the Properties panel.

  **No definition setting hides the stereotype itself.** The scripting API's stereotype-definition
  members have nothing for it. The panel may therefore still show an empty "Diagram Display" heading.
  Accepted costs:
  - `Always` writes the stereotype into every Class's metadata in every consumer application on its
    next save, which makes a noisy one-off diff.
  - The value is per element, not per diagram, so a class collapsed on one diagram is collapsed on all.
  - The stereotype generates typed accessors in `Api/Extensions/ClassModelStereotypeExtensions.cs`,
    which is public module API.

  **A collapsed card draws at header height even when its stored size is taller.** Zeroing the
  member rows alone was not enough. A manually resized card has auto-resize off and keeps its stored
  size (OrderLine stayed 280×160), so it showed a tall empty body. Neither obvious lever works:
  - **A computed root `Position Settings` → `Height` is not honoured.** It was tried, and the visual
    still reported its stored 160. The root visual's height comes from the stored or auto size. A size
    expression works only on child row visuals, which have no stored size.
  - **Scripts cannot resize a visual.** `IElementVisualApi` exposes `getSize()` and
    `isAutoResizeEnabled()` but no setter, and the macro APIs have nothing to resize or refresh with.

  So the **drawing** is clamped instead. Every full-height layer (`Body`, `Outline`, `Outline (Referenced)`, `Rail`) computes
  `__h` (`h` in `All`, otherwise clamped to the visible rows; see the filtered modes below) and uses
  `${__h}` where it used `${h}`.
  `Header Divider` uses `__h` in its condition, so it doesn't draw on a collapsed card.
  - **One script syntax error makes every `Class` unrenderable, with no error shown.** The
    collapse change prefixed the `Header Divider` condition with `const __dm = …`, but that condition
    already declared `const __dm` for the row-collapse logic. The duplicate declaration is a
    `SyntaxError`, and the client then silently refused to create any `Class` visual: cards vanished
    and could not be added to a diagram. **When prefixing an existing visual script, check its
    existing locals first, and compile-check every script before reinstalling.** Feed each decoded
    `<path>` / `<condition>` / colour / size / anchor value in the generated `.designer.settings`
    through `new Function(...)` in node. `new Function` is refused inside designer scripts ("Code
    generation from strings disallowed"), so this check has to run outside.
  - **`Toggle Members` re-adds a manually sized card to restore auto-resize on the current diagram.**
    Clamping the drawing left the selection box and hit area at the stored size. The visual API
    cannot resize, but `hideVisual` followed by `addElement(id, samePosition)` with no size brings
    the card back with auto-resize **on**. Tested on OrderLine: 280×160 manual became 250×40 auto.
    The script then re-adds every connection line whose id the diagram knew before the hide
    (checking the end id, the other end id and `getAssociation().id`). It only does this when
    `isAutoResizeEnabled()` is false, inside a `try`, so a failure never blocks the toggle.
    Consequences:
    - A manual width is reset too.
    - Re-added lines lose any hand-routed points.
    - Only the **current** diagram is refreshed. On other diagrams a manually sized card relies on the
      drawing clamp, and keeps its stored bounds until toggled there.
  - **Anchors were reverted to the original as a precaution.** An attempt to move the
    `Anchor Segments` bottom edge up for a collapsed card read `element`. It shipped together with the
    duplicate-declaration bug, so it is unproven whether anchor scripts get `element` at all. Until
    that is tested on its own, keep `Anchor Segments` dimensions-only. On a collapsed card that was
    resized by hand, lines on the bottom and side edges therefore still attach to the stored bounds.
  **Accepted limitation:** the visual's real bounds stay at the stored size. The selection outline
  and the click area therefore still cover the invisible lower part of a collapsed card that was
  resized by hand. Toggling back draws at the stored size again, so a manual size comes back
  unchanged. Any future full-height layer added to the `Class` card must use `__h` too, or it will
  poke out below a collapsed card.

  **How the filtered modes are built:**
  - **"Connectable" is a hard-coded list, not read from the schema.** A visual script cannot see
    association settings. Every row type declares anchor points, so anchors cannot tell the types
    apart either. The list comes from the association settings that end on a Class member in the
    Domain designer family:
    - `Domain Event Origin Association` (`Intent.Modelers.Domain.Events`) starts from an `Operation`
      or a `Class Constructor`.
    - `Stored Procedure Invocation` (`Intent.Modelers.Domain.StoredProcedures`) starts from an
      `Operation`.
    - No association ends on an `Attribute`.

    If a module adds an association to or from a Class member, add that member's type to the
    predicate in every row script, the root clamp and the `Title` width.
  - **"Connected" is model-level, not per diagram.** A row shows when its element has any
    association, whether or not the line is drawn on the current diagram. Visual scripts have no
    diagram access.
  - **Row order and zebra striping use the index among visible rows.** The row's
    `before + $index` became visible-rows-of-earlier-types plus visible same-type siblings before
    `$index`. The `Group Separator` draws on the first *visible* row of its type when visible rows
    come before it.
  - **Height clamp.** In a filtered mode a manually sized card is clamped to
    `hdr + 6 + n × 22 + 14`, where `n` is the visible row count. With `n = 0` it is clamped to the
    header, as for `None`. Auto-size measured in Styling.Demo is the content height plus 4, rounded
    up to a multiple of 10. That gives 80/100/120/150/230 for 1/2/3/4/8 rows on a root card. The
    `+14` overshoots that on purpose, so an auto-sized card is never clipped. A manual card may keep
    up to about 10px of spare body. `All` is never clamped.
  - **`Title` width counts only visible rows.** A filtered or collapsed card is sized to what it
    shows. This also makes a `None` card narrower than before; it used to keep its full-members
    width.
  - **A card not in `All` carries a small mode icon.** It is a single `Mode Icon` path layer, about
    14 × 9px, filled in the class glyph's turquoise. Without it, a filtered card looks like a class
    that simply has fewer members. `All` draws nothing, so ordinary cards stay clean.

    | Mode | Icon | Reads as |
    |---|---|---|
    | `Connectable` | hollow ring plus stub | an open port |
    | `Connected` | filled dot plus stub | the dot a line's source end draws |
    | `None` | three dots | members hidden |

    - **The ring is a filled donut**, made of two opposite-winding circles; the stub is a filled
      rectangle. Strokes were avoided because zero-area strokes clip in this renderer.
    - **It replaced a text pill** (`connectable` / `connected` / `collapsed`) at the maintainer's
      request. The pill was wider and noisier.
    - **It sits inline, never at the header's top right.** That corner belongs to the stereotype
      icons (`Stereotype Icons` is right-aligned from `y + 11`). The first badge was placed there and
      overlapped them. Every card places the icon on the `«Class»` caption line, starting at
      `x + 46 + ceil((spec + 2) × 6.6) + 4`, centred on `y + 12.5`. That position is a text-width
      estimate. (It used to sit on `y + 30.5` when the caption was below the name. A child card, which
      had no caption, put it after the name instead.)
    - **The `Title` width reserves room for the icon when the mode isn't `All`**, using a constant
      `__bw = 16`. On a root card it is `max(name term, caption + 6 + 16 + 12)`. On a child card it is
      `name term + 16 + 10`. Change the icon's size and that constant must change too.
    - A narrow card the user sized by hand can still clip the icon. That is accepted.
    - **The menu options carry 16px SVG versions of the same icons**, base64-embedded in each Run
      Script Option's `Option Settings` → `Icon`:
      - `Connectable`: a ring with a stub;
      - `Connected`: a dot with a stub;
      - `None`: three dots;
      - `All`: three rows;
      - the parent `Toggle Members`: a filter funnel.

      They use one fixed turquoise, `#2fa6d0`, because a menu icon can't follow the theme. They are
      hand-set copies, like every Run Script Option icon. Change the card's `Mode Icon` shapes and
      these must be redrawn to match.
  - The `Header Divider` keeps its own `None` check. Its `__h` clamp already hides it when no rows
    are visible.

  **Hiding individual members: `Hide from Diagram` / `Show on Diagram`.** The maintainer asked for
  a "remove from diagram" on a member, like the one a Class card itself has.
  - **A true per-diagram removal is not possible from a module.** A member row is not a stored
    diagram visual. Its visual id is derived (`memberId|parentVisualId`), and the renderer draws one
    row per child every time. Drawing scripts get no diagram context, and `IElementVisualApi` has
    nowhere to keep a list. So Delete on a selected row can only delete the element, and per-diagram
    hiding would need an Intent Architect change.
  - **What was built instead is per class**, the same trade-off as `Mode`.
    - `Diagram Display` gained a second inactive property, `Hidden Members`: a comma-separated list
      of member ids.
    - `Hide from Diagram` and `Show on Diagram` are Run Script Options on the `Attribute`,
      `Class Constructor` and `Operation` element types. `Attribute` had no context menu, so one was
      added.
    - Those types are shared with other owners (`Value Object`, `Domain Service`, `Repository` and
      others), so both options are visible only when `element.getParent()?.specialization === "Class"`.
    - `Hide` shows when the member is not in the list; `Show` shows when it is. A hidden member has no
      visible row, so `Show on Diagram` is used from the model tree.
    - `Toggle Members` → `Show Hidden Members` clears the list. It appears only while the list names
      a member that still exists.
    - `Hide` and `Show` prune ids of deleted members as they write.
  - **Hidden is checked inside the row-visibility test, so it combines with every mode.** Each test
    is `!hidden(k) && (mode test)`. The hidden test reads the list through `k.getParent()`, so the
    same expression works in every row, clamp and title script, whatever local each script uses for
    the class. Row height, position, zebra striping, separators, the height clamp, `Title` width and
    `Header Divider` all follow without any special case.
  - **`All` is no longer always unclamped.** The clamp and the `Title` badge reservation treat
    "`All` with a non-empty `Hidden Members`" like a filtered mode.
  - **The `Mode Icon` also shows in `All` when the list names an existing member.** It is drawn as a
    disc with a bar knocked out (`circ(…, 0)` plus a clockwise rectangle, so the bar is a hole under
    either fill rule). In other modes the mode's own icon takes precedence.
  - **The menu icons are a minus-in-circle (Hide) and a plus-in-circle (Show, Show Hidden Members)**,
    hand-set base64 SVGs in `#2fa6d0`, like the other `Toggle Members` icons.
  - **Verified in Styling.Demo:** hiding `Customer.Name` took the auto-sized card from 100px to 80px
    and the row to zero height, and Show restored it.

  History: it was first a trait (which generated an `IDiagramDisplayModel` interface, since removed).
  It was then parked, with the option hidden and the target filter `element => false`, before being
  unparked in this form.

- **`Data Contract` implements both `[Service Argument]` and `[Data Transfer Type]`; `Class` implements only
  `[Service Argument]`** (3.14.0). Both traits are owned by Intent.Common (see its `CONTEXT.md`). `[Data Transfer
  Type]` is what DTO-Fields, Command and Query returns, and Eventing message properties target, so a Data Contract
  can be a field type there while an entity can't. Don't add `[Data Transfer Type]` to `Class`: DTOs and integration
  messages must not expose entities. `DataContractModel` therefore implements `IDataTransferTypeModel`, which first
  exists in Intent.Common 3.11.11, so the `Intent.Common` dependency and NuGet reference sit at 3.11.11 (previously
  3.11.8 for `IServiceArgumentModel`).
- **`Data Contract`'s `AI Settings` rules say when it may sit on a data-transfer contract** (user decision
  2026-12-01). It describes what a Data Contract is for (a parameter object, or a projection or stored-procedure
  result row), and that using one as a DTO, Command, Query or integration message type is for modelling existing code
  that already does so. New designs use DTOs or Eventing DTOs. The same rule sits on each target element type (see
  Intent.Modelers.Services' `CONTEXT.md`), so an agent sees it whether it starts from the contract or from the field.
- **Interface-sourced members are marked by metadata, not by an association or stereotype** (3.14.0, user choice
  "option b" 2026-12-11, interface-modeling work item). Intent.Modelers.Types' **Sync Members from Interfaces**
  stamps each copied member with `interface-member-id` metadata. On `Class` and `Data Contract` cards:
  - Each `Attribute` and `Operation` row with that metadata draws an `Interface Mark` path layer: a steel lollipop
    (`#b8c0cc` dark, `#56606e` light) at `x + w - 17`, the same glyph the Interface card uses. Its Text widths lose
    12px when the metadata is present, so the name never runs under the icon.
  - The card draws an `Implements Suffix` text layer after the name: `: IFirst`, plus ` +N` for more interfaces.
    `+N` was chosen over listing every name because a card can implement many interfaces and the header has one line.
    The x position comes from a Segoe UI Bold advance-width table, because a Text layer cannot measure its sibling.
    It is hidden when fewer than 16px are left. Its right edge stops at the header's stereotype-icon gutter
    (`28 + 18` per stereotype on the element), so it never runs under the header icons.
  - A marked row's `Stereotype Icons` width loses 18px, so a row stereotype icon (such as the primary-key icon) sits
    left of the lollipop instead of on it.
  - The `Data Contract` card's width estimate adds the suffix's width, plus 12px for each marked row. The `Class`
    card's width is user-owned (see above), so it is not grown; the suffix hides when it does not fit.

  Rejected: a tinted row (it clashes with zebra striping and the "default" tag) and one icon per interface (a member
  several interfaces declare is synced once, so it would get several icons for one row). The same pattern is applied
  in Services, CQRS, Eventing and User Interface, so keep the geometry the same across them.

## Invariants & Constraints
- **The naming field titles in Domain Settings are a contract.** Renaming `Attribute`, `Entity`, `Operation`
  or `Parameter Naming Convention` silently stops that naming from being applied, here and in every other
  module's script that reads the field by title. Renaming `Entity Naming Convention` would also rename the
  generated `EntityNamingConvention()` accessor.
- **A layer's order among its siblings in the Module Builder is NOT its draw order. The Software Factory
  emits every `drawPath` first, then every `drawText`, then every `drawSvgResource`, whatever order the
  layers sit in in the model.** So a Path can never paint over a Text, however far down you put it. This
  cost a round trip: `Class`'s `Top Band` (a 4px bright bar at `y + 1`) was added as the last child of
  the visual and was still invisible on a real diagram, because `Header Wash` — a Text layer carrying the
  header gradient from `y + 1` at up to 85% alpha — is emitted after every path and painted straight over
  it. The fix was to start the wash at `y + 5`, below the bar, rather than to reorder anything. **Check
  the emitted order, not the model's, whenever two layers overlap**: read `<display>` in the generated
  `.designer.settings` and list the child tags in sequence. If a Path genuinely must sit on top of a
  Text, it has to become a Text layer with a CSS `background` (which is how `Header Wash` draws a
  gradient in the first place).
- **An expression that embeds the shared colour prelude is a copy, and the dead ones drift silently.**
  Each draw layer's expressions are standalone scripts, so `Class`'s root/child fill prelude is pasted
  into roughly twenty of them — including `Condition` and `Line Width` expressions that declare `base`
  and never use it. When the fills changed, those inert copies kept the superseded literal and a grep for
  the old colour still hit eight times. They were harmless only until someone edited one to use `base`.
  **Re-set every expression carrying the prelude when the fills change, then grep the generated output
  for the old literal and require zero hits** — the same discipline the embedded-icon note below
  describes, for the same reason.
- **`Association`'s dash no longer encodes nullability.** It previously derived a dash from the far end's
  nullability and collection-ness and logged `console.warn('unable to determine')` when it could not.
  Under the dash vocabulary above a dash means the *kind* of relationship, and the multiplicity label and
  the filled/hollow diamond already carry nullability twice over, so that branch and the stray warning
  were dropped. The Document Store `5,5` dash is **kept** — nothing else on the line says it — and is the
  one place where a dash does not mean "dependency".
- **`Domain Event Origin Association`'s `Line Color` encodes an unmapped mapping, not just a colour.** Its
  expression returns grey when the origin has no mapping; the restyle substituted the rose literal for the
  `null` branch rather than replacing the expression, so a mapped line is rose and an unmapped one is
  still grey. Do not flatten it to a literal.
- **A member row must not set its `Text`.** Leaving a row's `Text Draw Settings` with no `Text`
  expression falls through to Intent Architect's platform element display, which renders `Name: type`
  with the type in its own syntax-highlight colour and appends the stereotype-driven suffixes — the
  `[500]` on a length-constrained string, a default value, an `Attribute`'s nullability. That is the
  only way to get any of it: a script can read `typeReference.display`, but not the highlight colours
  or the suffixes. The restyle initially set `Text` to `element.getName()` and drew the type as a
  separate right-aligned monospace layer, which lost the colon format and every suffix; the type layer
  was deleted and `Text` cleared on all five rows that had it (`Class`/`Data Contract` `Attribute`,
  `Value Object` `Attribute`, `Domain Event` `Property`, `Stored Procedure Parameter`). `Operation`,
  `Class Constructor` and `Enum` literal rows never overrode it, which is why only attribute-like rows
  regressed. The row's `Style` may still set a `color` — it is the fallback for the parts the platform
  does not colour itself, and the name picks it up while the type keeps its own.
- **An attribute-like row's text box must be sized to its content, not to the row width.** The platform
  draws an attribute, property or parameter as *two columns* — name left, type right-aligned inside the
  text box — while an operation gets one joined string (`Activate(): void` reads correctly at any
  width). Given the full row width, the name and type therefore land at opposite ends of the card, which
  is invisible on a narrow card and glaring on a wide one. Cards auto-resize now, and a class with a long
  constructor signature is very wide, so the five attribute-like rows size their `Width` from
  `name + ": " + typeReference.display` with a flat 30px allowance for a stereotype suffix, capped at
  `w - 58` so it can never overflow. Keep the 6.9px-per-character estimate here in step with the card's
  own auto-width estimate on the `Title` layer, which measures a member label at 6.5px per character
  (plus 28 for an attribute-like row's icon and gutter, plus 12) and the type's own name at 7.4px plus 28.
- **The card's auto-width is capped, and the cap lives on the `Title` layer.** A card has no width of its
  own: its root `<size width="${w}" …>` is the platform's computed bounds, which grow to contain the
  widest child draw layer. Before the restyle every child was pinned to `${w}` or `${parent.w}`, so a
  card could never grow and long text simply clipped. The restyle's `Title` layer measures its content
  instead, which is what makes a card widen — and an `Order` with a seven-parameter constructor reached
  640px on a `Show in Explorer Diagram`, which read as broken next to its neighbours. Every `Title`
  width expression therefore wraps its content terms in `Math.min(380, …)` while leaving the `w - 74`
  term outside it, so a card still grows to fit a long name and still follows a manual resize, but
  stops at roughly 420–430px on its own and clips past that. 380 is the *title* ceiling; the card lands
  about 50px wider than the title layer, so change the two together. All eleven `Title` layers across
  the six Domain modules carry the same literal — grep `Math.max(w - 74, ` to find them, and keep them
  in step so no one type outgrows the rest.
- **`Anchor Segments` and `Hide Label` need Module Builder 3.21.1 or later** to model. Older Intent
  Architect clients ignore segments and fall back to edge midpoints, which is the behaviour users had
  before, so no `supportedClientVersions` floor was raised by hand for the styling itself. Taking the
  Module Builder update did move the floor on its own, though: `Intent.Modelers.Domain` and
  `Intent.Modelers.Domain.ValueObjects` regenerated from `[5.0.0-a, 6.0.0-a)` to `[5.1.0-a, 6.0.0-a)`,
  because 3.21.1 writes its designer settings in the Persistence V2 format. That value is generated
  from the Module Builder model — do not hand-edit it back. The other four Domain modules were left
  on their existing lower floors by the same regeneration. Top-level cards use `Anchor Spread`
  `Even` with rounded-box segments at `r = 8`; member rows keep their degenerate left/right points with
  `Anchor Spread` `Off`, and keep the deprecated `Anchor Points` for older clients.
- **RDBMS `Index`, `Index Column` and `Trigger` are deliberately still unstyled.** `Intent.Metadata.RDBMS`
  has no Module Builder element tree — its Domain contribution is a hand-shipped package that its
  `Module Builder.designer.config` merely references — so authoring card visuals for them is a different
  piece of work. They are rarely placed on a diagram at all.
- A Validate Function must `return` its message: `return validateOperation(lookup(id));`. A bare
  `validateOperation(element);` runs, but its result is discarded, so the designer never shows the error.
  This is why the Operation duplicate check reported nothing until 3.13.3.
- The Operation duplicate-signature logic is a hand-pasted copy of the compiled block from
  `DesignerMacros/src/services-operation-validation/common`. Keep it in step with that source. See
  Intent.Modelers.Services' `CONTEXT.md` for the signature rules and the other copies.
- The `New Diagram` Run Script Option script is copied, identically, into Intent.Modelers.Services and
  Intent.Modelers.UI, once per Package and Folder context menu. Change every copy together.
- The `Data Contract` visual is a hand-made copy of the `Class` card, without the Constructor and Operation
  rows. When the `Class` shape, title or Attribute row layout changes, change the `Data Contract` one too.
  A type has exactly one Element Visual Settings. When two branches each add one for the same type, delete
  one after merging, or the designer gets two visuals for that type.
- Never delete a hidden `New Diagram` Element Creation Option. It is what makes Diagram an accepted child
  of the Package and Folder, so removing it stops scripts (and AI agents) from creating Diagrams there.
- Code that creates a Diagram must name it and, if needed, call `loadDiagram()` itself. Nothing does
  either on creation any more.
- A diagram that should draw `Association` or `Generalization` lines must have its own Association Visual
  Settings for them: a new diagram type in the Domain designer, or one in another designer (the way Services
  Domain Interactions declares `Domain Event Origin Association` on its diagram). Without them the lines are
  not drawable there, and any already saved on such a diagram load as lost visuals.
