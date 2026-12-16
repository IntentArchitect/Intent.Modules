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
- **Sync Members from Interfaces** suggestion on implementers.
- AI rules that tell an AI agent how to model an Interface, draw Implements and copy the members onto implementers itself.

## Modelling an Interface

Create an Interface from the package or folder context menu. What you can add to it depends on the designer:

| Designer | Members |
| --- | --- |
| Domain | Attributes, Operations |
| Services, including an Eventing Package | Fields, Operations |
| User Interface | Properties, Operations |

Use **Extend Interface** to make one interface inherit another.

### Implementing an Interface

Draw an **Implements** association from the implementing element to the Interface, then run the **Sync Members from Interfaces** suggestion on the implementer: click the lightbulb that shows when you hover over it on the diagram or in the model tree, or right-click it in the model tree. That copies the interface's members onto the implementer. Nothing is copied automatically: drawing the association, or editing the Interface later, leaves the implementer as it is until you run the suggestion again.

The suggestion shows on an element that implements an Interface, or that still holds copies of interface members. It is an optional tool for you: an AI agent doesn't use it, and copies the members itself, tagged with the same metadata the suggestion writes (see below).

- Run it again whenever the Interface changes. It updates the copies it made earlier, adds new members, and removes copies of members the Interface no longer has. It works the same when the Interface is in another designer, such as a User Interface Contract implementing a Services interface.
- A member's stereotypes are copied only onto a member of the same kind. For example, a DTO Field's validation stereotype is copied onto a DTO's Field, but not onto a Message's Property, which can't hold it.
- On a User Interface Contract or a Message, Attributes, Fields and Properties all become Properties, and on an Eventing DTO they become Fields. Operations are not copied onto these, because they hold properties only.
- A member the implementer already had, with the same name and type, is kept and linked to the interface member rather than duplicated.
- A member that several implemented interfaces declare, such as a `Name` on both `INamed` and `IHasTenant`, is copied once. If the interfaces declare it with different types, the copy follows the first interface and the clash is left for you to resolve.

> [!TIP]
> With Intent.Types.Net installed, an implementer that is out of step with its interfaces shows a designer warning telling you to run **Sync Members from Interfaces**.

### Members with a default implementation

Apply the **Default Implementation** stereotype to an interface member whose body belongs to the interface itself, such as a C# default interface member. **Sync Members from Interfaces** never copies it onto implementers, and removes a copy made before the member was marked. On the diagram the member shows a "default" tag at the right of its row.

The stereotype is language-neutral. What it generates depends on the code-generation module: Intent.Types.Net, for example, gives the member a body in the C# interface.

The copied members carry metadata that links them back to the interface member they came from. Code-generation modules use it to tell interface members from the implementer's own.

> [!NOTE]
> An interface from another designer can be referenced and implemented too. For example, a Services DTO can implement a Domain interface.

## Diagram Appearance

An Interface draws as a hollow steel card with an italic name, an «interface» label and a lollipop icon, so it reads as abstract in every designer. The card's outline follows the designer the interface belongs to:

- a left rail in Domain;
- a header stripe in Services;
- a glow outline in User Interface.

An interface shown on another designer's diagram keeps the look of the designer it belongs to, with a dashed outline.

An interface with the `C#` stereotype (apply it with **Use Existing C# Interface** when Intent.Types.Net is installed) represents a C# interface supplied by the application or a referenced assembly. Intent.Types.Net does not generate the interface, and its header shows an "external" pill.

The elements that implement an interface show it too:

- The card's name is followed by the first interface it implements, such as `Customer : IAuditable`. When it implements more than one, `+N` gives the count of the others, such as `: IAuditable +3`. The suffix is hidden when the card is too narrow for it.
- Each member copied from an interface has a small steel lollipop at the right of its row. A member that several interfaces declare is copied once, so its row has one icon.

This appears on Domain `Class` and `Data Contract`, Services `DTO` and `Service`, `Command` and `Query` (suffix only, as their cards list no members), Eventing `Message` and `Eventing DTO`, and User Interface `Component` and `Contract` cards. It needs the versions of those designer modules that ship alongside this one.

## Related Modules

This module has no hard dependency on the designer modules below. When you install it, it updates any of them that are already installed to a version that supports interfaces, and it never installs one that isn't there.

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
