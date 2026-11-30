# CONTEXT.md — Intent.Modelers.Services.EventInteractions

## AI Context additions (v2.0.8)

- `Subscribe Integration Event`/`Subscribe Integration Command`: a chained domain interaction (Create/Query/Update/Delete Entity Action) must attach from the association's own Target End node, not the `Integration Event Handler` element — the handler itself has no such context-menu option, only its Target End does.
- `Publish Integration Event`/`Send Integration Command` own `Publish Message Mapping`. Same policy as `Intent.Modelers.Services.DomainInteractions`'s `CONTEXT.md`: don't map unless the user explicitly asks — wire only the association, `// IntentIgnore` the publish call, hand-write field assignment in code. Avoid `mapExpression` for strings when mapping is used.
- `Subscribe Integration Event`/`Subscribe Integration Command`: added a "Diagram layout" bullet — place the message/handler node and this association's Target End node together in ONE `apply_change_diagram_layout` call and route the edge there too. Cause: an agent wiring a new message + subscription in one pass split placement/routing across calls and errored/wheelspun, even though the general rule already exists in `intent-architect-mcp` SKILL.md ("an edge routes only when both endpoint nodes are placed in the same call") — the generic rule wasn't surfacing at the point of decision for this specific cross-designer pattern, so it's repeated here where the attach-point rule already lives.

Keep additions here terse — bullet the symptom/rule, no elaboration.

## Architectural Decisions

- **`Integration Event Handler` is styled exactly like a `Service`, with no event marker.** It uses
  the Services `Glyph` card: borderless, 36px glyph at `x + 10` on a filled, tinted circular disc,
  name and caption at `x + 54`, 54px head, plain `«Integration Event Handler»` caption. Accent
  unchanged: `#aa82f6` dark / `#6836c4` light.
  - **Why no event look:** the handler is technically part of integration, but it is *defined on the
    Services designer*, and every card here is styled by where its type is defined. The event look
    (a dashed ring made of 12 filled segments) belongs only on the types that *are* events or
    contracts: `Message`, `Integration Command` and `Eventing DTO` below. **This supersedes the two
    bullets on the event marker further down for the handler:** it lost both its dashed marker and
    its `↓` arrow at the maintainer's request. `Domain Event Handler` was changed the same way. Those
    bullets still explain why the three contracts never carry an arrow. The caption rule they
    describe has since been removed from every Services card, and the contracts' dash is now the
    segmented ring.
  - **This supersedes the 2.0.x left-stripe decision** (header band repurposed into a 6px full-height
    accent stripe, divider neutralised, glow wash hidden). The stripe became Domain's `Spine` identity,
    so Services vacated it; see `Intent.Modelers.Services`'s `CONTEXT.md`.
  - **The event marker is two things, and they are deliberately different in kind.** The caption rule
    is **dashed** (`Line Dash Array` = `return "5,4";`) where every non-event Services card draws it
    solid, and the type caption is prefixed with a **direction arrow** — `↓` for anything that
    subscribes, `↗` for an event that is raised. The dash carries the *category* at board scale,
    because the rule is the only line a Glyph card draws and a dashed one is visible at a glance
    across a whole diagram; the arrow carries the *direction* at card scale. Either alone was weaker:
    the dash says nothing about flow, and the arrow is invisible until you are close enough to read
    9.5px text.
  - **An arrow is only correct where direction is a property of the element itself.** Handlers
    subscribe and a Domain Event is raised, so both are unambiguous. A *contract* — `Message`
    (the type behind the **New Integration Event** menu item), `Integration Command`, `Eventing DTO` —
    has no inherent direction: it is published by one party and subscribed by another, and that lives
    on the association. Those three carry the **dash only, deliberately**. A bidirectional mark and an
    assumed `↑ published` were both considered and rejected with the maintainer — decoration that
    says nothing, and a claim that is wrong on any board where the message is consumed. Keeping the
    arrow rare is what keeps it informative.
- **The three Eventing contracts are drawn TWICE, and the Services copy lives here.** `Message`,
  `Integration Command` and `Eventing DTO` are owned by the **Eventing** designer, whose `CONTEXT.md`
  records a deliberate pill/stadium card so that Eventing reads as neither Domain nor Services. That
  pill is untouched and must stay. What this module adds is a **Services-diagram-scoped** Glyph visual
  for each, inside its `Diagram` extension's `elementVisualSettings` — so the same type is a pill on an
  Eventing board and a dashed Glyph card on a Services board.
  - **This is the `Domain Event` pattern, and it is the sanctioned way to restyle a foreign type.**
    `Intent.Modelers.UI`'s standing warning is about *retargeting a global declaration* into a module
    that does not own the type; a diagram-scoped visual is additive and leaves the owner's global
    declaration alone. Rejected: converting the Eventing cards globally, which would have cost
    Eventing its identity to buy Services consistency.
  - **Their icons had to be copied into this module, and they will drift.** A `Draw Svg Resource`'s
    `Resource Path` resolves against the **declaring** module, so `message.svg`, `integration-command.svg`
    and `eventing-dto.svg` now exist in BOTH modules' `resources/`. This module's pre-existing
    `message.svg` (16 KB) and `message-command.svg` were stale legacy copies drawn by nothing —
    `message.svg` was overwritten with Eventing's current 609-byte version. **When Eventing redraws any
    of these three, re-copy it here**, or the Services card and the Eventing card diverge.
- **`Subscribe Integration Event` / `Subscribe Integration Command` are association visuals, not
  cards.** They sit outside `diagramSettings` and were untouched by the Glyph conversion. If a future
  change sweeps "every event visual", check the containment before assuming a card.
- **The integration lines keep their soft-yellow "crosses the boundary" colour through the restyle.**
  Since 2025 (`f685bd7ad5`) a subscription line is always soft yellow (`#FFD479` dark / `#977c00`
  light), and a publish or send line is yellow once its message is mapped (`getMappings()[0]`), else
  grey. The restyle first replaced this with a uniform grey; that was reverted at the maintainer's
  request, so do not grey these lines when sweeping line colours. The end markers have no Fill
  Color of their own, so the client fills them with the line's colour.
  - **A subscription's arrowhead is on its SOURCE end.** The handler is the association's source and
    `Reverse Flow Direction` is on, so the arrow belongs on `[source]` and the dot on `[desintation]`.
    That is the reverse of the publish and send lines. The restyle copied the publish ends onto the
    subscriptions, which put the arrow on the message. A change to the markers must keep the two kinds
    of line apart.
  - **A second "Subscribe to Integration Event/Command" drawn by hand on a handler gets stuck** until the
    client fix lands. This is a client bug in its spread code; see Intent.Modelers.UI's CONTEXT. The cards
    keep `Anchor Spread` = `Even`. Subscriptions created through the model are unaffected.
  - **Never give a target end's Point Settings a script that reads `theme`.** The client evaluates the
    line and the SOURCE end with `theme` in scope, but the TARGET end (`[desintation]`) with the target
    end's plain API context, which has no `theme`. Its script cache is keyed by the script's text and
    keeps the first error fallback it is given. The line colour is evaluated first, with none. So the
    same text reused on the target end throws, and the throw stops the whole line rendering. On these
    associations that meant existing subscriptions vanished from diagrams and could not be dragged on,
    and "Subscribe to Integration Event" left a loose line that could not be connected. Leave end Fill
    Color empty (the client uses the line's colour), or write a target-end script that never touches
    `theme`.
