### Version 2.1.0

- Improvement: `Integration Event Handler`'s card keeps its rounded corners but drops the shared header band for a neutral header and a 6px accent stripe running the full height of the left edge, matching the Services designer's own distinct identity. See `Intent.Modelers.Services`'s release notes for the reasoning.
- Improvement: `Integration Command` and `Message` now draw their full Eventing cards on an Event Interactions diagram. They were previously overridden with a bare icon and caption that hid the card the Eventing designer already defines.
- Improvement: `Integration Event Handler` is drawn as a card for the first time — violet, with its subscribed events and commands as rows. Violet is the "reacts to an event" family it shares with `Domain Event Handler`, which takes a neighbouring violet: the two are now told apart by hue as well as by shape, where previously they shared one sea green and only their glyphs differed.
- Improvement: The four integration association lines are now curved `2,4` lines, each taking the colour of the card it lands on: orange for `Publish Integration Event` and `Subscribe Integration Event`, following `Message`, and green for `Send Integration Command` and `Subscribe Integration Command`, following `Integration Command`. An event and a command are still told apart by colour.
- Improvement: Minimum supported Intent Architect version raised to 5.1, as required by Module Builder 3.21.1.

### Version 2.0.8

- Improvement: Added AI guidance to `Subscribe Integration Event`/`Subscribe Integration Command` (chain domain interactions from the association's Target End, not the handler) and to `Publish Integration Event`/`Send Integration Command` (skip mapping unless explicitly requested; `// IntentIgnore` + hand-write otherwise; avoid `mapExpression` for strings).

### Version 2.0.7

- Improvement: Create CRUD operations from Integration Event Handlers.

### Version 2.0.6

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.

### Version 2.0.5

- Fixed: Updated `Intent.Persistence.SDK` to latest version to resolve compatibility issues.

### Version 2.0.4

- Fixed: Compiled migration against latest version of Persistence SDK.
- Fixed: `Integration Event Handlers` cannot map to indicate the "invoking" of Commands.
- Fixed: Mapping from Service Operation Parameter can now be bound to the Integration Messages/Commands.

### Version 2.0.3

- Improvement: Added syntax highlighting to all Publish and Subscribe Processing Actions and their visuals.

### Version 2.0.2

- Improvement: Subscriptions and Publishes are now colored with a yellow line to indicate that they are pushing the messages externally.
- Fixed: `Create Event Handler` suggestions isVisible calculation updated to be more accurate as to when it shows.

### Version 2.0.1

- Fixed: Resolved issue where operation results could not be mapped to Imtegration Commands or Events.
- Fixed: The context menu options `Publish Integration Event` and `Send Integration Command` were missing from Service Operations.

### Version 2.0.0

- Improvement: Added `[Processing Handler]` trait to Event Handlers.

### Version 1.2.1

- Improvement: `ApiMetadataManagerCustomExtensions` been updated to have method overloads accepting `Application Id` parameters.
- Fixed: `GetExplicitlySentIntegrationCommandModels` and `GetExplicitlyPublishedMessageModels` implementations have been fixed.

### Version 1.2.0

- Improvement: Added `Suggestion` (4.4.x feature) for `Message` and `Integration Command` to auto-create an `Integration Event Handler`.

### Version 1.1.3

- Improvement: Updated references

### Version 1.1.2

- Improvement: Improved Event and Integration Command mappings for supporting Collections.
 
### Version 1.1.1

- Improvement: Added Stereotype visuals for `Message` and `Integration Command`.
- Fixed: Scripting issue which would under certain circumstances rename Integration Handlers.

### Version 1.1.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.
- Improvement: Added extension methods for getting messages, message DTOs and message Enums based on being used in an association of any type the services designer.

### Version 1.0.4

- Fixed: The `GetExplicitlyPublishedMessageModels` and `GetExplicitlySubscribedToMessageModels` extension methods had their implementations swapped between each other.

### Version 1.0.3

- Improvement: Added mapping scenario for a call operation to map in the services designer

### Version 1.0.2

- New Feature: Ability to model Integration Commands in Application Services.

### Version 1.0.0

- New Feature: Services modeler extensions for describing interactions between an application's services and integration events.
