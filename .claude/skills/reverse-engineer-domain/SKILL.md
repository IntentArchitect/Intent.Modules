---
description: Model, redo or revise an application's Domain designer from its existing code, without changing a line of code. The Domain is the domain and its persistence, whatever the technology - entities, value objects, enums, data contracts (stored-procedure result rows, projections), repositories and every other data-access type (EF Core, Dapper, stored-procedure proxies, an EF6 context's function imports, raw SQL) with their operations, domain services, associations and the relational facts the code states. It installs the Domain modelling modules the code needs and reconciles the model with the code in place. When the drift engine (Intent.Common.DriftEngine) is installed it also checks the model against the code until only what the engine can't check yet is left, and offers to build house rules for that; otherwise it models only. Use when the user asks to reverse-engineer, model, redo, revise or refresh the Domain model from existing code, or runs /reverse-engineer-domain.
short-description: "Model, redo or revise the Domain designer from existing code; checked by the drift engine when it's installed; no code changed."
argument-hint: "[application, or folders to model]"
intent-updates: automatic
requiredTools:
  - get_applications
  - run_solution_query
  - ask_user_question
  - update_application_settings
  - install_or_update_modules
  - create_application
  - get_designer_rules
  - create_sub_agent
  - run_designer_query
  - run_designer_script
  - apply_change_diagram_layout
  - run_software_factory
  - apply_staged_file_changes
  - bash
group: Modelling
---

# Reverse-engineer the Domain

**Goal.** One application's Domain designer models the whole of its domain and persistence layer as the code has it. **The code is never written:** this skill changes the model, installs the Domain's modelling modules (§ 1), and with the drift engine builds the house rules the user chooses into the repository's house module, which only checks. Whatever else the application has installed is left as it is.

**User decision: the model is never limited by what the drift engine reads.** Model everything the code has, whatever the persistence technology, with the standard designers' constructs. What the engine can't check yet is a type 1 house rule, offered once the layer is modelled (§ 6), never a reason to leave something out. The engine guidance below is there to take advantage of, not a limit.

**Checked when the drift engine is there.** With `Intent.Common.DriftEngine` installed, each Software Factory (SF) run checks the model against the code, and the skill fixes what the model says wrong until a run reports nothing for the Domain but what the engine can't check yet, then offers the house rules for that (§ 6). Without it, the skill models from the code and runs no SF: the model is drawn but unchecked, and the report says so.

**Run on its own or by initialize-brown-field's phase 5,** it does the same work. That skill's brief says only what differs: no questions, its own report, house-rule candidates recorded for its phase 7 rather than offered, and, when Integration still adds to this designer, the diagrams left to it (§ 7).

**Load first:** scripting-the-model, exploring-the-model and changing-the-model, and generating-and-applying-code when the drift engine is installed. Call `get_designer_rules` for the Domain designer in an earlier response than its first `run_designer_script`.

**References** are shared by these skills, which always ship together, and live in initialize-brown-field's folder: `<skills folder>/initialize-brown-field/`, `<skills folder>` being the folder this skill's folder sits in. Every `references/` and `scripts/` path below is there:

- `references/extraction.md`: read-only sub-agents and extractor scripts (§ 3);
- `references/matching-the-code.md`: names, parameters, folders and packages, so each element matches its code first time. Read it before the first script (§ 5);
- `references/drift-engine.md`: scope, the loop, opt-in rows, house-rule candidates. Only when the drift engine is installed (§ 6);
- `references/diagrams.md`: the Domain's area diagrams, placed with `scripts/place-diagram.js` (§ 7);
- `references/gotchas.md`: only when a tool call misbehaves.

## What the Domain is

The Domain designer holds the domain **and** its persistence: what the system stores, how the code reaches the store, and the domain logic around both. Model all of it, whatever the persistence technology. A codebase without a single ORM entity still has a Domain when it has data-access code, result rows or domain services: a stored-procedure codebase's Domain is its repositories, their result rows and its domain services.

| The code has | Element | Section |
| --- | --- | --- |
| An entity: a class whose state the system stores, mapped by an ORM or not | Class | Classes |
| A value object, or an owned or embedded type | Value Object | Value objects |
| An enum of the domain or data-access code | Enum | Enums |
| A data contract, a "domain DTO": a type that isn't an entity and that the internal layers pass between them (application services, domain services, repositories), such as a stored procedure's result row, a query projection or a parameter object | Data Contract | Data contracts |
| A repository: any data-access type of the code's own, whatever the technology (an EF Core or JPA repository, a Dapper or ADO.NET class, a stored-procedure proxy interface, an EF6 context with function imports, a raw-SQL class) | Repository, an Operation per public method | Repositories and data access |
| A domain service, only where the code clearly separates one: a DDD domain service in the domain project (`PricingDomainService`), or a service of the data layer | Domain Service, an Operation per public method | Domain services |
| Navigations between entities, inheritance, constructors and methods | Association, Generalization, Class Constructor, Operation | |
| The relational facts the code states | the RDBMS stereotypes | Relational facts |

**Where the layers meet.** Each type is modelled once, by one layer:

- **Favour application services.** A business class is an application service, which reverse-engineer-services models, unless the code clearly separates it as a domain service (§ "Domain services"). When in doubt, it's an application service, even in a folder named `Domain`.
- A class of the code's own that calls another system (HTTP, SOAP, FTP, SMTP, storage, an ERP) is an outbound client: the Integration layer's, wherever it sits.
- A type an endpoint takes or returns is a DTO, the endpoint's contract: reverse-engineer-services'. Any other type that isn't an entity and that the internal layers pass between them is a Data Contract here, and the Services designer uses it as a type: an application service's operations needn't take DTOs. A result row an endpoint returns just as the data access gave it stays a Data Contract.
- Domain events are the Integration layer's (below).

**Generated data access is the design.** A data-access interface, its result classes, or a context generated from a query map, an EDMX or a T4 template is the only declaration of the contract the rest of the code calls. Model it like hand-written code. The generator's source (the `.edmx`, the query-map XML, the `.tt`) isn't an element of its own, but what an `.edmx` states about tables and columns is modelled on the classes it maps (§ "Relational facts"). Tables known only from `.sql` scripts have no type in the code, so they aren't modelled; the repository operations that call their procedures are.

**It leaves out:**

- **Domain events, in every form:** the event classes, their Domain Event Origin links, the `DomainEvents` collection and `AddDomainEvent`-style methods. Once one message is modelled, every type sharing its base must be, and every raise from modelled code needs its link (the engine's "Messages" check), so the Integration layer models them together. With the drift engine, keep the event classes out of the Domain's opt-in Globs, or except them with the reason "Domain events: modelled in the Integration layer".
- **Plumbing on the intent links. User decision:** intent is drawn for a reviewer, so audit and event logging and configuration or feature-flag lookups get no links. A mapped event-log table is still an entity of this Domain: model it like any other, or, when it lives in a shared project another application models (eShop's `IntegrationEventLogEntry`), except it with that reason.

## 0. Before you start

1. **The application:** the one the user named, else the one with a Domain designer (`get_applications`). With several and no name, ask which.
2. **What's installed** (`listInstalledModules`): install the § 1 modules the code needs that are missing, and note whether `Intent.Common.DriftEngine` is there. Nothing else installed matters to this skill, and none of it is removed or changed.
3. **What's modelled already:** read the Domain designer's packages and elements; § 5 reconciles the code with them. Elements and stereotypes this skill doesn't model (another layer's, or another tool's, such as an old code-generation stereotype) are left as they are.
4. **With the drift engine installed** and a Domain already modelled, run the SF once before changing anything and read its report (`references/drift-engine.md`): its findings say what is drawn wrong, and with the Domain's opt-in rows on, what is missing.
5. **Read `PROGRESS.md`** beside the `.isln`, if there is one.

**No questions:** model the whole Domain, or the folders the user named. Where a rule leaves a choice, take the one it recommends.

**Redo and revise are the same work.** Extract the code again, whole or the folders named, and reconcile the model with it (§ 5): create what the code has and the model lacks, fix what differs, delete what the code no longer has. Never delete the designer's elements to start again. The Services designer's Entity Actions and invocations, the diagrams and the links file point at element ids, and a fresh element loses all of them.

## 1. Modules

The Domain's modelling modules: designer metadata only, none writes code. Install those the code needs that aren't installed (working-with-modules), each at its latest version, prereleases included: pass `install_or_update_modules` the highest version `searchAvailableModules('<id>', { includePrerelease: true })` returns, since without a version it takes the latest stable one. One at a time, every designer saved first, before any script: an install reloads the designers and drops unsaved edits. Say in the report what was installed.

| Module | Install when the code has |
| --- | --- |
| `Intent.Modelers.Domain` | always: Classes, Enums and Data Contracts |
| `Intent.Metadata.RDBMS` | EF Core with a relational provider (an in-memory stand-in over relational configuration counts), or JPA |
| `Intent.Modelers.Domain.Repositories` | repositories or other data-access types of its own, or Spring Data repositories |
| `Intent.Modelers.Domain.ValueObjects` | value objects, owned or embedded types |
| `Intent.Modelers.Domain.Services` | domain services |
| `Intent.Metadata.DocumentDB` | a document database: containers, partition keys |
| `Intent.Metadata.Domain.Constraints` | validation constraints the entities declare (DataAnnotations, Bean Validation) |

Also any other designer or metadata module whose constructs the code needs (confirm each with `searchAvailableModules`, prereleases included), whatever the engine reads of it: what it can't check yet is a type 1 house rule (§ 6). But:

- not `Intent.Modelers.Domain.Events`: domain events are modelled with integration (below);
- never a module that generates code (`Intent.Entities.*`, `Intent.EntityFrameworkCore.*`, `Intent.Java.*`, the Guardrails Contracts modules), nor the drift engine itself. **User decision:** the Guardrails stereotypes (File Config, Type, Operation, Property and Async Configuration, Collection Type) belong to the old drift system: never apply one, and leave those already on elements as they are.

## 2. Settings before the first element

| Group | Setting | Value |
| --- | --- | --- |
| `Domain Settings` | `Entity Naming Convention`, `Attribute Naming Convention`, `Operation Naming Convention` | `manual` |
| `Database Settings` | `Key Creation Mode` | `manual` ("Manually add PKs and FKs") |

- **User decision: names verbatim.** The model uses the code's names, legacy spelling and all (`orderlines`, `custNo`, a parameter named `BuyerIdentityGuid`, a method named `spGetOrdersByCustomer`).
- In `explicit` key mode the designer adds keys and FK attributes the code may not have. Leave `Key Type` and `Decimal precision and scale` alone: they are defaults for new elements, not facts about the code.
- Change them with `update_application_settings`. A designer can keep old values in memory, so in your first script also set each with `application.getSettings("Domain Settings").getField(name).value = "manual"` (likewise `"Database Settings"`), and delete anything an old value added to a new element, such as an `id: guid`.

## 3. Extract the code first (read-only)

Extract as `references/extraction.md` § "Extract with scripts" says. Entity classes, EF configurations, enums, data-access interfaces and result rows are regular code: the spec below is built from the code-facts file (or, where there is none, from an extractor you plan), and the designer scripts are generated from the spec. Where the code is irregular, dispatch read-only sub-agents in **one** message, in the foreground, on a cheap model, with non-overlapping slices: one per aggregate or feature folder (about 30 files), plus one for a large persistence layer (DbContext, configurations, repository implementations), each capped at about 2,000 words. Split a slice rather than trade verbatim names and types for brevity. The spec's format, verbatim facts only:

```
Project Ordering.Domain: Nullable not set; #nullable enable in: none
## Order (class) src/Ordering.Domain/AggregatesModel/OrderAggregate/Order.cs
ns eShop.Ordering.Domain.AggregatesModel.OrderAggregate | abstract: no | bases: Entity, IAggregateRoot | mapped by: OrderEntityTypeConfiguration
| Member | Kind | Type or signature as written | Static | Annotations |
| Address | property | Address | | [Required] |
| NewDraft | method | Order NewDraft() | yes | |
persistence: ToTable("orders") | Id: UseHiLo("orderseq") | OwnsOne(o => o.Address) | HasOne(o => o.Buyer).WithMany().HasForeignKey(o => o.BuyerId)
## IOrderQueries (interface, data access) src/Orders.Data/Data/IOrderQueries.cs
generated: yes, from IOrderQueries.queryMap | implemented by: none, a proxy factory: `services.AddSingleton(x => CreateProxy<IOrderQueries>("Orders"))`
| spGetOrdersByCustomer | method | IEnumerable<spGetOrdersByCustomerRow> spGetOrdersByCustomer(int customerId) | | [Command("[dbo].[spGetOrdersByCustomer]")] |
| spGetOrdersByCustomerAsync | method | Task<IEnumerable<spGetOrdersByCustomerRow>> spGetOrdersByCustomerAsync(int customerId) | | [Command("[dbo].[spGetOrdersByCustomer]")] |
## spGetOrdersByCustomerRow (class, data contract) src/Orders.Data/Data/IOrderQueries.cs
used by: IOrderQueries.spGetOrdersByCustomer, OrderManager.GetOrders
| OrderId | property | int | | |
```

Also: private fields the ORM maps (`Property("_cardHolderName")`), parameter defaults, enum literals in order with their values, every persistence call or annotation as written, and for each repository its base and the class implementing it, or how it is implemented when no class does. For each data contract, whether an endpoint takes or returns it; for each domain-service candidate, where it sits, the types its signatures use, and what it calls: those settle § "Where the layers meet". Domain event classes: names and paths only, for the Integration layer.

## 4. What the engine checks today

What the stock engine reads of the Domain designer, to take advantage of. Model everything else the code states too: any other element type, stereotype or property set is `engine/noVocabulary` until a type 1 house rule gives it vocabulary (§ 6).

| Read | Properties read |
| --- | --- |
| Class, Attribute, Operation, Class Constructor, Parameter, Enum, Enum-Literal, Association, Generalization, Value Object, Repository, Domain Service, Data Contract | structure (section 5) |
| `Table` or `View` (class); `Schema` (package or folder) | Name, Schema; Name |
| `Primary Key`; `Column` | Data source; Name, Type |
| `Text Constraints`; `Decimal Constraints` | SQL Data Type, MaxLength; Precision, Scale |
| `Default Constraint` | Value, Treat as SQL Expression |
| `Index` (attribute or association end) | all |
| Index element, its Index Columns and `Settings` | Unique, Filter, Filter Custom Value, Use Default Name |
| `Foreign Key` | Association (attribute), Column Name (association end) |
| Non-claims, logged as "Not checked" | Folder, Diagram, Comment, Type-Definition, `Relational Database`, `[Static Constructor]` |

**Not read yet, so type 1 house rules, but modelled where the code states them:** `Computed Value` (`HasComputedColumnSql`), `Check Constraint` (`HasCheckConstraint`), `Join Table` (`UsingEntity`, `@JoinTable`), `Column` Order and Collation (`HasColumnOrder`, `UseCollation`), an Index's Fill Factor and an Index Column's Settings (`HasFillFactor`, `IsDescending`), a Trigger (`HasTrigger`), a Value Object's `Serialization Settings` (a serialized-name attribute on its member), the DocumentDB stereotypes, and the Domain Constraints stereotypes (`[Range]`, `@Min`, `[RegularExpression]` on an entity).

- **Prefer what the engine reads** where two constructs say the same: `IsUnicode(false)` is `Text Constraints` SQL Data Type `VARCHAR`, not its IsUnicode.
- **A stored procedure is the repository Operation that calls it,** named as the method, not a separate Stored Procedure element.
- **Never** a Guardrails stereotype (§ 1). Domain Event and its Property are read, but they are the Integration layer's.

## 5. Modelling rules

Build in this order, one script per area, fixing each result's errors: enums, value objects, data contracts, classes with attributes and keys, associations, generalizations, constructors and operations, repositories and domain services, relational stereotypes. Save on the last script (`saveOnSuccess`). With the drift engine, then check it (§ 6).

**Model the whole Domain in one go,** every script generated from the spec, as `references/extraction.md` § "Extract with scripts" says; check it with the drift engine only once it is all modelled (§ 6). When the spec counts thousands of elements (a generated data layer easily does), every script takes minutes: follow `references/extraction.md` § "Large designers".

### Reconcile, don't recreate

On an empty designer every spec entry is created. Otherwise:

- Match each spec entry to the element of the same name in the same folder, and its members by name (and parameter list, for overloads). Update what differs and create what's missing. Move an element whose code moved to another folder; never recreate it.
- Delete an element whose code is gone. First list, with `run_designer_query` on the Services designer if there is one, what points at it there (Entity Actions, Perform Invocations, the types of fields and parameters), and report the list: those links need redrawing in the Services model.
- Leave the elements another layer owns as they are: Domain Events and their Domain Event Origin links (Integration).

### Package and folders

- Use the existing Domain package, or the one named after the domain project when there are several. If there is none, create one named after the domain project (`Ordering.Domain`): a package is named after the project or service it models. A second project with its own DbContext gets its own package.
- **An element typed by an element in another package needs a package reference first:** find the other package in `await getAvailablePackageReferences()` and `await pkg.addReference(candidate.absolutePath)`, before the script that uses its types.
- **Folders follow the end of each type's namespace or directory,** as `references/matching-the-code.md` § 3 says: `AggregatesModel/OrderAggregate` for `eShop.Ordering.Domain.AggregatesModel.OrderAggregate`. Only the tail is needed. Where names repeat (each project's own result row, each feature's `IOrderData`), take enough of it to tell them apart (`Orders/Data` and `Customers/Data`). Never a fixed scheme such as `Entities`.
- For a relational domain mapped by an ORM, apply `Relational Database` to the package. When the code calls `HasDefaultSchema("ordering")`, apply `Schema` with that name to the package.

### Classes

- **One Class per entity,** a class whose state the system stores:
  - with an ORM, every class it maps, and every class in the entities folders it doesn't (a scaffolded leftover table, an old copy such as `Orders_Old`). Mapped or not, it is in the code, so it is modelled, without `Table` when unmapped;
  - without one, a class the data access reads and writes whole as a table's row (`Customer`, loaded and saved by `CustomerData`). A result row shaped for one query is a Data Contract.
- A struct is a Value Object. Leaving a class out needs an Exception with its reason once `optin/unmodelled.type` is on. An interface (`IAggregateRoot`) isn't modelled. A library's type is a Type-Definition, not a Class.
- Set Is Abstract exactly as the code: it's checked both ways.
- Apply `Table` to every class the ORM maps as an entity, and to no other; leave its Name empty unless the code names the table. Every persistence check waits on it, and a Table class nothing maps is a finding.

### Attributes

- One Attribute per public property or field that holds state, named verbatim. On a Table class, also each private field the ORM maps (eShop's `PaymentMethod._cardHolderName`, a JPA field), and each EF Core shadow property (`Property<int>("BuyerId")`).
- Every attribute of a Table class states that it is a column. So leave out what the ORM doesn't map: `Ignore`, `[NotMapped]`, `@Transient`, and a computed get-only property (`=> ...`).
- Model the type, not its spelling: the language profile maps `System.Guid`, `Int32`, `Nullable<int>` and every collection form (`List<T>`, `IReadOnlyCollection<T>`, `T[]`, `Set<T>`). `DateOnly`/`LocalDate` is `date`, `Instant` is `datetimeoffset`, `byte[]` is `binary`. Set Is Collection and Is Static as the code.
- A member of a Class whose type is an entity is an association, never an attribute.

**Nullability** is checked on attributes, parameters, return types and single association ends:

| Code | Is Nullable |
| --- | --- |
| A value type (`int`, `DateTime`, an enum, a struct); a Java primitive | off |
| `T?` or `Nullable<T>`, in any context; Java boxed (`Integer`), `Optional<T>`, `@Nullable` | on |
| A C# reference type in a nullable context (`<Nullable>enable</Nullable>`, `#nullable enable`) | on with `?`, else off |
| `@NonNull`, `@NotNull`, JPA `@Id` or `@Column(nullable = false)` | off |
| A reference type on a **Table class**, with no nullable context or annotation | on, unless `IsRequired()`, `[Required]`, `HasKey` or `@Id` makes it required |
| A reference type anywhere else, with no nullable context or annotation | not checkable: leave it off |

The last row isn't drift: the SF log's `engine/notStated` info note counts those claims, never the report, so don't change the model for it. eShop has no nullable context: `Buyer.Name` (`string`, no `IsRequired`) is nullable, `Buyer.IdentityGuid` (`[Required]`) isn't.

### Associations

- One Association per navigation property between entities; its target end is named as the property (`OrderItems`). Make the source end navigable, named after the back-reference, only when the other class has one: the same association, not a second.
- **Always set both multiplicities:**
  - Target end, from the property: a collection is `0..*`. A single navigation is `1` when required, `0..1` when optional (the nullability table, or its foreign key: `int? BuyerId` makes `Order.Buyer` optional).
  - Source end, how many of the source class each target belongs to: `1` for a composition, such as an owned child collection or a required foreign key (`OrderItem`'s shadow `OrderId`); `0..*` for a reference from many (`HasOne(o => o.Buyer).WithMany()`); `0..1` for an optional one-to-one.
- No navigation on either side (eShop's `HasOne<PaymentMethod>().WithMany().HasForeignKey(o => o.PaymentId)`): no association. Model the foreign key as a plain attribute, and say what it references in its comment.
- Many-to-many (`HasMany().WithMany()`, `@ManyToMany`): an association with both ends collections, and no `Join Table`.

### Generalization

- Model a base class only when it's part of the domain (`Person` under `Customer` and `Employee`, a JPA `@MappedSuperclass` holding the key). Then give every class deriving from it a Generalization: the engine checks each class's first modelled base, both ways.
- A SeedWork base of the code's own (`Entity`, `BaseRepository`) is modelled when a reviewer gains from seeing it: it holds members of the design (the `Id` every entity shares, audit columns every table has). Then it is a Class with a Generalization from each class deriving it. Otherwise leave it out, and when `optin/unmodelled.type` reports it, add an Exception saying what it holds ("SeedWork base: only equality and domain-event plumbing"). A library's base (`ValueObject` from a package, `DbContext`) is never modelled. Members a class inherits count as its own. So model the inherited `Id` on each class when its base isn't modelled, and on the base when it is.

### Constructors and operations

- **Model constructors as the code declares them:** every public constructor and method, each overload included. That includes a scaffolded parameterless constructor that only initialises collections (`public Order() { OrderItems = new HashSet<OrderItem>(); }`): it is a Class Constructor with no parameters. Name each, and each parameter, verbatim: parameter names and types are compared in order (`FindAsync(BuyerIdentityGuid: string)`).
- Leave out what isn't public (private helpers, a constructor only the ORM uses such as `protected Order()`), and `Equals`, `GetHashCode`, `ToString` and accessors, which no rule reports. A public method left out on purpose (one that only logs, audits or reads configuration) needs an Exception with its reason once `optin/unmodelled.member` is on.
- **Return type** is what the method returns, unwrapped: `Task<Buyer>` is `Buyer`, `Task` is none, `CompletableFuture<T>` is `T`. Only async wrappers are unwrapped. Any other library type is modelled as the code writes it: EF6's `ObjectResult<T>` is a Type-Definition `ObjectResult` with `T` as its argument, never a collection of `T` (`addGenericType("T")` on the Type-Definition, then `op.setType({ name: "ObjectResult", genericArgs: ["spGetOrders_Result"] })`). Leave out `CancellationToken` and `ServerCallContext` parameters. No async settings are needed.
- **Defaults:** set a Parameter's default value only where the code writes one, exactly as written (`null`, `1`, `"Default"` with its quotes).
- A static factory (`static Order NewDraft()`) is an Operation with Is Static; `[Static Constructor]` adds nothing checked. A C# primary constructor is a Class Constructor; a positional record's parameters are attributes.
- **Java** finds a member by the model's name with its first letter lowered: `orderDate` and `OrderDate` both find `orderDate`.

### Enums

- Name every literal verbatim, in the code's order.
- Set a literal's value only where the code writes one (`Submitted = 1`).
- A "smart enum" class (`CardType : Enumeration`) is a Class; leave its static instances out.

### Value objects and owned types

- A value object is a Value Object element (not a Class) with its attributes, used as an attribute's type on its owner (`Order.Address: Address`; Is Collection for `OwnsMany`). It has no operations.
- On a Table class, a Value Object attribute states the ORM owns it: `OwnsOne`, `OwnsMany`, `[Owned]`, `Owned<T>()`, `@Embedded`, `@ElementCollection` or an `@Embeddable` type. One mapped as an entity (`HasOne`) is a Class with an association. One mapped with `ComplexProperty` is modelled the same way, and the engine doesn't read `ComplexProperty` yet: a house-rule candidate.

### Data contracts

- **One Data Contract per type that isn't an entity and that the internal layers pass between them:** a stored procedure's result row (`spGetOrdersByCustomerRow`, an EF6 function import's `spGetOrders_Result`), a query projection (`OrderSummary`), a parameter object a repository takes, a "domain DTO" one application service hands another or a domain service. Name it verbatim, in the folders of its namespace (§ "Package and folders"): a generated data layer repeats row names across projects, and only those folders tell them apart.
- Its public properties and fields are Attributes, as § "Attributes" says. No `Table` or other relational stereotype: nothing maps it.
- A type an endpoint takes or returns is a DTO, the endpoint's contract, and reverse-engineer-services models it, even in a project named `*.DataContracts`. A result row an endpoint returns just as the data access gave it stays a Data Contract here.

### Repositories and data access

- **One Repository per data-access type of the code's own,** whatever the technology: an EF Core repository (`BuyerRepository`), a Dapper or ADO.NET class, a stored-procedure proxy interface, a raw-SQL `*Data` class, an EF6 context whose methods call function imports. Name it after its class, or, when no class of the code's own implements its interface, after the interface without its `I` (`OrderQueries` for `IOrderQueries`). In C# the engine finds the type of its name, else the interface `IBuyerRepository`. Put it in the folders of its interface's namespace (§ "Package and folders").
- **A class that opens the store itself is data access,** whatever else its methods do: one that creates the context or connection and runs its function imports, procedures or SQL (`using (var context = new OrdersEntities())`, `context.Database.SqlQuery<T>(...)`). It is a Repository, never an application service left to reverse-engineer-services, even when it shares its name with data access elsewhere.
- **Same-named data access in several namespaces** (each feature's own `IOrderData`) is one Repository each, each in the folders of its namespace. The engine tells them apart by those folders, even from a class of their name elsewhere.
- **Every public method it declares is an Operation,** as § "Constructors and operations" says: each overload, sync and async alike (`spGetOrdersByCustomer` and `spGetOrdersByCustomerAsync`), parameters in order, the return type unwrapped and typed by its Data Contract or entity, Is Collection for a list. Only the methods declared on the type itself (`Add`, `FindAsync` on `IBuyerRepository`), not its generic base's.
- **Its type** is set to the entity only when its generic base names it (`IRepository<Buyer>`, `JpaRepository<Order, UUID>`); otherwise the code doesn't state it, so leave it unset.
- **Its implementation** is checked by the drift engine, and must be in its scope (In or Context): a class implementing its interface, or the class itself. Spring Data implements its own. An interface made at run time (by a stored-procedure proxy library, Insight.Database, a typed HTTP client library) has no class: the code that hands it to the factory or registers it is its implementation, a call given the interface as a type argument (`CreateProxy<IOrderQueries>("Orders")`, `factory.Create<IOrderQueries>()`, `Bind<IOrderQueries>().ToMethod(...)`). That call is usually in the composition root, so the composition root must be in scope, as Context.

### Domain services

- **Favour application services.** A class is a Domain Service only where the code clearly separates it from the application layer: a DDD domain service in the domain project, working on its entities and repositories (`PricingDomainService`), or a service of the data layer that composes repository calls. Such a service has low coupling: its signatures use only the domain's own types (entities, data contracts, enums), and it calls repositories and other domain services, never application services, endpoints or outbound clients. Every other business class is an application service, which reverse-engineer-services models, and a class that calls another system is an outbound client (§ "Where the layers meet").
- **One Domain Service per such class,** named verbatim after its class, in the folders of its namespace, with every public method as an Operation (§ "Constructors and operations").

### Relational facts, only where the code states them

**User decision:** a value is modelled only where the code states it explicitly. A set value is a claim the code must state itself, so a Table Name with no `ToTable` is drift even when the convention gives that name. The engine's own exceptions: a key named `Id` or `<Entity>Id`, and a foreign key EF Core finds by name (`BuyerId` for `Buyer`).

| The code states | Model |
| --- | --- |
| `ToTable("orders")`, `[Table("orders")]`, `@Table(name = "orders")`; `ToView`, `@View` | `Table` (or `View`) Name `orders`, and Schema when given |
| A key: `HasKey`, `[Key]`, `@Id`, `@EmbeddedId`, or the `Id` convention | `Primary Key` on each key attribute, in `HasKey`'s order |
| `HasNoKey()`, `[Keyless]` | no Primary Key attribute, and the class keeps `Table` or `View`. A Table class without one states it has no key, so model every key |
| `ValueGeneratedNever()` on a single `int`, `long`, `short` or `Guid` key (eShop's `CardType.Id`); a generation call on any other key, or `@GeneratedValue` | Primary Key Data source `User supplied`; `Auto-generated` |
| `HasColumnName("PaymentMethodId")`, `[Column("x")]`, `@Column(name)` | `Column` Name |
| `HasMaxLength(200)`, `[MaxLength]`, `[StringLength]`, `@Column(length)` on a string | `Text Constraints` MaxLength |
| `IsUnicode(false)` or a `varchar`/`char` column type | `Text Constraints` SQL Data Type `VARCHAR`; `NVARCHAR` for `IsUnicode()`, `nvarchar` or `@Nationalized` |
| `HasPrecision(18, 2)`, `decimal(18,2)`, `@Column(precision, scale)` | `Decimal Constraints` |
| Any other column type (`HasColumnType("date")`, `columnDefinition`) | `Column` Type |
| `HasDefaultValue(0)`; `HasDefaultValueSql("getdate()")` | `Default Constraint` Value; for SQL, also Treat as SQL Expression |
| `HasIndex(b => b.IdentityGuid).IsUnique()`, `@Table(uniqueConstraints)` | `Index` on the attribute with IsUnique; a composite shares one UniqueKey, with Order |
| A named or filtered index (`HasDatabaseName`, `HasFilter`, `@Index(name)`) | an Index element whose Index Columns are the attributes, with Settings Use Default Name off, or Filter `Custom` |
| `HasForeignKey(o => o.BuyerId)`, `[ForeignKey]`, or EF Core's name convention | `Foreign Key` on `BuyerId`, its Association set to that association |
| `@JoinColumn(name = "order_id")` | `Foreign Key` Column Name on the association end |

- Every string attribute of a Table class has its text type checked, as DEFAULT without Text Constraints. So a `varchar` or `IsUnicode` column needs its SQL Data Type even with no length.
- **A DbContext's convention for every property of a type** states the value for each one: EF6's `modelBuilder.Properties<string>().Configure(c => c.HasMaxLength(50))` in `OnModelCreating`, and EF Core's `configurationBuilder.Properties<string>().HaveMaxLength(50)` in `ConfigureConventions`. Record it once in the spec, after the project line (`Context AppDbContext: Properties<string> HasMaxLength(50); Properties<DateTime> HasColumnType("datetime2")`). Then model it on every attribute of that type in the classes the context maps, as the table above would if the property stated it itself: Text Constraints MaxLength `50` on each string, Column Type `datetime2` on each date. A `DateTime` convention covers `DateTime?` too. A property's own configuration or annotation wins over it, and `[MaxLength]` with no length keeps that column unbounded. One filtered with `.Where(...)` or `.Having(...)` isn't read, so leave its values out.
- **Java and JPA:** `Default Constraint` (`@ColumnDefault`, a `columnDefinition` with `DEFAULT`) and `Foreign Key` on an attribute (a key field beside its `@ManyToOne`) have no JPA reading yet: model them where the code states them, and they are type 1 candidates.
- **A mapping in a file the engine doesn't read yet** (an EF6 `.edmx`, NHibernate `.hbm.xml`) states relational facts like any other: model the tables, columns, keys, lengths and relationships it states, as the table above would from the same facts in code. The file is in scope as Context, and its claims are a type 1 candidate: a reader for that file. A query map and `.sql` scripts state no class's table: model the types and the repositories.

### Facts with no stock stereotype (type 2)

HiLo sequences (`UseHiLo("orderseq")`), enum storage (`HasConversion<string>()`, `@Enumerated`), concurrency tokens (`@Version`), delete behaviour (`OnDelete`), a private field mapped under a property's name, soft delete, auditing columns, multitenancy filters. No standard construct states them, so they are left out of the model: list each kind, with one example, in the report (§ 6). A custom module can add the construct when the user asks; for the first five the engine's readers already read the code (`column.hilo`, `column.enumStorage`, `column.version`, `relationship.onDelete`, `column.backingField`), so it needs only the stereotype and a pack entry. An `optin/unmodelled.value` finding for one is an engine bug (`references/drift-engine.md` § "Opt-in rows"), never an Exception.

**A document database:** model documents as Classes without `Table`, embedded ones as Value Objects, and the containers and partition keys with `Intent.Metadata.DocumentDB`'s stereotypes. The engine doesn't read DocumentDB yet: its claims are type 1 candidates.

## 6. Check it, and house rules (with the drift engine)

Skip this without the drift engine. Otherwise go round the loop in `references/drift-engine.md`: run the SF, read the report, make the model say what the code says, and repeat until the report has nothing left but type 1 candidates. Then add the Domain's opt-in rows and go round again.

The Domain's scope: In for the entities, data contracts, repositories and their implementations, domain services, enums, and the DbContext and its configurations; Context for the composition root that registers a run-time implementation (`CreateProxy<IOrderQueries>("Orders")`) and for an `.edmx` or `.hbm.xml` the relational facts come from; Out for EF Core's `Migrations` ("Generated by EF Core") and a generator's other sources (query-map XML, `.tt`, `.sql`: "Generator source: the code it generates is modelled"). The opt-in Globs cover the same folders, without the domain event classes, which the Integration layer models.

**House rules** come in two types, both built by the **create-house-rules** skill (by name where the host lists it, else `<skills folder>/create-house-rules/SKILL.md`).

- **Type 1, offered.** Once the model says what the code says, what's left in the report is something the standard designers state and the engine can't check yet (`references/drift-engine.md` § "When the model already says what the code says"): a construct no pack reads (a DocumentDB container, a check constraint), code no stock reader handles (Dapper's SQL, a stored-procedure proxy library, an EDMX, MongoDB, SQLAlchemy), or a stock reader misreading the code. Offer to build them, in one `ask_user_question`: `multiSelect`, one option per concern (create-house-rules § 1 groups them), up to four per question and more questions in the same call, each saying what it would check, one example from the code and its size, with building them all recommended. Build the chosen ones with create-house-rules, all in one pass into the repository's one house module, then rerun. A candidate not chosen stays modelled, and its findings stay in the report: list them, and say create-house-rules builds them whenever the user wants. Report each engine bug for the Intent team as well.
- **Type 2, listed.** The facts no standard construct states (§ "Facts with no stock stereotype") are left out of the model and listed in the report, saying a custom module can add the construct and its drift rules when the user asks: create-house-rules builds it, then this skill's next run models it.

**Under initialize-brown-field:** neither offer nor build. Record each type 1 candidate in the report (the claim and element, the file and line, a one-line example, the override it needs) and list the type 2 facts: its phase 7 offers them for every application at once.

## 7. Diagrams

Skip this section when the brief that runs this skill says another layer still adds to this designer: the diagrams are drawn once that layer is modelled, so every element is placed once. Otherwise, read `references/diagrams.md` § "Areas are features, never chunks", § "Place diagrams by script", § "How the designers behave" and § "Domain designer", and do what they say, with `scripts/place-diagram.js`, for the areas the model changed: lay out each area diagram whose elements were added or deleted again, and give a new area its own diagram. Leave the other diagrams as they are.

## 8. Finish

- **Validation:** `getDesignerValidationErrors` on the Domain designer is clean, and the designer is saved.
- **With the drift engine,** a final SF run with the Domain's opt-in rows on reports nothing for the Domain but the type 1 candidates not chosen (under initialize-brown-field: nothing but the candidates you recorded).
- **No code changed:** `git status --short` shows nothing outside the Intent solution folder (the house module's `<SolutionName>.Modules.HouseRules` folder included) and, with the drift engine, its drift-report AI rule.
- **`PROGRESS.md`,** if the solution has one: update the Domain's row and lists, and append the report.
- **Message:** a few lines: the modules installed; what changed, per element type (created, updated, deleted); whether the model is checked (the run's result) or unchecked (no drift engine); the house module and each concern it checks, the type 1 candidates not built, and the type 2 facts left out; each engine bug reported; each Exception added, with its reason; the Services elements that pointed at deleted Domain elements, if any; and the diagrams redrawn.
