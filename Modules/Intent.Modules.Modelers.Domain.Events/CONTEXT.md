# Intent.Modelers.Domain.Events — Context

Introduces `Domain Event` and `Domain Event Handler`. The module spans **two designers**, and that
split is the thing to understand before changing anything visual.

## Architectural Decisions

- **The same element type is drawn twice, in two identities, on purpose.**

  | Designer settings file | Types drawn | Identity |
  |---|---|---|
  | `Domain Event Types` | `Domain Event` | **Spine** — full-height left accent rail |
  | `Domain Events Services Extension` | `Domain Event`, `Domain Event Handler` | **Glyph** — borderless, 36px glyph top-left |

  A `Domain Event` on a **Domain** diagram is a domain concept and wears Domain's rail. The *same*
  type on a **Services** diagram is part of the service surface and must wear Services' Glyph card.
  Changing one does not change the other, and they must not be unified: the whole point of the
  restyle was that a glance at a diagram tells you which designer you are in. See
  `Intent.Modelers.Domain`'s `CONTEXT.md` for Spine and `Intent.Modelers.Services`' for Glyph.

  - **This is how the bug got in.** The Domain sweep converted all three cards to Spine, including
    the two in the Services extension, which put Domain's rail on Services boards — exactly the
    convergence the restyle set out to kill. It was not caught until someone looked at a Services
    diagram with events on it. **Before converting a card in this module, check which settings file
    it lives in.**

- **On the Services diagram, `Domain Event` is an event from Domain; `Domain Event Handler` is a
  plain Services element.**
  - **`Domain Event`** is styled **exactly like the other Domain elements on a Services diagram**
    (`Class`, `Repository`, `Domain Service`, `Stored Procedure`):
    - a **filled**, tinted rounded square behind the glyph (`s = 21`, corner `r = 9`, centre `x + 36`);
    - a gold `Origin Band`, a 4px square-ended bar inset 5px from the card edge, 42px tall and aligned
      with the square, filled with the `Domain Event` card's Domain rail colour
      (`mix(base, g, 0.55)`, copied from `Domain Event Types`). Keep the two in step;

    - content 8px right of native Glyph geometry (glyph `x + 18`, text `x + 62`);
    - a plain `«Domain Event»` caption.

    It deliberately has **no event marker**: no dashed ring and no `↗` arrow. An earlier round gave it
    a dashed rounded square (12 filled segments) and the arrow, so it read as "event from Domain". The
    maintainer reversed that: on a Services diagram, a type is styled by the designer it comes from,
    not by being an event. See `Intent.Modelers.Services.DomainInteractions`' `CONTEXT.md` for the
    full rule and the rejected band placements.
  - **`Domain Event Handler`** is styled **exactly like a `Service`**: a filled, tinted circular disc,
    no dashed ring, and a plain `«Domain Event Handler»` caption with no arrow. The maintainer's
    reasoning was that a handler is technically part of integration, but it is *defined on the
    Services designer*. Styling a type by where it is defined is the rule for every card here, so the
    event look belongs only on the event types themselves. An earlier round gave the handler a dashed
    circle and a `↓ subscribes` arrow; both were removed at the maintainer's request.
    `Integration Event Handler` was changed the same way (see that module's `CONTEXT.md`).
  - The caption rule (and its dashed variant) has been removed from every Services card. It is no
    longer an event marker.

- **The accents are counter-intuitive and worth stating.** `Domain Event` is **gold**
  (`#f2ce4a` / `#9e8008`); `Domain Event Handler` is **periwinkle** (`#928aee` / `#4c40b4`). Reading
  the palette alone suggests the opposite pairing — resolve it from each card's own `Symbol`
  resource (`domain-event.svg` vs `domain-event-handler.svg`), not from the colour.

## Invariants & Constraints

- **A member name is highlighted by its element type's `Display Text Function`, never the row's
  `Style`.** The name must be its own rich-text token carrying `cssClass: 'function'`, and the row's
  `Style` must then declare no `color` at all — any declaration, `inherit` included, flattens the
  token to one ink. The Services-diagram handler row's hard-coded colour was removed for this reason.
- **`Domain Event Handler Association` and `Domain Event Origin Association` are line visuals**, not
  cards, and were untouched by the Glyph conversion. All association lines in the Domain and
  Services designers are now the default grey, with no `Line Color` set. That includes
  `Domain Event Origin Association`, whose old mapped-versus-unmapped colour branch was removed on
  purpose (see `Intent.Modelers.Domain`'s `CONTEXT.md`). Don't reintroduce colour here without that
  decision being revisited.
