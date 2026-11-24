# Context: Intent.Modelers.Domain

## Purpose
A domain designer based on UML class diagrams for expressing entity relationships.

## Architectural Decisions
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
  `Value Object` sits in the blue "model structure" family rather than beside `Data Contract`, so blue
  reads as "a type in your domain model" and the muted warm hues as "a plain data shape" — it also
  carries behaviour, which `Data Contract` does not. `Comment` keeps its folded sticky-note shape and is
  not a card.
- **Each designer family now has its own silhouette and header treatment, on top of the shared hue
  system above — this is the point at which "one card visual" (the previous bullet) stopped being
  literally true.** Domain's identity is **square corners + a shaded (gradient) accent header**:
  `Outer Rim` / `Body` / `Header Band` / `Outline` / `Outline (Referenced)` all switched from a
  rounded-rect arc formula to a plain box path (`M${x},${y} h${w} v${h} h-${w} z`, with `Outer Rim`
  outset by 1.5 and `Aggregate Rim` by 3 on every side — same literal offsets as before, just without
  the arc). `Header Wash` is **active and carries the header's shading** — it spent one iteration
  hidden behind a flat band, which is why older notes describe it as disabled. Applies to `Class`,
  `Data Contract` and the Domain-diagram `Enum` here, and from their own modules to `Repository`, `Domain Service`,
  `Stored Procedure`, `Domain Event`, `Domain Event Handler` and `Value Object` — copy this pattern
  there rather than reinventing it.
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
    any Domain-family type whose block still contains a rounded `a6,6 0 0 1` arc, a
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
        **10px grid**, and a memberless card measures ~43px (40px header plus `Outer Rim`'s 1.5px
        outset top and bottom), so it is allotted 50px and shows a ~10px strip of bare body colour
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
  now owns both.** An aggregate root is a brighter, thicker Outer Rim rather than a lighter fill; a
  referenced class is a dashed outline rather than an amber/azure outline. The muted title that
  originally accompanied that dash was **removed**: on a Services or Domain Interactions diagram every
  domain type is referenced, so it fired on all of them, read as "disabled" rather than "from another
  package", and made the same entity look different depending which diagram it was opened on. The dash
  carries the state on its own. The
  aggregate-root detection expression (no incoming required single-valued `Association` end) is preserved
  verbatim — only what it returns changed. Rejected for aggregate root: a header badge, which collides
  with the Stereotype Icons strip — on a Domain diagram almost every `Class` carries the RDBMS `Table`
  stereotype with `displayIcon` on, so that corner is rarely free. Accepted cost: the Outer Rim already
  makes every card look selected (visual scripts get no selection state), so rim intensity is a second
  meaning on an already-loud part.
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

## Invariants & Constraints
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
