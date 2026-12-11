# Context: Intent.Modelers.Services.CQRS

## Purpose
Adds Commands and Queries to the Services designer, with their element settings, interactions and the Services
package and folder extensions that create them. It is designer metadata only and generates no code. The modules
that implement Commands and Queries (`Intent.Application.MediatR`, `Intent.Application.Mediator`, `Intent.Application.Wolverine`) generate the
code.

## Architectural Decisions
- **No implementation-specific validation on Command or Query.** The "default value order" warning (a property
  without a default value after one with a default value) was the whole Validate Function of both element settings
  until 6.0.8. It moved to `Intent.Application.MediatR` and `Intent.Application.Wolverine` as Element Extensions,
  because their constructor templates drop out-of-order defaults. In a Services-only application, or one whose
  dispatch generates no constructor, the warning was noise. Rejected: keeping it here behind a check for those
  modules. That would put knowledge of the implementing modules into the designer module, and a new implementing
  module would need a change here. Don't add a Validate Function back to Command or Query for a rule that only one
  implementation's output needs.

- **`Command` and `Query`'s card visual carries the Services designer's own left-stripe identity, not
  just their violet/indigo accent.** The header band was repurposed into a 6px accent-filled stripe
  running the full height of the left edge, traced along the card's own corner arcs so it reaches top
  and bottom without poking past them (it was briefly a plain rectangle held 6px clear of the corners,
  which read as stopping short), the header divider recoloured to a flat neutral grey, and the radial
  glow wash hidden. Title and the
  verb/route `«Type»` line are unchanged. The reasoning for the stripe (vs. Domain's solid band, vs.
  Eventing's pill) lives in `Intent.Modelers.Services`'s `CONTEXT.md` — copy from `Service`/`DTO` there,
  not from this file.

- **Command and Query return types target the `[Data Transfer Type]` trait** (6.1.0), owned by Intent.Common and
  implemented by Domain `Data Contract`. Their properties are Services `DTO-Field`s and get the same trait from
  Intent.Modelers.Services. The trait is referenced by id only in designer settings, so, as Services records for
  `[Service Argument]`, the `Intent.Common` dependency stays where it was: with an older Intent.Common nothing
  implements the trait and nothing extra is offered.
- **Data Contract returns and properties are for brownfield modelling only** (user decision 2026-12-01). The
  `AI Settings` rules on `Command` and `Query` end with a line telling a modelling agent to use a Domain Data Contract
  as the return or a property type only when the existing code already does, and to return a DTO otherwise. The
  reasoning and the matching rules on the other elements are in Intent.Modelers.Services' `CONTEXT.md`; keep the
  wording in step.

- **Commands and Queries can be generic, and a closed use is modelled as inheritance** (6.1.0, developer decisions
  2026-12-02/03). Command and Query allow generic types, as DTO and Operation do (`IdentifiedCommand<T, R>`).
  - A closed use is a non-generic Command (or Query) that inherits a generic one of the same kind with type arguments:
    `ShipOrderIdentifiedCommand` inherits `IdentifiedCommand<ShipOrderCommand, bool>`.
  - This module adds no association type. A `Generalization Extension` extends `Intent.Modelers.Services`'
    `Generalization` (DTO to DTO until now) so that Command and Query are allowed at both ends. A "New Inheritance"
    option on each creates it.
  - "New Inheritance" must have its own menu section straight after Add Property, as on a DTO (developer decision
    2026-12-03). On a DTO it has group 1 to itself. On a Command or Query, group 1 also holds the interactions
    (Domain and Event Interactions). So the option is in group 1, where the element's own options come before
    other modules' extension options, and its Bottom Divider separates it from the interactions.
    - Menu groups are whole numbers. The Module Builder writes only groups above 0
      (`ContextMenuOption.ShouldSerializeMenuGroup`), so negative groups for Add Property and New Inheritance are
      silently dropped.
    - Rejected: group 3. The option was alone there, but below the Expose and Secure options.
    - Rejected: moving the interaction, Expose, Secure, Paginate and Convert to PATCH options down a group. That
      changes six modules across both repositories, and an application with only some of them updated would show
      the groups mixed.
  - The platform stores the type arguments on the target end. This was proven on DTOs before building:
    `OrderEnvelope : Envelope<OrderSummaryDto>` generated unchanged through `ParentDtoTypeReference`.
  - Rejected for declaring closed uses: a stereotype listing type-argument tuples, and generic arguments on a Perform
    Invocation. Neither yields an element that hosts and interactions can resolve by name. Neither gives Mediator the
    non-generic message subclass it needs to route a closed use.
- **The Command and Query Validate Function checks only the inheritance rules that hold for every stack** (developer
  decision 2026-12-08, revising 2026-12-03): one base; of the same kind; every one of the base's generic types given
  a type argument; and a return type equal to the base's with the arguments substituted (`R` becomes `bool`), which
  the modeller sets and the validation names.
  - What today's implementations can't generate is theirs to report, following "No implementation-specific
    validation" above: a base with no generic types (plain inheritance), generic types of the inheriting request's
    own (a partial close), and chains. Each is valid C#, Java and TypeScript; they're blocked only because hosts,
    interactions and validators don't understand inherited fields yet, and the templates only read the direct base.
    `Intent.Application.MediatR`, `Intent.Application.Mediator` and `Intent.Application.Wolverine` each report them
    as warnings, naming themselves, from their Command and Query Element Extensions. An extension's Validate
    Function runs as well as this one.
  - Before 2026-12-08 all seven rules lived here as errors, recorded as "model semantics every implementation
    shares". Three of them were current-implementation limits, not model semantics.
- **A `Perform Invocation` association extension lists Command and Query as target types** (2026-12-08). They already
  qualify through the `[Invokable]` trait, and the designer accepts them. But the scripting API's
  `typeReference.setType(...)` checks only the explicitly listed types, not traits, so it rejected
  `setType({ name: "IdentifiedCommand", genericArgs: [...] })` on an invocation, and scripts and AI couldn't set the
  type arguments an invocation of a generic request needs. Listing them explicitly is the same pattern as the
  Comment Association and Generalization extensions here. It is redundant with the trait, so it can go once the client
  resolves traits in that check (reported). Verified: in GenericCqrs.Fresh and `Tests/TestMediator.Publisher`, a script
  set `IdentifiedCommand<…, bool>` on an invocation, and the arguments read back.
  - The element API that `lookup(id)` returns in a Validate Function names an association end by its association's
    type (`Generalization`), and tells the ends apart with `isTargetEnd()`. The DTO Display Text Function's
    `"Generalization Target End"` check comes from a different API surface. The filter (`isBaseEnd`) accepts both.
- **Allow Abstract on Command and Query** (6.1.0). An abstract generic request means only its closed uses can be
  constructed and sent. It's optional, because brownfield code such as eShop sends the closed generic itself
  (`new IdentifiedCommand<CreateOrderCommand, bool>(…)`).
- **Neither Command nor Query reads its own type reference to a generic parameter through `.Element`.** Intent can't
  load an element's type reference to its own generic parameter (`IdentifiedCommand<T, R> : R`): reading it throws
  "Failed to find type-reference element". So the implementing modules resolve it through `TypeReference.ElementId`.
  The details are in `Intent.Application.MediatR`'s `CONTEXT.md`. This was reported to the user for the Intent support
  team.
- **`Command` and `Query` cards show `: IFirst +N` after the name** (6.1.0, user choice "option b" 2026-12-11,
  interface-modeling work item). This follows the same pattern as Intent.Modelers.Domain, and its `CONTEXT.md` has
  the reasoning. The cards draw no member rows, so there is no row lollipop. The suffix is positioned after the Title
  text, which includes `getGenericTypesDisplay()`, so a generic Command's `<T>` is measured too.

## Module Interactions
- **Intent.Application.MediatR** and **Intent.Application.Wolverine**: this module's `<interoperability>` updates them
  to 4.7.6 and 1.1.2 (written against `4.7.6-pre.0` and `1.1.2-pre.0`), the first versions that carry the warning.
  Each raises its dependency floor on this module to 6.0.9 in return. With both directions pinned, an application
  never runs both copies of the warning (a duplicate) or neither. A new module that implements Commands and Queries
  with a constructor should add the same Element Extension and an entry in this `<interoperability>` block.
