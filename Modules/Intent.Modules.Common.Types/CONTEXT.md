# Context: Intent.Common.Types

## Purpose
Provides common types supported by the majority of programming languages.

## Architectural Decisions
- **`Enum` is red, and this module owns the only global card for the type.** Red is the "type definition"
  family's hue and the colour an `Enum` wore in the tree for years. The accent pair itself is defined once,
  in `Modules/Intent.Modules.Modelers.Services/CONTEXT.md`; do not restate it here.
  - **This reverses an earlier decision in the same unpublished line of work, deliberately and twice
    confirmed.** The restyle first moved `Enum` from its legacy red to gold, and the 4.2.0 release note and
    several `CONTEXT.md` entries were written describing gold. Red was then reinstated — everywhere: this
    global, the Domain diagram-scoped override and the Services one. **If you find a note describing
    `Enum` as gold, it is stale wording from that interim step, not a competing decision.** Those were
    corrected rather than appended to, because none of it had shipped.
- **`Enum-Literal` has no card of its own; its rows inherit the Enum card's accent.** There is no separate
  `Element Visual Settings` for it, so a palette change reaches the literals through the Enum subtree. It
  *does* have its own `resources/enum-literal.svg` and its own embedded tree `Icon`, which are flat single
  colours taking the **midpoint** of the Enum accent pair rather than two gradient stops — so those two
  must be recoloured by hand whenever `Enum` moves.
- **Each designer family that overrides the Enum card needs its own copy of `enum.svg` and
  `enum-literal.svg`**, because a `Draw Svg Resource`'s `Resource Path` resolves against the declaring
  module. `Intent.Modelers.Domain` and `Intent.Modelers.Services` both carry copies. **Re-copy both files
  into both modules whenever this module redraws them**, or the card and the tree icon drift apart.
- **A consumer's `New Enum` menu icon is baked from THIS module at generation time, through its package
  reference — so recolouring the type here is not enough.** The icon is a copy taken when the consuming
  module is generated, and it freezes at whatever version of this module is installed there. After
  changing the Enum glyph: rebuild this module so its `.imod` is repackaged, let the consumer re-install
  it, then regenerate the consumer. Skipping that leaves a correct card beside a stale menu icon, and no
  text search of the generated output will show it — the stale glyph is inside a base64 payload. Nine such
  copies (across Domain, Services and Eventing) went stale this way during the band-per-role palette
  change and were only caught by decoding the payloads.

## Invariants & Constraints
- **The `.csproj` `<Version>` is NOT the module version, and the two are meant to differ.** `Module
  Settings` on the package carries two independent properties: `Version` (4.2.0-pre.0 — drives the
  `.imodspec`, the module version consumers install) and `NuGet Package Version` (4.1.1-pre.0 — drives
  the `.csproj`, the API library other modules compile against). They run on separate cadences, so
  `Intent.Modules.Common.Types.4.1.4.nupkg` being built from a module at 4.2.0-pre.0 is correct, not
  drift. **Do not "resync" them.** This reads exactly like the inconsistency the version-increment
  guidance warns about ("version consistent across manifest, project file and designer settings"), and
  was mistaken for it once; that guidance is about the module version's own copies, not this pair. Note
  the module-specific policy differs — `Intent.Metadata.ApiGateway` deliberately keeps both at the same
  value, so a mismatch in one module is not evidence of a bug in another. The Software Factory also only
  ever *raises* a package version, so a `NuGet Package Version` lower than what is on disk simply does
  not apply, which is why the disk value can be ahead of the model's.
- The Operation duplicate-signature logic in `Common Types Extensions.designer.settings` is a hand-pasted
  copy of the compiled block from `DesignerMacros/src/services-operation-validation/common`. Keep it in step
  with that source. See Intent.Modelers.Services' `CONTEXT.md` for the signature rules and the other copies.
