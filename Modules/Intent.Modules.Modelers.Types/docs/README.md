# Intent.Modelers.Types

This module adds modelling types that several designers share, starting with the **Interface** element and its **Implements** association. It generates no code itself: it adds these types to the Domain, Services and User Interface designers, so you can model a contract once and have several elements implement it.

## What This Module Adds

- **Interface** element: a named contract with members, available in the Domain, Services and User Interface designers.
- **Implements** association: draw it from an implementer to an Interface. Implementers can be:
  - a Class or Data Contract (Domain);
  - a DTO, Command, Query or Service (Services);
  - a Message or Eventing DTO (an Eventing Package in the Services designer);
  - a Component or Contract (User Interface);
  - another Interface, to extend it.
- **Sync Members from Interfaces** context-menu option on implementers.

## Modelling an Interface

Create an Interface from the package or folder context menu. What you can add to it depends on the designer:

| Designer | Members |
| --- | --- |
| Domain | Attributes, Operations |
| Services | Fields, Operations |
| User Interface | Properties, Operations |

Use **Extend Interface** to make one interface inherit another.

### Implementing an Interface

Draw an **Implements** association from the implementing element to the Interface, then right-click the implementer and choose **Sync Members from Interfaces**. That copies the interface's members onto the implementer. Nothing is copied automatically: drawing the association, or editing the Interface later, leaves the implementer as it is until you run the option again.

- Run it again whenever the Interface changes. It updates the copies it made earlier, adds new members, and removes copies of members the Interface no longer has. It works the same when the Interface is in another designer, such as a User Interface Contract implementing a Services interface.
- A member's stereotypes are copied only onto a member of the same kind. For example, a DTO Field's validation stereotype is copied onto a DTO's Field, but not onto a Message's Property, which can't hold it.
- On a User Interface Contract or a Message, Attributes, Fields and Properties all become Properties, and on an Eventing DTO they become Fields. Operations are not copied onto these, because they hold properties only.
- A member the implementer already had, with the same name and type, is kept and linked to the interface member rather than duplicated.

> [!TIP]
> With Intent.Types.Net installed, an implementer that is out of step with its interfaces shows a designer warning telling you to run **Sync Members from Interfaces**.

The copied members carry metadata that links them back to the interface member they came from. Code-generation modules use it to tell interface members from the implementer's own.

> [!NOTE]
> An interface from another designer can be referenced and implemented too. For example, a Services DTO can implement a Domain interface.

## Diagram Appearance

An Interface draws as a hollow steel card with an italic name, an «interface» label and a lollipop icon, so it reads as abstract in every designer. The card's outline follows the designer the interface belongs to:

- a left rail in Domain;
- a header stripe in Services;
- a glow outline in User Interface.

An interface shown on another designer's diagram keeps the look of the designer it belongs to.

## Related Modules

### [Intent.Modelers.Domain](https://docs.intentarchitect.com/modules-common/intent-modelers-domain/intent-modelers-domain)

Provides the Domain designer, where Classes and Data Contracts can implement an Interface.

### Intent.Modelers.Services and Intent.Modelers.Services.CQRS

Provide the Services designer, where DTOs, Services, Commands and Queries can implement an Interface.

### Intent.Modelers.Eventing

Adds the Eventing Package to the Services designer, where Messages and Eventing DTOs can implement an Interface.

### [Intent.Modelers.UI](https://docs.intentarchitect.com/modules-common/intent-modelers-ui/intent-modelers-ui)

Provides the User Interface designer, where Components and Contracts can implement an Interface.

### Intent.Types.Net

Generates C# interfaces from the Interface element, adds `: IFoo` to implementing classes and records, and validates implementers in the designer.
