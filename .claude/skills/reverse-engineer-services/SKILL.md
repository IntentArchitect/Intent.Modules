---
description: Model, redo or revise an application's Services designer from its existing code, without changing a line of code - every DTO and enum, commands and queries, the endpoints with their routes and security, every application service behind them, and the intent of each operation (the entities it changes, the operations it hands its job to), with area diagrams. It installs the Services modelling modules the code needs and reconciles the model with the code in place. When the drift engine (Intent.Common.DriftEngine) is installed it also checks the model against the code until only what the engine can't check yet is left, and offers to build house rules for that; otherwise it models only. Use when the user asks to reverse-engineer, model, redo, revise or refresh the Services model, endpoints or application layer from existing code, or runs /reverse-engineer-services.
short-description: "Model, redo or revise the Services designer from existing code; checked by the drift engine when it's installed; no code changed."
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

# Reverse-engineer the Services layer

**Goal.** One application's Services designer describes its whole application layer as it is: every DTO and enum its projects declare, commands and queries, the endpoints with their routes and security, every application service behind them, and what each request and operation does, drawn on area diagrams. Integration events and commands, their handlers and subscriptions, eventing packages and service proxies belong to integration modelling. **The code is never written:** this skill changes the model, installs the Services' modelling modules (§ "Modules"), and with the drift engine builds the house rules the user chooses into the repository's house module, which only checks. Whatever else the application has installed is left as it is.

**User decision: the model is never limited by what the drift engine reads.** Model everything the code has, in any framework, with the standard designers' constructs. What the engine can't check yet is a type 1 house rule, offered once the layer is modelled (§ "House rules"), never a reason to leave something out. The engine guidance below is there to take advantage of, not a limit.

**Checked when the drift engine is there.** With `Intent.Common.DriftEngine` installed, each Software Factory (SF) run checks the model against the code, and the skill fixes what the model says wrong until a run with the Services' opt-in rows on reports nothing but what the engine can't check yet, then offers the house rules for that. Without it, the skill models from the code and runs no SF: the model is drawn but unchecked, and the report says so.

**Run on its own or by initialize-brown-field's phase 5,** it does the same work. That skill's brief says only what differs: no questions, its own report, house-rule candidates recorded for its phase 7 rather than offered, and, when Integration still adds to this designer, the diagrams left to it.

**Load first:** scripting-the-model, exploring-the-model and changing-the-model, and generating-and-applying-code when the drift engine is installed; this skill doesn't repeat their API. Call `get_designer_rules` for the Services designer in an earlier response than its first `run_designer_script`.

**References** are shared by these skills, which always ship together, and live in initialize-brown-field's folder: `<skills folder>/initialize-brown-field/`, `<skills folder>` being the folder this skill's folder sits in. Every `references/` and `scripts/` path below is there:

- `references/extraction.md`: read-only sub-agents and extractor scripts;
- `references/matching-the-code.md`: names, parameters, folders and packages, so each element matches its code first time. Read it before the first script;
- `references/drift-engine.md`: scope, the loop, opt-in rows, house-rule candidates. Only when the drift engine is installed;
- `references/diagrams.md` § "Areas are features, never chunks", § "Place diagrams by script", § "How the designers behave" and § "Services designer", with `scripts/place-diagram.js` and `scripts/services-area-layout.js`, for § "Diagrams";
- `references/gotchas.md`: only when a tool call misbehaves.

**Model the Domain first** when the code has one: Entity Actions target its classes, invocations reach its repository and domain-service operations, and its Data Contracts and enums type operations here. Revising the Services alone leaves the Domain as it is; a link whose target isn't modelled is left off and listed. Where the layers meet: an application service and an endpoint's DTOs are this layer's; a domain service, repository or data contract (a non-entity type the internal layers pass between them) the Domain's; a class calling another system is an outbound client, integration's. Favour application services: a business class is a domain service only where the code clearly separates it (a DDD domain service in the domain project, or a data-layer service composing repository calls).

## Before you start

1. **The application:** the one the user named, else the one with a Services designer (`get_applications`). With several and no name, ask which.
2. **What's installed** (`listInstalledModules`): install the § "Modules" the code needs that are missing, and note whether `Intent.Common.DriftEngine` is there. Nothing else installed matters to this skill, and none of it is removed or changed.
3. **What's modelled already:** read the Services designer's packages and elements; § "Order of work" reconciles the code with them. Elements and stereotypes this skill doesn't model (integration's, or another tool's, such as an old code-generation stereotype) are left as they are.
4. **With the drift engine installed** and a Services layer already modelled, run the SF once before changing anything and read its report (`references/drift-engine.md`): its findings say what is drawn wrong, and with the Services' opt-in rows on, what is missing.
5. **Read `PROGRESS.md`** beside the `.isln`, if there is one.

**No questions:** model the whole layer, or the folders the user named. Where a rule leaves a choice, take the one it recommends.

**Redo and revise are the same work.** Extract the code again, whole or the folders named, and reconcile the model with it (§ "Order of work"): create what the code has and the model lacks, fix what differs, delete what the code no longer has, and redraw each operation's intent links from the extraction, removing links that don't pass the intent test (§ "Interactions"). Never delete the designer's elements to start again: the Integration layer's handlers and links, the diagrams and the links file point at element ids, and a fresh element loses all of them.

## Modules

The Services' modelling modules: designer and metadata modules only, none writes code. Install those the code needs that aren't installed (working-with-modules), each at its latest version, prereleases included: pass `install_or_update_modules` the highest version `searchAvailableModules('<id>', { includePrerelease: true })` returns, since without a version it takes the latest stable one. One at a time, every designer saved first, before any script: an install reloads the designers and drops unsaved edits. Say in the report what was installed.

| Module | Install when the code has |
| --- | --- |
| `Intent.Modelers.Services` | an application layer (always, for this layer) |
| `Intent.Modelers.Services.CQRS` | commands and queries sent through a request framework (MediatR, Mediator, Wolverine, or the code's own dispatcher) |
| `Intent.Metadata.WebApi`, 4.7.22 or later | HTTP endpoints (controllers, Minimal APIs, Spring MVC); it also brings Serialization Settings and API versions |
| `Intent.Metadata.Security` | `[Authorize]`, `[AllowAnonymous]`, `RequireAuthorization()`, `@PreAuthorize` and the like |
| `Intent.Modelers.Services.DomainInteractions` | handlers or operations that reach Domain entities, or call other operations, commands or queries |

Also any other designer or metadata module whose constructs the code needs, whatever the engine reads of it: `Intent.Modelers.Services.GraphQL` for GraphQL endpoints, for example (confirm the id with `searchAvailableModules`, prereleases included). Never a module that generates code (`Intent.Entities.*`, `Intent.EntityFrameworkCore.*`, `Intent.AspNetCore.*`, `Intent.Java.*`, the Guardrails Contracts modules), nor the drift engine itself. A fact no standard module has a construct for is type 2 (§ "House rules").

## Settings

In group `Service Settings`, `Entity`, `Operation`, `Parameter` and `Property Naming Convention` must be `manual`: check them and set any that isn't, by id, with `update_application_settings`. **User decision: names verbatim.** The designer can keep camelCasing parameters for a while after the change (`ObjectID` becomes `objectID`; `references/gotchas.md`): check new names against the code after each create.

## What the engine checks today

What the stock engine reads of the Services designer, to take advantage of. Model everything else the code has too: another construct, stereotype or property is `engine/noVocabulary` until a type 1 house rule gives it vocabulary (§ "House rules").

| Model feature | Checked against |
| --- | --- |
| `DTO`, `Command`, `Query`, `DTO-Field` | the type; each public property or field's type, collection and nullability; a DTO's Is Abstract, generic types, Generalization |
| `Enum`, `Enum-Literal` | literals in model order (the code may have more); a value, where set |
| `Service`, `Operation`, `Parameter` | the type; each method's return type, nullability and whole parameter list; each parameter's nullability and default |
| A Command's or Query's type | the request's result, and its one handler |
| `Http Service Settings` Route; `Http Settings` Verb, Route, Success Response Code | the own prefix; each endpoint's verb, own route, success status |
| `Parameter Settings` Source, Header Name, Query String Name | where an endpoint parameter binds, and its bound name |
| `Secured` (Roles, Policy), `Unsecured` | an endpoint's authorization |
| `Api Version Settings` Applicable Versions | the versions served; where the Route puts `{version}`, how a request gives one |
| `Serialization Settings` (Custom, Custom Name) | a member's serialized-name attribute |
| The four Entity Actions; `Perform Invocation` | what the source's code reaches |
| `Folder`, `Comment`, `Diagram`, `Type-Definition`, `Api Version`, `Version`, `Security Configuration`, `Role` | nothing themselves; what uses them is checked |

## Extract the code

Extract as `references/extraction.md` § "Extract with scripts" says: the spec below is built for the regular parts (DTOs, enums, controllers and their actions, application-service classes and their public methods) from the code-facts file, or, where there is none, from an extractor you plan. Read-only sub-agents (`references/extraction.md` § "Read-only sub-agents") read what each action and service method does as its job (§ "Interactions"), one per feature-folder slice (Orders and Buyers; Catalog), in one message. Model the whole layer in one go and check it with the drift engine only once it is all modelled. When the spec counts thousands of elements, every script takes minutes: follow `references/extraction.md` § "Large designers". The spec's format, names and types verbatim as written (`T?`, `Nullable<T>`, collections, generic arguments):

```text
Nullable  | per project: enable, disable or annotations; files with #nullable
Requests  | name | command or query | namespace | result as written (IRequest<bool>, ICommand, a Wolverine handler's return) | framework | fields: Name: Type
DTOs      | name | class, record or struct | namespace | type parameters | base | abstract | members: Name: Type (property or field; serialized name if an attribute sets one)
Enums     | name | namespace | literals in order, "= value" only where written
AppServices | class, and the interface it implements | namespace | reached by DI or new | public methods: Name(name: Type = default as written): Return; flag generic methods
Endpoints | router or controller | own prefix as written | security on class, base class, group or mapping call | versions, and the app's ApiVersionReader
          | method (a lambda: its .WithName) | verb | own route as written | each parameter: name: Type, binding attribute, where ASP.NET binds it | success result as written (Ok(dto), TypedResults.Created, a plain value) | return type | own security, roles and policy, constants resolved | MapToApiVersion | what it sends or calls
Intent    | source (handler, endpoint or application-service operation) | creates | updates | deletes | queries (only when reading is the whole operation) | invokes (what it hands its job to: never lookups that only feed it, never what the callee calls in turn) | left off: lookups, checks, plumbing and helpers, by category with call counts (§ "Interactions")
House     | pattern | file:line | one verbatim example
```

For Java, the Spring equivalents: the `@RequestMapping` family, binding and security annotations, `ResponseEntity` factories, `@ResponseStatus`.

## Order of work

After each step validate (`getDesignerValidationErrors`) and save (`saveOnSuccess: true`): the engine reads the saved model. With the drift engine, check the layer once steps 1 to 5 are all modelled, never a step at a time: go round the loop in `references/drift-engine.md` (run the SF, read the report, make the model say what the code says).

1. **Package and references.** Use the existing Services package, else create one named after the project or service it models (`Ordering.API`). Reference the application's Domain package, if it has one, and `Intent.Common.Types`. Place every element as § "Package and folders" says.
2. **Contracts:** enums, then DTOs in dependency order, with the Type-Definitions they need.
3. **Requests and services:** commands, queries, every application service and its operations.
4. **HTTP and security:** controllers and routers, routes, verbs, parameters, status, security, versions.
5. **Interactions:** Entity Actions and Perform Invocations, from endpoints, commands, queries and application-service operations alike.
6. **Opt-in rows,** with the drift engine, once a run's report has nothing left but type 1 candidates: the Services rows (`references/drift-engine.md` § "Opt-in rows"), then round the loop again.
7. **House rules,** with the drift engine: offer the type 1 candidates (§ "House rules").

**Reconcile, don't recreate.** On an empty designer every spec entry is created. Otherwise, match each spec entry to the element of the same name in the same folder, and its members by name (and parameter list, for overloads): update what differs, create what's missing, and move an element whose code moved rather than recreating it. Delete an element whose code is gone, after listing what in other designers points at it (an Integration Event Handler's invocation, a User Interface call) for the report. Leave the elements the Integration layer owns as they are: eventing packages, Messages, Integration Commands, Integration Event Handlers, Service Proxies, and their publish, send and subscription links.

With the drift engine, done when a run with the opt-in rows on reports nothing for the Services but the type 1 candidates the user didn't choose to build (under initialize-brown-field: nothing but the candidates you recorded). A `messaging/*` finding here is integration's: list it, don't fix it. Without it, done when the model matches the extraction and validates clean.

## Package and folders

Names, parameters, folders and packages follow `references/matching-the-code.md`: read it before the first script. **Folders follow the end of each type's namespace or directory:** `Application/Queries` for `eShop.Ordering.API.Application.Queries`. Only the tail is needed. Where names repeat (each feature's own `OrderDto`), take enough of it to tell them apart (`Orders/Models` and `Returns/Models`). Never a fixed scheme such as `DTOs` or `Services`.

## Contracts

- **DTOs are the endpoints' contracts:** what a controller, router, hub or socket takes, returns or pushes, and an external system's request and response shapes. Every one the layer's projects declare is modelled, with every enum they declare, whether a modelled endpoint reaches it or not. A library type used in a modelled signature (`Stream`, `Uri`, `IFormFile`, `dynamic`, `IActionResult` where it isn't unwrapped) is a Type-Definition. `optin/unmodelled.type` and `.exposed` report what's missed.
- **The internal layers' types are the Domain's Data Contracts,** modelled in the Domain designer: a type that isn't an entity and that application services, domain services and repositories pass between them, such as a result row or a "domain DTO". An application service's operations needn't take DTOs: type them with the Data Contract, entity or enum the code uses, and model no DTO of it.
- **One DTO per type the code declares,** named verbatim, in the folders of its namespace (§ "Package and folders"), so eShop Ordering's query `Order` sits apart from its Domain `Order`.
- **One DTO-Field per public property or field.** The engine reads both, so a DTO of public fields is modelled like any other. A positional record's parameters are its properties.
- **Type:** the type, whatever its spelling (`System.Guid`, `Int32`). Tick `isCollection` for any collection (`List<T>`, `IEnumerable<T>`, `T[]`, Java's `List`). **Is Nullable** as written (`T?`, `Nullable<T>`; in Java a boxed type, `Optional` or `@Nullable`). Reference types outside a nullable context state nothing, and are never findings.
- **Is Abstract** where the code says `abstract`. **Generalization** where a DTO derives another modelled DTO. Create it by the DTO Generalization's type id, never its name: `createAssociation("5ba12bbf-122f-4c3e-af3c-4a88dc554597", dto.id, baseDto.id)`. With `Intent.Modelers.Eventing` installed, the name `"Generalization"` resolves to the Eventing DTO's, which rejects a DTO, and no schema read lists the id.
- **Generic wrappers.** The code's own (`PaginatedItems<TEntity>` in eShop Catalog) is a DTO with generic types named as its type parameters, in order, referenced with type arguments (`PaginatedItems<CatalogItem>`): call `addGenericType("TEntity")` on the DTO first, then type a member with `setType({ name: "PaginatedItems", genericArgs: ["CatalogItem"] })`. A library's type is a Type-Definition of its bare name (`PagedList`, `IFormFile`, `Stream`), which matches any type arguments; one named as the code writes a closed type (`Dictionary<string, int>`) matches that text exactly.
- **Serialized names:** Serialization Settings (Naming Convention `Custom`, Custom Name) only on a member whose attribute sets one; a serializer-wide policy isn't stated on the member. **User decision: a value is modelled only where the code states it explicitly.**
- **Enums:** an application-layer enum is a Services `Enum`, every literal in the code's order, a value only where written (`Pending = 1`). A Domain enum is used directly.
- **A name modelled in more than one package:** set types by element id (`setType(el.getId())`); a name matching several elements fails the script.

## Commands and queries

- **One Command or Query per request type sent through a request framework,** named verbatim, its properties as DTO-Fields.
- **Its type is the request's result:** `IRequest<bool>` is `bool`; `IRequest`, `IRequest<Unit>` and Mediator's `ICommand` are no type; for Wolverine, what the handler returns. A list is its item type with `isCollection`. Nullability isn't compared.
- **Handlers aren't elements.** The engine checks each request has exactly one handler (MediatR's `IRequestHandler<X, R>`, Mediator's handler interfaces, the `Handle` method Wolverine discovers), through the code's own bases (`ICommand<T> : IRequest<T>`). Nor are validators, behaviours or mapping profiles.
- **No dispatcher, no Command.** A `*Command` class only passed to a service method (common in Java) is a DTO. Requests sent through a dispatcher no stock reader knows (a house `ICommandBus`, any Java CQRS) are still Commands: their `request.*` claims are `noRule`. Record one house-rule candidate for the dispatcher.
- **HTTP stays off requests.** An endpoint that sends a command is a Service Operation that takes the Command as its body parameter and invokes it.

## Services and operations

A Service is either of two kinds, modelled the same way:

- **Public:** a controller or Minimal API router. Endpoints call its operations directly, so each operation is an endpoint, with HTTP settings and security (§ "HTTP endpoints", § "Security") and its intent (§ "Interactions").
- **Internal:** an **application service**, a class in the business or application layer that endpoints or other services call, injected or created with `new`: `*BO`, `*Process`, `*Service`, `*Manager`, use-case classes. Every one is a Service, its public methods are Operations, and it has no HTTP settings, only its intent. Favour this over a Domain Service: a business class is the Domain's only where the code clearly separates it (a DDD domain service in the domain project, or a data-layer service composing repository calls), even when it sits in a folder named `Domain`.

**Never flatten through an application service.** When an endpoint calls one, the endpoint gets one `Perform Invocation` to that service's operation, and the service operation carries its own Entity Actions, proxy invocations and invocations of other services. Don't follow the endpoint through the service to the repository and hang the Entity Actions on the endpoint: the diagram then hides the layer a reviewer needs to see. For example, `OrdersController.Get` calls `new OrderManager(_context).GetOrders(customerId)`, which queries `Order`: `OrdersController.Get` has a Perform Invocation to `OrderManager.GetOrders`, and `OrderManager.GetOrders` has the Query Entity Action to `Order`.

- **One Service per application service, controller or Minimal API router,** named verbatim after its type. A class sharing its name with another system's client (an application service `Billing` beside a `Billing` proxy) is modelled as the Service, so the engine finds the right type for each. **With an interface, still the class:** `EmailOrderNotifier : IOrderNotifier` is Service `EmailOrderNotifier`, in the folders of its namespace, with the class's public methods as its operations and the class's parameter names: the class does the work its links describe, and the interface only declares it. Only an interface no class of the code's own implements (one a library makes at run time) is named after the interface without its `I`. Never the interface and its class as two Services.
- **One Operation per public method,** named verbatim; an overload is another Operation of the same name. A generic method, which no element can model, is left out (§ "What not to model").
- **Parameters: every one, in order.** The engine compares the whole list, names and types. Leave out only what the framework supplies: `CancellationToken` everywhere; on an endpoint also `[FromServices]`, `HttpContext`, `ILogger`, an interface (not `IFormFile`), a DbContext, and an `[AsParameters]` holder of services (eShop's `OrderServices`). An `[AsParameters]` holder of request data (`PaginationRequest`) is one Parameter of its DTO.
- **Defaults:** a Parameter's Value only where the code writes one, exactly as written, quotes included (`10`, `"Default"`, `null`).
- **Return type:** unwrapped from `Task` and `ValueTask` (a bare `Task` is no type), with collection and Is Nullable as written.

## HTTP endpoints

HTTP lives only on a Service's Operations. In a Service with `Http Service Settings` or any `Http Settings`, each Operation is checked as an endpoint (with Http Settings) or as a method the code doesn't map (without). So every mapped action gets Http Settings, and a router's mapping method (`MapOrdersApiV1`) isn't modelled.

| Code | Service | Operation |
| --- | --- | --- |
| Minimal API: a static class whose method maps handlers (`OrdersApi`) | that class | each handler method; a lambda by its `.WithName`, else by verb and route |
| `[ApiController]`, `ControllerBase`, Web API 2 `ApiController` | the controller | each action |
| Spring `@RestController` | the controller (`OrdersController`) | each handler method |

- **Service Route** (`Http Service Settings`): the prefix the router or controller states itself: `MapGroup("api/orders")`, `[Route("api/[controller]")]` resolved (`api/orders`), `[RoutePrefix]`, `@RequestMapping("/api/orders")`. A router mapping onto a group its caller made states none: leave it empty and give each Operation its full route. Several groups on one prefix (Catalog's v1 and v2) are one Service.
- **Verb**, always. **Route:** the endpoint's own pattern: `MapGet("{orderId:int}", …)` is `{orderId}`. Slashes, case and constraints don't count; parameter names, positions and `?` do. A bare `[HttpGet]` gets no Route. A Web API 2 action with no `[Route]` takes the conventional `MapHttpRoute` route, absolutely: `~/api/Policies`.
- **Success Response Code** only where the code states the status, by a result (`Ok(…)`, `TypedResults.Created`, `NoContent()`, `ResponseEntity.noContent()`), a status value (`StatusCode(HttpStatusCode.NoContent)`) or `@ResponseStatus`: `Created` is `201 (Created)`. A plain returned value states none: leave it unset.
- **Return type:** what a success carries. `Task<Results<Ok<Order>, NotFound>>` is `Order`; `Results<Ok, BadRequest<string>>` no type; a file result `Stream`; `ResponseEntity<OrderDto>` `OrderDto`. For `ActionResult<OrderDto>`, or `IActionResult` returning `Ok(dto)`, model the DTO; a finding that the code returns `ActionResult<OrderDto>` is the stock reader not unwrapping it: an engine bug (report it; a type 1 candidate meanwhile). An anonymous object (`Ok(new { id, status })`, `Json(new { success = true })`) is `object`, whatever its shape: never a DTO made up for it.
- **Parameter Settings Source. User decision: a parameter's source is where ASP.NET binds it,** attribute or not, so the diagram shows it. On every endpoint Parameter: a name in the route template is `From Route`; `[FromHeader]` `From Header`; a simple type (primitive, `string`, `Guid`, date, enum) `From Query`; a form file `From Form`; any other type `From Body`. Leave `Default` for a complex type on an MVC controller without `[ApiController]` (unreadable), and for an unannotated Spring parameter (Spring's source is its `@PathVariable`, `@RequestParam`, `@RequestBody` or `@RequestHeader` alone).
- **Header Name, Query String Name** only when the attribute names one: `[FromHeader(Name = "x-requestid")]`.

**Example.** eShop Ordering's `CancelOrderAsync` is an Operation of Service `OrdersApi` (Route `api/orders`, `Secured`): `PUT`, `cancel`, `200 (Ok)` (it returns `TypedResults.Ok()`); `requestId: guid` (`From Header`, `x-requestid`) and `command: CancelOrderCommand` (`From Body`); no type, as its success carries nothing; a Perform Invocation to Command `CancelOrderCommand`.

## Security

- **`Secured`** for `[Authorize]`, `RequireAuthorization()`, `@PreAuthorize("hasRole('ADMIN')")` or `isAuthenticated()`, `@Secured`, `@RolesAllowed`, and a gRPC method that rejects a caller who isn't authenticated (`throw new RpcException(new Status(StatusCode.Unauthenticated, ...))`, itself or through a helper of its class). **`Unsecured`** for `[AllowAnonymous]`, `AllowAnonymous()`, `@PermitAll`, `permitAll()`.
- **Roles and Policy** as text, comma-separated, constants resolved to their values (`Permissions.RoleAdmin` is `Admin`; Spring drops `ROLE_`). Use the text properties, not Policy elements.
- **Where:** the Operation for the endpoint's own; the Service for the controller's (or a base controller's), a group's, or one chained on the router's mapping call (`orders.MapOrdersApiV1().RequireAuthorization()` in Program.cs secures all of `OrdersApi`). The engine reads the Operation's, else its Service's: never a package, folder or Command. A gRPC service's rpcs are Operations like any other: `MapGrpcService<BasketService>().RequireAuthorization()` secures the whole Service. A global policy (the fallback policy, a global `AuthorizeFilter`, `MapControllers().RequireAuthorization()`) secures every endpoint that says nothing itself: model those endpoints `Secured`.
- **Every endpoint's security is checked:** with neither stereotype on it or its Service, the model says the code secures nothing. In ASP.NET Core `[AllowAnonymous]` anywhere wins; in Spring a method's annotation overrides its class's.
- **Custom attributes:** one deriving from `AuthorizeAttribute` is read. One that doesn't, or roles from configuration, can't be verified yet: model what the code means, and it is a type 1 candidate.

## API versions

- `Api Version Settings` with Applicable Versions on the Service for its groups' or controller's versions (`HasApiVersion(1, 0)`, `[ApiVersion("1.0")]`), and on an Operation for its own `MapToApiVersion`. `1`, `v1` and `1.0` match.
- **Always model the versions, whatever the code reads them from.** Where the Service's Route puts `{version}` says how a request gives it, and the engine checks that:
  - **In the URL** (`UrlSegmentApiVersionReader`, or `{version:apiVersion}` in a route): `{version}` in the Route's path where the code has it, `api/v{version}/orders`.
  - **In the query string under Asp.Versioning's default name** (no `ApiVersionReader` set, or `new QueryStringApiVersionReader()`; eShop's `?api-version=1.0`): `api/orders?api-version={version}`. Nothing is claimed about it, as it is the default.
  - **In the query string under a name of the code's own** (`new QueryStringApiVersionReader("version")`): `api/orders?version={version}`.
  - **In a header or media type:** `{version}` stays out of the path. Write the Route with `?api-version={version}`, and say which header in the Service's comment.
- **Groups or controllers of different versions on one route:** Api Version Settings on each Operation, with the versions of the group that maps it. eShop's Catalog maps `api/catalog` three times, `HasApiVersion(1, 0)`, `HasApiVersion(2, 0)` and both, so `GetAllItemsV1` is `1.0`, `GetAllItems` `2.0` and `GetItemById` `1.0, 2.0`. The designer reports two Operations with one verb and route as a "Duplicate rest route" unless both are versioned with no version in common, so leaving versions off a v1/v2 pair is a designer error as well as drift.
- **The designer puts `{version}/` in the Route's path when the Route has no `{version}`.** So set the Route after applying Api Version Settings, and read it back. A query string isn't part of a route: `api/orders?api-version={version}` is checked as `api/orders`.

## Interactions

Model the **intent** of each command, query and operation, endpoint or internal: what it is for, as links from it. Not every call it makes. A Command's or Query's links are read from its handler.

**User decision: intent is for a reviewer, not a call graph.** For each call, ask whether it does the operation's job or only feeds it:

- **It does the job: draw it.** The entities the operation creates, updates or deletes; the operations, commands and proxies it hands its work to; the notices it sends or records for people (`NotifyCustomer`, an insert of a user notification).
- **It only feeds the job: no link.** Lookups and reads that fetch what the operation needs to do its work (a code to an id, a setting, a lookup value, a calendar or trading-time check, an entity loaded to validate against), validation and role checks, formatting and calculation, logging, auditing, caching, transactions and unit-of-work calls, exception and response helpers.
- **A read is the job only when reading is the whole operation:** a get, a list, a search. Then it gets its Query Entity Action, or its Perform Invocation to the operation that does the read.

For example, `OrderManager.PlaceOrder` calls `Catalog.GetProductByCode` and `Settings.GetTaxRate` to price the order, creates the `Order`, and calls `Notifications.NotifyCustomer`. It gets one Create Entity Action to `Order` and one Perform Invocation to `NotifyCustomer`; the two lookups get nothing. `CatalogController.GetProduct`, whose whole job is to return `Catalog.GetProductByCode`'s result, gets a Perform Invocation to it.

| What the operation does as its job | Link | Target |
| --- | --- | --- |
| Constructs a new entity and adds it (`new Order(...)`) | `Create Entity Action` | the Domain class; for an added child (`OrderItem`), the child |
| Loads an entity and changes it (its own method, a property set) | `Update Entity Action` | the class, or its Operation when the change must go through it (`SetShippedStatus`) |
| `Delete…` or `Remove…` of it, or removes a child from its owner | `Delete Entity Action` | that class; a soft delete (sets a flag, saves) is an Update |
| Reads it, and reading is the whole operation | `Query Entity Action` | the class |
| Hands part of its job to an application service, domain service or repository operation | `Perform Invocation` | that Operation, never what it calls in turn |
| Sends a command or query (`Send(new CreateOrderCommand(...))`, also through a local, a helper or a wrapper such as `IdentifiedCommand<X, bool>`) | `Perform Invocation` | that Command or Query |

- **No entities?** Where the Domain has none (stored-procedure or Dapper data access), the job is done through repository operations: a Perform Invocation to the Repository Operation that creates, changes or deletes (`OrderQueries.spInsertOrder`), or to the one whose read is the whole operation. Never to one that only feeds the job (`spGetLookupByCode`).
- **Don't add what an intent implies.** An update reads first, so Update alone is enough; cancelling an order that also voids its payment inside the aggregate is one Update to `Order`.
- **Invoke, don't repeat.** An endpoint that sends `CreateOrderCommand` has one Perform Invocation; the Command carries its handler's Entity Actions.
- **The target must be modelled;** if it isn't, draw nothing and list it. A projection (payments read through orders) targets the primary entity.
- **An application service is always modelled, but not every call to it is drawn.** A lookup method on an application service (`LookupValues.GetByName`) is a lookup like any other.
- **When unsure, apply the test above; don't ask.** A call that only feeds the job is left off. List what you left off by category, with call counts, in the report. Contradicted on the baseline means drawn wrong, unless the code does it through a path no stock reader follows (SQL written in the operation itself, a house unit of work naming no entity type): a house-rule candidate.
- **User decision: no mappings.** `Perform Invocation` adds a partial `Invocation Mapping` anyway: delete it at once (`assoc.getAdvancedMapping("Invocation Mapping")?.delete()`). An `Update Entity Action` on a parameterless Operation adds a key parameter: delete it, as the parameter list is compared whole.
- Publishing, sending and service-proxy calls are drawn by the Integration layer. A Query Entity Action's target multiplicity isn't checked.

## What not to model

- **The old system's stereotypes. User decision:** File Config, Type, Operation, Property and Async Configuration, Collection Type, and the rest the Guardrails Contracts modules brought.
- **What the code doesn't put there:** HTTP, parameter or security stereotypes on a Command, Query, DTO-Field, folder or package. The code states them on its endpoints, so they are modelled there.
- **Shapes no construct expresses:** generic methods (`Task<T> GetAsync<T>(…)`), extension methods, explicit interface implementations, a `struct` DTO. Leave them out and list them. An opt-in finding for one is an engine bug (`references/drift-engine.md` § "Opt-in rows"), never an Exception.

Everything else the code states is modelled, whether the engine reads it yet or not: OpenAPI Settings where the code names or documents an endpoint for OpenAPI (`.WithName`, `.WithSummary`, `[EndpointSummary]`), Return Type Mediatype where it fixes the media type (`[Produces("application/json")]`), a DTO-Field's Value where it initialises a default (`public int PageSize { get; set; } = 10;`). Roles and Policy go in the Secured stereotype's text properties, which the engine reads, rather than Policy elements. These are members and DTO shapes only: a whole type of plumbing the code sends requests through, such as eShop's generic `IdentifiedCommand<T, R>` idempotency wrapper (the engine reads a Perform Invocation through it to the command), is left out on purpose, so `optin/unmodelled.type` gets an Exception for it with that reason, as its `IdentifiedCommandHandler`s do.

## House rules

House rules come in two types, both built by the **create-house-rules** skill (by name where the host lists it, else `<skills folder>/create-house-rules/SKILL.md`).

**Type 1, offered.** With the drift engine, once the model says what the code says, what's left in the report is something the standard designers state and the engine can't check yet (`references/drift-engine.md` § "When the model already says what the code says"): a construct no pack reads (an OpenAPI setting), code no stock reader handles (a house dispatcher, a permission attribute, FastEndpoints, NestJS), or a stock reader misreading the code. Offer to build them, in one `ask_user_question`: `multiSelect`, one option per concern (create-house-rules § 1 groups them), up to four per question and more questions in the same call, each saying what it would check, one example from the code and its size, with building them all recommended. Build the chosen ones with create-house-rules, all in one pass into the repository's one house module, then rerun. A candidate not chosen stays modelled, and its findings stay in the report: list them, and say create-house-rules builds them whenever the user wants. Report each engine bug for the Intent team as well.

**Type 2, listed.** A fact no construct of the standard designers states (an endpoint's rate limit, a cached operation, a scheduled job) is left out of the model. List each kind with one example in the report, and say a custom module can add the construct and its drift rules when the user asks: create-house-rules builds it, then this skill's next run models it.

**Under initialize-brown-field:** neither offer nor build. Record each type 1 candidate in the report (the claim and element, the file and line, a one-line example, the override it needs) and list the type 2 facts: its phase 7 offers them for every application at once.

## Diagrams

Skip this section when the brief that runs this skill says another layer still adds to this designer: the diagrams are drawn once that layer is modelled, so every line is laid out once. Otherwise, read `references/diagrams.md` § "Areas are features, never chunks", § "Place diagrams by script", § "How the designers behave" and § "Services designer", and do what they say, with `scripts/place-diagram.js` and `scripts/services-area-layout.js`, for the areas the model changed: lay out each area diagram whose elements or lines were added or deleted again, and give a new area its own diagram. Leave the other diagrams as they are. **User decision:** no all-in-one diagrams, and service-to-service lines on the right-hand side of the service.

## Finish

- **Validation:** `getDesignerValidationErrors` on the Services designer is clean, and the designer is saved.
- **With the drift engine,** a final SF run with the Services' opt-in rows on reports nothing for the Services but the type 1 candidates not chosen (under initialize-brown-field: nothing but the candidates you recorded).
- **No code changed:** `git status --short` shows nothing outside the Intent solution folder (the house module's `<SolutionName>.Modules.HouseRules` folder included) and, with the drift engine, its drift-report AI rule.
- **`PROGRESS.md`,** if the solution has one: update the Services' row and lists, and append the report.
- **Message:** a few lines: the modules installed; what changed, per element type (created, updated, deleted); whether the model is checked (the run's result) or unchecked (no drift engine); the house module and each concern it checks, the type 1 candidates not built, and the type 2 facts left out; each engine bug reported; each Exception added, with its reason; what was left off the intent links, by category; elements of other designers that pointed at deleted Services elements, if any; and the diagrams redrawn.
