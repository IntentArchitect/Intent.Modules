# Context: Intent.Metadata.ApiGateway

## Purpose
Designer metadata for API gateways: the `Api Gateway Route` element and its `Body Field` children, its `Route Association`
to a downstream HTTP endpoint (Command, Query or Operation with `Http Settings`) modelled elsewhere, the folder and
package extensions that host them, and the menus that create routes in a gateway's Services designer. The module
generates no code of its own. Code generation lives in other modules (e.g. Intent.ApiGateway.Ocelot in
Intent.Modules.NET), which read a route's downstream endpoints, and an endpoint's upstream routes, through the
`RouteAssociation` extension methods in `Api/`.

## Architectural Decisions
- **Manage Gateway Routes is a file-resource macro, not inline script** (1.0.0-pre.0) - the logic is
  TypeScript in `DesignerMacros/src/api-gateway/manage-gateway-routes/`, compiled into
  `resources/manage-gateway-routes.js`, registered as a Module Builder `Script` (File Resource) and called from a
  `Run Script Option` with `await manageGatewayRoutes(element);`. This follows the service-synchronizer and the
  WebApi "Expose as HTTP Endpoint" options. Rebuild the `.js` with `tsc -p` on that folder after changing the
  `.ts`; the `.js` is committed because the packager copies `resources/` into the imod as-is.
- **New routes are created under the element the menu was opened on.** The user picks where routes go by where
  they right-click. Rejected: placing them next to an existing route for the same package (the spike's
  behaviour), which is invisible to the user and surprising when a package has routes in several folders.
- **Submitting the form is the confirmation; no dialog before or after.** The changes are made at once, the designer
  shows them, and Ctrl+Z undoes them. The form's help text warns that removing a route drops its hand edits in
  `ocelot.json`. Rejected (1.0.0-pre.0): a confirm dialog after submitting that listed the adds and removes, and an
  info box afterwards counting them. The user found both redundant clicks, since the ticks already say what changes,
  the tree shows the result and undo is one keystroke. A `tree-view` field raises no change event, so the form itself
  cannot show a live summary.
- **The sync checkbox appears only when a route has drifted.** It updates routes whose verb or route no longer matches
  their endpoint, and starts ticked. With nothing drifted it is left off the form, because a disabled "(0)" checkbox
  only raised the question of what it was.
- **The submit button reads "Done", not "Apply", for now.** The form sets `submitButtonText: "Apply"`, but the
  nightly Intent client ignores it (`config.submitButtonText ?? index == last ? "Done" : "Next"` parses as
  `(config.submitButtonText ?? index == last) ? ...`, in `DynamicFormDialogViewModel`). The setting is kept, so the
  button reads Apply once Intent fixes that; help text and docs say "submit the form" rather than naming the button.
- **Endpoints directly in a package sit at the package's top level in the tree, after its folders.** Only an
  endpoint whose parent is a folder or service is grouped under that parent; for one at the package root,
  `getParent()` is the package, which has no `getIcon()`.
- **"Cannot read properties of null" from `createElement` on Apply means the designer reloaded under the open
  form.** Intent disposes a designer's element registry when it reloads it, for example when a module install or
  restore finishes. The form's macro still holds the old designer, so its first `createElement` fails. The macro
  cannot recover from that; close the form and run the option again.
- **The form shows each route's security and rate limit as read-only tags, not as columns** (1.0.0-pre.0). The tags
  ([SECURED] / [UNSECURED], [RATE LIMITED]) are coloured text after the row, the same idiom as the Synchronize with
  Domain Entity tree in Intent.Modelers.Services.DomainInteractions. Rejected: a Secured and a Rate limit checkbox column
  per row, which the client asked about. The Dynamic Form API has no grid or table field, and a tree-view row has one
  checkbox. Editable columns need a new field type from the Intent team. Until then you change both on the route in the
  designer.
- **The tags read stereotypes this module doesn't own, by definition id, without a dependency.** Secured
  (`a9eade71-...`) and Unsecured (`8b65c29e-...`) come from Intent.Metadata.Security, and Rate Limit (`fee00939-...`)
  from Intent.ApiGateway.Ocelot. Without those modules no route carries them, so every route shows [SECURED]. That
  matches what Ocelot generates, since routes are secured by default. The security rule must stay the same as Ocelot's
  `IsUnsecured`: the closest Secured or Unsecured on the route, its folders and then its package decides, and Secured
  wins where one element has both. A change to either side means changing the other.
- **Route naming, verb, route and body come from the `Route Association` event scripts**, not from the macro.
  The macro only creates the element and the association, so the menu and "New Api Gateway Route" produce the
  same route.

- **A non-HTTP route target is flagged, not prevented** (1.0.0-pre.0). The Route Association's Downstream End has a
  Validate Function that errors when the target has no `Http Settings`. Rejected: narrowing the end's Target Types,
  because types cannot filter on a stereotype (Target Traits match element types, not applied stereotypes), and an
  endpoint can lose `Http Settings` after the route exists, which only validation catches. Generators must still
  guard against it (Intent.ApiGateway.Ocelot raises an `ElementException`), since a model can be saved with the error.
- **`getMethodAndRoute` returns `result: "NotHttp"` instead of throwing** when the target has no `Http Settings`. It is
  compiled from `DesignerMacros/src/api-gateway/_common/` into the Route Association On Changed script and, since the
  1.1.0 restyle, into the card's verb-and-route slot (the `Route` Text Draw Setting's `Text`, `Condition` and `Width`),
  which replaced the old Display Route and Display Verb texts. A change to `_common/` means recompiling it and
  re-pasting all four copies; the slot's three copies keep their own hand-written tail after the function, which maps
  each `result` to the shown label. On Changed clears the route's `Http Settings` and Body, as On Deleted does.

- **An `Api Gateway Route` is drawn as a card, in the same visual system as the Domain, Services and User Interface
  designers** (1.1.0). Accent-coloured header band, icon, a single fixed-height line under the title, compact
  `Body Field` rows, `Anchor Spread` = `Even` with rounded-box anchor segments at `r = 8`. The card layout, geometry
  and row rules are specified in `Modules/Intent.Modules.Modelers.UI/CONTEXT.md`; the family palette that assigns the
  accents is in `Modules/Intent.Modules.Modelers.Services/CONTEXT.md`. Nothing here re-derives either — change them
  there and mirror the result.
- **The accent is purple (`208,132,212` dark / `148,60,156` light), in the "external boundary" family it shares a
  BAND with — but not a value — alongside `Service Proxy`.** Both are a call leaving the system. The palette itself is
  defined once, in `Modules/Intent.Modules.Modelers.Services/CONTEXT.md`; do not re-derive it here.
  - **It previously shared `Data Contract`'s exact amber, and that is the pair the earlier note said to split if they
    ever met on one surface. They were split for a different reason.** They still never appear on the same diagram —
    a route is confined to the Api Gateway designer's own diagram — so proximity was never the trigger. What forced it
    is that **every element type must now have a colour of its own**, which makes a shared value impossible regardless
    of whether the two can be seen together. Purple is also closer to the colour a route wore in the tree previously
    than amber ever was, so the split cost nothing and recovered some familiarity.
- **The line under the title shows the verb and route alongside the specialization.** Every other card in the system
  puts `«Specialization»` there; a route also needs its verb and path, so the slot carries both. The slot is one line
  of fixed height either way, so the header stays 40px tall on every card and nothing below it shifts.
- **The restyle extracted the existing `getMethodAndRoute` helper rather than retyping it.** The helper that computes
  the label was lifted out of the old `Display Route` Text Draw Setting and re-used in the new card's header. It is
  not trivial logic and re-deriving it would have silently dropped cases:
  - an `Http Settings` stereotype **on the route itself** overrides the verb and route it would otherwise inherit,
    per-property — a custom verb with an inherited route is valid;
  - otherwise the verb and route come from the single endpoint reached through `Route Association`, prefixed by the
    owning service's `Http Service Settings` → `Route` when the endpoint's parent carries one;
  - **no** endpoint renders `[Disconnected]`, **more than one** renders `[Aggregate]`, and an endpoint without
    `Http Settings` renders `[Not an HTTP endpoint]`. These are states a user acts on, so they are shown in the slot;
    the last one is also raised as validation on the association (above).
- **`Route Association` is a curved purple `6,4` line.** Curved marks a flow rather than a structural relationship,
  and `6,4` marks a dependency or invocation — a route invoking a downstream endpoint is both. The line takes the
  accent of its fixed end, which is the route. The dash and line-type vocabulary is defined once in the UI module's
  CONTEXT.
- **The tree icon is the same SVG as the card icon.** `resources/api-gateway-route.svg` is base64 encoded into the
  Element Settings `Icon`, so the glyph in the tree and the glyph on the card cannot drift apart.

## Invariants & Constraints
- The `.imodspec` is `ignored` in this application's output config, so the Software Factory never rewrites it.
  Its `<version>` (and the `.csproj` `<Version>`) are raised by hand to match `Module Settings` -> `Version`.
  `release-notes.md` is hand-maintained too, and also on the ignore list.
- `modelers/Api Gateway Settings.designer.settings` is generated output. It is produced from the Module Builder
  designer and must never be hand-edited; change the model and regenerate.
- **A long route clips; it does not widen the card.** A card's auto-width is driven by its title and its member rows,
  capped at roughly 420px. The verb-and-route slot does not participate in that calculation, so a long path is
  truncated. This was accepted deliberately: shortening a route to its tail (`…/{id}`) is ambiguous between two routes
  differing only in their prefix. The fix, if it ever bites, is to add the route's length to the width expression —
  not to abbreviate the route.
- **`getMethodAndRoute` throws on a non-route element.** It guards `specialization !== "Api Gateway Route"` by design,
  so a copy-paste of the header script onto another element type fails loudly instead of rendering an empty slot.
  Keep the guard. A non-HTTP *target* is different: that returns `NotHttp` (above) and must never throw, or the card
  fails to draw.
- **A `Draw Text` size `Width` function must return a number on every path — including the paths the matching `Text`
  function returns a label on.** The verb-and-route slot's `Width` was first authored by copying the `Text` function
  wholesale, which carried `return "[Disconnected]";` and `return "[Aggregate]";` across with it. A route with no
  `Route Association` then resolved its slot width to a non-numeric string and the client silently declined to create
  the visual at all: the route could not be dragged onto a diagram, and "Add to Diagram" accepted it without placing
  anything, with no error raised anywhere. A route *with* an association fell through to the numeric return and drew
  normally, which made the fault look like a property of the association — or of the add-to-diagram picker — rather
  than of the width expression. The two functions legitimately share the label logic, but they must diverge at the
  return: resolve the shown string once, then return its measured width. When a type will not go onto a diagram and
  nothing is logged, suspect a size function before suspecting the diagram.
- **An association visual script has no `theme`.** The client's association script context declares only `name`,
  `typeReference`, `association` and `getOtherEnd()`. Referencing `theme` is a load failure, not a fallback — so
  `Route Association`'s colour is a single literal (`#b260b8`, the midpoint of the purple accent pair) covering both
  themes. Element visual scripts _do_ have `theme` and use the dark/light pair.
- **`Anchor Segments` and `Hide Label` need Module Builder 3.21.1 or later**, which is why this module's
  `supportedClientVersions` floor is Intent Architect 5.1. An older client ignores anchor segments and falls back to
  edge midpoints — the behaviour that shipped before — so the degradation is graceful rather than broken.

## Module Interactions
- **`Intent.Modelers.Services` and `Intent.Modelers.Services.CQRS`** — the generated
  `RouteAssociationModelAssociationExtensions` add `UpstreamEndpoints()` to `OperationModel`, `CommandModel` and
  `QueryModel`, so a route can point at a Service operation, a Command or a Query. The CQRS dependency was undeclared
  until 1.1.0 even though the extensions had always compiled against it; a standalone install could therefore have
  left the module without it.
- **`Intent.Metadata.WebApi`** — supplies the `Http Settings` and `Http Service Settings` stereotypes the route label
  reads, both on the route itself and on the downstream endpoint and its service.
- **`Intent.Common.Types`** — supplies the types a `Body Field` can take.
- **`Intent.Metadata.Security` and `Intent.ApiGateway.Ocelot`** — read without a dependency, by stereotype definition
  id, for the Manage Gateway Routes tags (above).
- This module has no `docs/README.md`. That gap predates the 1.1.0 restyle and was left as-is rather than filled
  alongside it.
