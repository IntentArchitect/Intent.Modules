### Version 1.0.0

- New Feature: An **Interface** element in the Domain, Services and User Interface designers, with attributes and operations, and an **Implements** association from Classes, Data Contracts, DTOs, Commands, Queries, Services, Messages, Eventing DTOs, Components and Contracts.
- New Feature: Implementers keep their own copies of the interface's members. Right-click an implementer and choose **Sync Members from Interfaces** to copy them or bring them up to date, including from an interface in another designer. A member that several of its interfaces declare is copied once. Nothing syncs automatically.
- New Feature: A **Default Implementation** stereotype for interface members whose body lives in the interface. Sync never copies such a member onto implementers, and the member shows a "default" tag on the diagram.
- New Feature: An Interface with the `C#` stereotype, which names an existing C# interface rather than one to generate, shows a "not generated" pill in its header.
