# Context: Intent.Modelers.Services.CQRS

## Purpose
Adds Commands and Queries to the Services designer, with their element settings, interactions and the Services
package and folder extensions that create them. It is designer metadata only and generates no code. The modules
that implement Commands and Queries (`Intent.Application.MediatR`, `Intent.Application.Wolverine`) generate the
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

## Module Interactions
- **Intent.Application.MediatR** and **Intent.Application.Wolverine**: this module's `<interoperability>` updates them
  to 4.7.6 and 1.1.2 (written against `4.7.6-pre.0` and `1.1.2-pre.0`), the first versions that carry the warning.
  Each raises its dependency floor on this module to 6.0.9 in return. With both directions pinned, an application
  never runs both copies of the warning (a duplicate) or neither. A new module that implements Commands and Queries
  with a constructor should add the same Element Extension and an entry in this `<interoperability>` block.
