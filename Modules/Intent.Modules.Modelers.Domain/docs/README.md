# Intent.Modelers.Domain

The `Intent.Modelers.Domain` module provides the **Domain Designer**, a UML class diagram style designer for modeling entities, their attributes and operations, and the relationships between them.

Please see [the docs](https://docs.intentarchitect.com/articles/application-development/modelling/domain-designer/modeling-the-domain/modeling-the-domain.html) to learn about modeling the Domain.

## Reading a Domain diagram

Every element on a Domain diagram is drawn as the same card: an accent-coloured header carrying the type's icon, name and stereotype, with attributes and operations listed as rows beneath it. The accent colour tells you what kind of type you're looking at — blues and violets for types in your domain model (`Class`, `Value Object`), warm neutrals for plain data shapes (`Data Contract`, `Enum`), greens for behaviour (`Domain Service`, `Stored Procedure`), cyan for `Repository` and red-pink for `Domain Event`.

Two states are shown on the `Class` card itself:

- An **aggregate root** — a class with no parent association that owns exactly one of it — has a brighter, heavier glow around its edge.
- A class from a **referenced package** has a dashed outline and a dimmed name, so it reads as belonging to another package.

Lines take the colour of the card they point at. A solid line is a structural relationship or inheritance, a `6,4` dash is a dependency or invocation, and a `2,4` dash is event flow or an annotation. UML markers are unchanged: the hollow triangle still means generalization, and the filled and hollow diamonds still distinguish composition from aggregation, with multiplicity shown at both ends. An association into a Document Store package is still drawn `5,5` dashed.

## Associations and Generalizations on diagrams

Entity `Association` and `Generalization` lines are only drawn on Domain designer diagrams. Other designers that show Domain classes on their diagrams, such as the Services designer, don't draw them, so showing a Domain class's related elements there doesn't bring them in.

If a diagram in another designer already holds one of these lines, it's reported as a visual that failed to load. Select the error to remove it from the diagram.
