# Context: Intent.Modelers.UI.Core

## Purpose
Extends the User Interface designer with a concrete component library: the controls a screen is built
from (Button, Text Input, Select, Table, Form, Card, Dialog parts, Navigation Menu and the rest), the
Component View trees that hold them, and the mappings that bind a control to data. Intent.Modelers.UI
describes a UI's intention and structure; this module describes how one particular family of UI is
built out of controls.

## Architectural Decisions

- **It re-declared 1.x types at their original ids, deliberately.** When 2.0.0 reduced
  Intent.Modelers.UI to generic concepts, the types it dropped were re-declared here using the **same
  ids they had in 1.x** rather than new ones. That is what let existing models keep loading: an
  element's `typeId` and a mapping's `mappingTypeId` are what persisted models bind to, so a new id
  would have orphaned every control, view and mapping in every consumer. The same reasoning governs
  any future move of a type between these two modules — carry the id, or break the models.

- **Three of those re-declarations were later moved back into Intent.Modelers.UI.** Parameter, Return
  and Invocation, the three mappings Invocation depends on (Invocation Mapping, Call Service Mapping,
  Call Service Response Mapping) and the four Mappable Elements Packages they walk now live in the
  core module. The reason was `Intent.Blazor`: it cannot reference this module, because D6 uses "UI.Core
  is installed" as its component-library marker (`TemplateHelper.ShipsAppCss`), so an operation's
  return type, parameters and invocations were unreachable to it. A method signature is a concept every
  UI stack has, so it belongs in the core designer. The full reasoning is in
  `Intent.Modules.Modelers.UI/CONTEXT.md`.

- **What stayed here is what binds *controls*.** View Binding, Open Dialog Mapping and Navigation
  Mapping bind control trees and are genuinely library-specific, so they remain. This module still
  contributes control-specific mappables to the relocated trees through its own **Mappable Elements
  Package Extensions**, which is why the dependency keeps pointing inwards: UI.Core depends on
  Intent.Modelers.UI, never the reverse. An extension referencing a package the core module declares is
  the supported pattern for this, and needs no change when a package moves.

- **`Component Operation Extension` is gone; the association extension on Call Service Operation Action
  is not.** The element extension existed only to contribute Parameter, Return and Invocation plus a
  Type Reference Extension Settings, all of which moved, and it had no consumers. The *association*
  extension is a separate element that still carries real settings on both ends (Allow Navigable,
  Nullable, Collection), so it stays — but its Map Invocation, Map Response and Re-map Service Call
  options were removed, because Intent.Modelers.UI now supplies them on the association's own target
  end. Leaving both would have produced duplicate context-menu entries.

- **`Secured` is declared only by Intent.Modelers.UI.** This module used to carry its own copy at the
  same definition id, targeting Component and nine controls by type, while the core copy targets every
  `[UI Element]` through a filter. With both modules installed, two modules defined one stereotype
  differently, and which won depended on load order. If this module's copy won, Pages, Dialogs and
  Layouts could not be secured, and those are what Intent.Blazor and Intent.Blazor.Authentication rely on.
  The copy was deleted. Persisted stereotypes reference the id, so nothing on a Component or Page
  changed. The cost is that the controls (Button, Link, Menu Item, Select and the rest) no longer offer
  Secured. That was accepted because no 3.x generator renders Secured on a control, and no model in
  ProductApp or the Intent.Modules.NET test apps applies it to one: all 61 uses are on a Component or
  Page. If a control-level gate is wanted again, add this module's trait (or the controls) to the core
  stereotype's filter. Don't re-declare it here.

- **`Common UI Script` (`ui-common-api.js`) moved out with them.** Re-map Service Call depends on it,
  and everything the script touches — Component Operations, Parameters, Properties, Contracts and the
  two Call Service mappings — is now core. Nothing in it was control- or library-specific.

- **Supported client range is `[5.1.0-a, 6.0.0-a)`, the same as Intent.Modelers.UI 2.0's (2026-11-30).**
  This module is installed alongside Modelers.UI 2.0 and can't be used without it, so it takes the same
  floor. The reasoning is in Modelers.UI's CONTEXT.md, "Supported client range".

## Known Issues and Gotchas

- **Its Parameter wiring was wrong for the whole of 2.0.0's development.** `Component Operation
  Extension` pointed Add Parameter, and `ComponentOperationExtensionModel.Parameters`, at the
  **Services** designer's Parameter (`00208d20…`), while real models held **Common Types** Parameters
  (`c26d8d0a…`). The accessor therefore returned an empty list for every existing model, and Add
  Parameter created a type unlike the ones already on the operation. Fixed by the move: the core
  module's Add Parameter uses `c26d8d0a…`, which Proxy Operation and Event Emitter already used.
  Worth remembering as the shape of the bug — a re-declared type whose id looks plausible but is a
  different designer's.

## Cross-Module Relationships

- **Intent.Modelers.UI** — the designer this module extends, and an `.imodspec` dependency. Every
  element type here extends or composes with a core type, and the mappable trees here are extensions of
  packages the core module declares. The `.csproj` compiles against the Modelers.UI project through a
  ProjectReference, not its NuGet package (2026-11-30), so the two modules build together from one
  checkout without a matching Modelers.UI package being published first. Rejected: the
  `Intent.Modules.Modelers.UI` 2.0.0-pre.0 package reference, which resolved only from a local feed, so
  the build failed anywhere that feed wasn't set up.
- **Intent.Modelers.Services** — referenced for backend Commands, Queries and operations that control
  mappings and Call Service Targets resolve against. Re-check whether this is still needed now that
  `ComponentOperationExtensionModel` is gone: it was the main consumer of the Services `Api` namespace.
- **Intent.Blazor / Blazor.Components.MudBlazor** — consumers that render these controls. They detect
  this module rather than referencing it, which is the D6 constraint described above.
