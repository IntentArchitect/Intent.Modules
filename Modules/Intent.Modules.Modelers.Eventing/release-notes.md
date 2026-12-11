### Version 6.2.0

- Improvement: Updated the element visuals for `Message`, `Integration Command` and `Eventing DTO` to a new card style, each with its own colour and a tree icon that matches its card.
- Improvement: `Message` and `Eventing DTO` cards show which members come from an interface (with `Intent.Modelers.Types` installed). Each property copied from an interface has a small lollipop icon at the right of its row, shown once even when several interfaces declare it. The card's name is followed by the first interface it implements, such as `: INamed`, with `+N` when it implements more. Where `Intent.Modelers.Services.EventInteractions` draws `Message` as an icon in the Services designer, that drawing is unchanged.
- Improvement: Requires Intent Architect 5.1 or later, and now declares its dependency on `Intent.Modelers.Services`.
- New Feature: Integration event and command properties, and Eventing DTO fields, can now be typed with any element with the `Data Transfer Type` trait (e.g. a Domain `Data Contract`). With `Intent.Eventing.Contracts`, a subscribing application generates its own copy of the Data Contract, as it already does for the enums a message uses. This is meant for modelling existing systems whose messages already carry a Domain type; for new designs, use an Eventing DTO so the message owns its contract. The AI modelling rules on these elements say the same.

### Version 6.1.0

- New Feature: Link an application's own copy of another application's integration event or command to the message it copies, with **Link To Published Integration Event** / **Link To Sent Integration Command**. These associations move here from Intent.Services.Guardrails.Contracts with their ids unchanged, so existing links keep working; installing this version updates Intent.Services.Guardrails.Contracts to 1.1.1 where it is installed.

### Version 6.0.6

- Fixed: Removed the obsolete Eventing Package on-load script, which marked every Services designer package as changed when it loaded.

### Version 6.0.5

- Improvement: Added AI Context (`Rules`) to the eventing designer settings, `Message`, `Integration Command`, and `Eventing Package` types, guiding AI modeling agents on ownership, cross-application saving, and to wire only the minimum for validation (`// IntentIgnore` + hand-write the rest) unless the user explicitly asks for full field mapping.

### Version 6.0.4

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.

### Version 6.0.3

- Improvement: Updated module documentation to use centralized documentation site.

### Version 6.0.2

- Improvement: Updated documentation and help topics

### Version 6.0.1

- Improvement: Improved the Eventing Designer Migration.

### Version 6.0.0

> ⚠️ WARNING
>
> This version removes the Eventing Designer and any integration message modeling will now need to be performed in the Services Designer.
>
> Any existing messages in the Eventing Designer can simply be used as is in the Services Designer, but existing subscriptions will need to be re-modeled by creating subscription associations from the messages to Integration Event Handlers.
>
> For more information refer to the [migration documentation](https://docs.intentarchitect.com/articles/application-development/modelling/services-designer/message-based-integration-modeling/message-based-integration-modeling.html#migrating-from-the-eventing-designer) or otherwise reach out to [Intent Architect Support](https://github.com/IntentArchitect/Support).

- Removes the `Eventing` designer from the application. All eventing related design work must now happen in the `Services` designer.
- Improvement: Added help documentation.

### Version 5.1.1

- Improvement: Updated module icon

### Version 5.1.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 5.0.3

- Improvement: `${application.name}.Eventing.Messages` package will now be created in the Services designer.

### Version 5.0.2

- Improvement: Added support for `Integration Command`s.

### Version 4.0.4

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 4.0.3

- Fixed: Updated package names from `Eventing.${application.name}` and `Eventing.${application.name}.Messages` to `${application.name}.Eventing` and `${application.name}.Eventing.Messages`.

### Version 4.0.2

- It is now possible to define and use DTOs.
- Utility methods for module authors to retrieve all used `EnumModel`s, `DTO`s or `Message`s.

### Version 4.0.1

- Fixed: Creating a new package will no longer create a new Application element. Only the first package will have an Application element.

### Version 4.0.0

- New: Designer rebuilt so that it now works off of a Diagram. Application is also now part of diagram and publish/subscribe metaphors are now associations.

### Version 3.3.3

- Eventing designer supports Messages, Publishers and Subscribers with this release.