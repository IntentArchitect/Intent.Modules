# Add App Event (Publishes / Subscribes) to Intent.Modelers.UI and convert AE's IPC Events

## Context

ArchitectElectron's Front End designer has 343 **IPC Events** with about 1,300 **Publishes** / **Subscribes** links from 136 participants. They are the only generic concept the User Interface designer lacks. App-wide publish/subscribe exists in every stack: AngularJS `$broadcast`, RxJS Subjects, mitt / event buses, Redux actions, Prism EventAggregator, BroadcastChannel. It belongs in core, named **App Event** so it's distinct from a Component's **Event Emitter**, which is a parent-bound output.

**User decisions:**
- Name: **App Event** (`AppEventModel`).
- Payload: **optional Properties**, as on a Store (basic type, Enum, Contract or DTO).
- AE: **convert them**. Create all 343 events in the matching folders, recreate every link from the 134 matched participants, and drop the links from the 2 Processes.
- Process stays in the **Electron framework module**, which later implements the new trait on its own Process type.

Out of scope: Reads / Writes (Preferences), Rule / Evidence and Activity Entry. Modelers.UI stays at **2.0.0-pre.0**; that version is in flight, so there's no bump.

```mermaid
flowchart LR
  classDef core fill:#1f7a4d,stroke:#34d399,color:#fff
  classDef added fill:#5b21b6,stroke:#a78bfa,color:#fff
  classDef fw fill:#8a6d1f,stroke:#fbbf24,color:#fff
  P["Layout / Page / Dialog / Component<br/>Store / UI Service / Utility / Behaviour<br/>[Event Participant]"]:::core
  PR["Process (Electron module)<br/>implements [Event Participant]"]:::fw
  E[App Event<br/>Properties = payload]:::added
  P -- Publishes --> E
  P -- Subscribes --> E
  PR -. Publishes / Subscribes .-> E
```

## Model changes (Modelers.UI Module Builder, "User Interface Core Types")

The patterns are copied from existing elements: **Uses** (association), **Store** (Property children and a card listing them) and **Behaviour** (stereotypes, menu, icon).

1. **Trait `[Event Participant]`**: grants being a source of Publishes and Subscribes.
   - Implement it on Layout, Page, Dialog, Component, Store, UI Service, Utility and Behaviour.
   - Proxy and Proxy Operation don't implement it.
2. **Element Settings "App Event"**:
   - Its own icon, with Type Reference Settings off and AI Settings.
   - Child: **Property**, the existing type, through a creation option as Store does it. Properties are the payload.
   - Does **not** implement `[Implementable]`: events are usually names in a shared constants file, not their own files.
   - Diagram visual: a card listing its Properties, like Store, with a distinct header colour.
   - Names unique within the parent.
3. **Association Settings "Publishes"** and **"Subscribes"**, both modelled on Uses:
   - Source end: targets `[Event Participant]`. It's hidden and named `PublishedBy` / `SubscribedBy`.
   - Target end: targets App Event.
     - Display: `[publishes] <Event>` / `[subscribes] <Event>`.
     - Name function: `Publishes${…}` / `SubscribesTo${…}`.
   - Both carry AI Settings.
   - Visual: a curved line in one event colour (a literal hex, no `theme`; see CONTEXT).
     - Publishes: solid, with the arrow at the event.
     - Subscribes: dashed, with the arrow at the subscriber.
4. **Menus:**
   - "New App Event" on the package **and** Folder menus. This keeps the invariant that the package menu offers the same element types as the Folder menu.
   - "Publishes" and "Subscribes" Association Creation Options on each participant type's `[context menu]`, next to Uses.
5. **AI rules:**
   - On App Event and the two associations, plus the designer-level rules: an App Event is an app-wide message any element publishes or subscribes to. It isn't an Event Emitter, which is an output a parent binds to.
   - The payload is optional Properties.
   - Comment each event with when it's raised.

The generated API, produced by regeneration only, adds `AppEventModel`, `PublishesModel`, `SubscribesModel` and `IEventParticipantModel`, plus package and folder accessors. Nothing is hand-written.

## Steps

1. Apply the model changes with `run_designer_script`, after `get_designer_rules` and the configuring-designers / scripting-the-module-builder resources. Then check `getDesignerValidationErrors()`.
2. Run the Software Factory on the Modelers.UI module app and inspect the diff: the `.designer.settings` entries and the new Api files. Then `dotnet build --no-incremental` in `Modules/Intent.Modules.Modelers.UI`, which must exit 0.
3. Reinstall Intent.Modelers.UI 2.0.0-pre.0 in AE (one module, forceReinstall). Check that AE's Regions haven't regained an orphaned Arrangement, and remove it if they have.
4. **AE conversion:**
   - **Export** with a query on the Front End designer: for each IPC Event, its name, folder path relative to "Front End", comment, and publisher / subscriber names with their types.
   - **Import** with a script on the User Interface designer, one batch per folder (Events 271, Agent 41, AI 31):
     - Under `Electron Client/Services/Ipc`, create the `Events`, `Events/Agent` and `Events/AI` folders if they're missing.
     - Create each App Event with its comment.
     - For each participant that isn't a Process, find the unique UI element with that name among the participant types and create the Publishes / Subscribes link.
     - Skip Process links and report how many were skipped.
     - Report any name that doesn't resolve, and fail the batch rather than guess.
   - Save, then check the counts: 343 App Events, and Publishes / Subscribes counts equal to the Front End's counts minus the Process links. Also check there are no validation errors.
5. **Docs** (native Edit for `.md`):
   - `release-notes.md` (2.0.0): "New: App Event, an app-wide message with an optional payload, with Publishes and Subscribes associations from any `[Event Participant]`."
   - `docs/README.md`:
     - an App Event row in the element table;
     - Publishes and Subscribes rows in the associations table;
     - an `[Event Participant]` row in the traits table;
     - a line separating it from Event Emitter.
   - `CONTEXT.md`:
     - Add App Event to the generic-concepts list.
     - Add a decision entry covering:
       - why it's core (AE's IPC Events; every stack has a bus);
       - the name (not "Event" or "Message", to avoid confusion with Event Emitter and backend messages);
       - one trait for both associations;
       - not `[Implementable]`;
       - Process left to the Electron module;
       - Reads / Writes deferred.

## Critical files

- Module Builder model of Intent.Modelers.UI, edited through the designer tools only. The generated `modelers/*.designer.settings` is read only to verify it.
- `Modules/Intent.Modules.Modelers.UI/Api/` (regenerated: `AppEventModel.cs`, `PublishesModel.cs`, `SubscribesModel.cs`, `IEventParticipantModel.cs`, package / folder model updates).
- `Modules/Intent.Modules.Modelers.UI/release-notes.md`, `docs/README.md`, `CONTEXT.md`.
- AE application models, edited through the designer tools only.

## Verification

- No validation errors in the Modelers.UI Module Builder or in AE's User Interface designer.
- Build exits 0, and the regenerated Api contains the four new types.
- In AE:
  - "New App Event" is offered on the package and a Folder.
  - Publishes and Subscribes are offered on a Page, Store, UI Service and Behaviour, and not on a Proxy.
  - A Property can be added to an App Event.
- Counts match the export: 343 events, with the expected link counts and Process links skipped.
- A diagram showing a Page, a UI Service and an App Event renders both line styles and the event card. Screenshot it for review.
- `git status`: changes only under `Modules/Intent.Modules.Modelers.UI` and AE's model files.
