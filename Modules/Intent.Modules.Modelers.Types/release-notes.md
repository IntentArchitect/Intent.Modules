### Version 1.0.0

- New Feature: Added an `Interface` element, with attributes and operations, to the Domain, Services and User Interface designers, including an Eventing Package in the Services designer.
- New Feature: Added an `Implements` association from Classes, Data Contracts, DTOs, Commands, Queries, Services, Messages, Eventing DTOs, Components, Contracts and Interfaces to an `Interface`, including one modelled in another designer.
- New Feature: Added a `Sync Members from Interfaces` suggestion on implementers. It copies the interface's members, updates earlier copies and removes copies of dropped members. A member several interfaces declare is copied once. Nothing syncs automatically.
- New Feature: Added AI rules for the `Interface` element and the `Implements` association, so an AI agent models interfaces and copies their members onto implementers itself.
- New Feature: Added a `Default Implementation` stereotype for interface members whose body lives in the interface. Sync never copies such a member onto implementers, and the member shows a "default" tag on the diagram.
- New Feature: An `Interface` with the `C#` stereotype, which names a supplied C# interface instead of generating one, shows an "external" pill in its header.
- New Feature: Interfaces draw as hollow steel cards with a lollipop icon in each designer. Implementers show a lollipop on each copied member.
- New Feature: "Implement Interface" and "Extend Interface" have their own ball-and-socket menu icon, which the `implements` end in the tree also shows.
- New Feature: Installing this module updates any Domain, Services, Services CQRS, Eventing or User Interface modeler that is already installed to a version that supports interfaces. It never installs a modeler that isn't there.
