---
description: Model, redo or revise an application's User Interface designer from its existing front-end code, in any framework, without changing the code - pages, layouts, components, stores, API clients and what each renders, uses, navigates to and calls, with Shell, Screen Map, feature and shared-state diagrams. With the drift engine installed it checks the model against the code and offers house rules for what the engine can't check yet. Use when asked to reverse-engineer, model or refresh the UI or front end from existing code, or on /reverse-engineer-ui.
short-description: "Model, redo or revise the User Interface designer from existing front-end code, any framework; checked by the drift engine, with house rules offered for its gaps; no code changed."
argument-hint: "[application, or folders to model]"
intent-updates: automatic
requiredTools:
  - get_applications
  - run_solution_query
  - ask_user_question
  - create_application
  - update_application_settings
  - install_or_update_modules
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

# Reverse-engineer the User Interface

**Goal.** One application's User Interface designer describes its front end as it is: the layouts and their regions, the pages and their routes, dialogs and components with what a parent sets and handles on them, the stores, view models, UI services, utilities, behaviours and background processes, the app events they raise and handle, the API clients with the contracts they carry, and what each of them renders, uses, navigates to, opens and calls, down to the backend operation each API call reaches, drawn on diagrams that each answer one question: a Shell per layout, a Screen Map, one per feature, and Shared State for the stores several areas use. **The code is never written:** this skill changes the model, installs the UI's modelling modules (§ "Modules"), and with the drift engine builds the house rules the user chooses into the repository's house module, which only checks. Whatever else the application has installed is left as it is.

**User decision: the model is never limited by what the drift engine reads.** Model everything the code has, in any front-end framework, with the standard designer's constructs. What the engine can't check yet is a type 1 house rule, offered once the layer is modelled (§ "House rules"), never a reason to leave something out. The engine guidance below is there to take advantage of, not a limit.

**Checked when the drift engine is there.** With `Intent.Common.DriftEngine` installed, each Software Factory (SF) run checks the model against the code, and the skill fixes what the model says wrong until a run with the UI's opt-in rows on reports nothing but what the engine can't check yet, then offers the house rules for that. Without it, the skill models from the code and runs no SF: the model is drawn but unchecked, and the report says so.

**Run on its own or by initialize-brown-field's phase 5,** it does the same work. That skill's brief says only what differs: no questions, its own report, and house-rule candidates recorded for its phase 7 rather than offered.

**Load first:** scripting-the-model, exploring-the-model and changing-the-model, and generating-and-applying-code when the drift engine is installed; this skill doesn't repeat their API. Call `get_designer_rules` for the User Interface designer in an earlier response than its first `run_designer_script`. Its rules are written for designing a new front end. Where one asks for more than the code has (a call for every backend operation a page might need, `[Bindable]` on every input, a behavioural comment on every element), this skill wins: the model states what the code does, and only that.

**References** are shared by these skills, which always ship together, and live in initialize-brown-field's folder: `<skills folder>/initialize-brown-field/`, `<skills folder>` being the folder this skill's folder sits in. Every `references/` and `scripts/` path below is there:

- `references/extraction.md`: read-only sub-agents and extractor scripts;
- `references/matching-the-code.md`: names, folders and packages, so each element matches its code first time. Read it before the first script;
- `references/drift-engine.md`: scope, the loop, opt-in rows, house-rule candidates. Only when the drift engine is installed;
- `references/diagrams.md` § "Areas are features, never chunks", § "Place diagrams by script", § "How the designers behave" and § "User Interface designer", with `scripts/place-diagram.js` and `scripts/ui-diagram-layout.js`, for § "Diagrams";
- `references/gotchas.md`: only when a tool call misbehaves.

**Model the backend first** when the front end calls one in this solution: each Proxy Operation links to the backend operation it reaches, so that application's Services designer must be modelled and saved (the reverse-engineer-services skill). Revising the UI alone leaves the backend as it is. A Proxy Operation whose backend operation isn't modelled yet gets an HTTP Request instead (§ "API clients") and is listed, so a later run swaps it for the link.

## Any front end

Every front end is modelled with the same constructs, whatever its framework: Vue, React (TypeScript or JavaScript, `.tsx` and `.jsx`), Blazor, Angular, Svelte, Razor Pages and MVC views, server-rendered templates, a desktop or mobile UI. A screen is a Page, a reusable piece a Component, shared state a Store, an API client a Proxy, in every one of them. The rules below give each stack's code as examples; for another stack, model what its code does the same way.

**What the stock readers read today,** to take advantage of (the rest is § "House rules"):

| Stack | Read |
| --- | --- |
| Vue 3 | `.vue` single-file components, vue-router records, Pinia stores and whether they persist, TypeScript or JavaScript modules |
| React | function components (also through `memo` or `forwardRef`) and class components (`propTypes`, `this.props`, constructor state) in `.tsx`, `.jsx`, `.ts` or `.js`, react-router routes as objects or `<Route>` elements, Redux Toolkit `createSlice` and Zustand stores and whether they persist |
| Blazor | `.razor` components with their `.razor.cs`, `@page` routes, `[Authorize]`, `<SectionOutlet>` regions, injected state classes, JS interop behaviours |
| ASP.NET Core MVC views and Razor Pages | `.cshtml` layouts, pages, partials and view components, `RenderSection` regions, conventional and attribute routes, links, forms, `@inject` |
| .NET MAUI | XAML views with their code-behind: Shell layouts with their items as regions and entries, pages, popups as dialogs, `GoToAsync` navigation, `[QueryProperty]` and `BindableProperty` members, stores persisted in `Preferences` or `SecureStorage` |
| CommunityToolkit.Mvvm | app events a messenger sends and registers for, in any C# UI |
| Angular | `@Component` classes with their templates (`templateUrl` or inline), components rendered by their `selector`, `provideRouter` route tables through `children`, `loadChildren` and redirects, route `title`s, `<router-outlet>` layouts, dialogs CDK's `Dialog` or Material's `MatDialog` opens, inputs the router binds (`withComponentInputBinding()`), `model()` bindings, `routerLink` and `router.navigate` links, calls through `inject()`ed services, `httpResource` |
| Jinja, with FastAPI | templates in the folder the Python declares (`Jinja2Templates(directory=...)`, Flask's `templates`) or that a render call names: `{% extends %}` layouts, `{% block %}` regions, pages routed by the GET operation that renders them, `url_for` links, forms, `<script src>`, a script's `fetch` |
| API clients | TypeScript or JavaScript requests over `fetch`, `$fetch`, `ofetch`, axios (also an `axios.create()` instance), ky, Angular's `HttpClient` or `httpResource`, through the code's own helpers, with the Base URL they start with; C# over `HttpClient` or a generated gRPC client |

Not read yet: Svelte's components and routes, file-system routes (Next.js, Remix), WPF, WinUI and Avalonia views beyond their XAML, other server-rendered templates, React Context stores, RTK Query and react-query endpoints, Vue's, React's and Angular's guards as Secured, React's placement points (`children`, render props, `<Outlet />`), which component a Vue, React or Blazor app opens as a dialog, and event buses outside CommunityToolkit.Mvvm. Model them like the rest: the engine's findings on them are type 1 house-rule candidates.

An `.html` file is read only where code says which framework it is: Angular's `templateUrl`, or Jinja's declared templates folder. One no code names, such as an app's host `index.html` or a static page, is a `scope/unread` finding: take it out of the Drift Scope with a reason when it isn't the design, or record it as a type 1 candidate when it is a template of a framework the engine doesn't read (`references/drift-engine.md` § "Files nothing reads").

**JavaScript states no types.** Type each `.js` or `.jsx` member with what the code says about it: a JSDoc `@type` or `@param`, its `propTypes`, a default value, how it is used. The engine compares a type only where the code declares one, so a type the code leaves out (every JavaScript one, and a TypeScript one left to inference, as `useState(1)` or `input(true)`) is counted as not stated in the SF log, never a finding, and a JavaScript function's parameters are checked by name. Is Nullable is the same: where the code doesn't state nullability (JavaScript, TypeScript without `strict` or `strictNullChecks`, C# outside a nullable context), it is counted as not stated.

## Before you start

1. **The application:** the one the user named, else the one with a User Interface designer, else the one whose output holds the front end (`get_applications`). With several and no name, ask which.
2. **What's installed** (`listInstalledModules`): install the § "Modules" the code needs that are missing, and note whether `Intent.Common.DriftEngine` is there. Nothing else installed matters to this skill, and none of it is removed or changed.
3. **A 1.x designer with a model:** `Intent.Modelers.UI` below 2.0.0 and elements in its designer. Stop and say so: moving a 1.x model onto 2.0.0 is the module's own upgrade ("Upgrading from 1.x" in its README), which changes element types this skill doesn't convert. With 1.x installed and the designer empty, update the module and carry on.
4. **What's modelled already:** read the User Interface designer's packages and elements; § "Order of work" reconciles the code with them.
5. **With the drift engine installed** and a UI already modelled, run the SF once before changing anything and read its report (`references/drift-engine.md`): its findings say what is drawn wrong, and with the UI's opt-in rows on, what is missing.
6. **Read `PROGRESS.md`** beside the `.isln`, if there is one.

**No questions:** model the whole front end, or the folders the user named. Where a rule leaves a choice, take the one it recommends.

**Redo and revise are the same work.** Extract the code again, whole or the folders named, and reconcile the model with it (§ "Order of work"): create what the code has and the model lacks, fix what differs, delete what the code no longer has, and redraw the links from the extraction. Never delete the designer's elements to start again: the diagrams and the links file point at element ids, and a fresh element loses them.

## Modules

Designer and metadata modules only, none writes code. Install those that aren't installed (working-with-modules), each at its latest version, prereleases included: pass `install_or_update_modules` the highest version `searchAvailableModules('<id>', { includePrerelease: true })` returns, since without a version it takes the latest stable one. One at a time, every designer saved first, before any script: an install reloads the designers and drops unsaved edits. Say in the report what was installed.

| Module | Install when |
| --- | --- |
| `Intent.Modelers.UI` 2.0.0 or later | always, for this layer. None at 2.0.0 or later: stop and report "UI not modelled: Intent.Modelers.UI 2.0.0 isn't available". |

Install nothing else for the model: never `Intent.Modelers.UI.Core` or `Intent.Modelers.UI.ServiceProxies` (1.x's widgets and Service Proxy, which 2.0.0 doesn't use), a module that generates UI code (`Intent.Blazor`, `Intent.Angular`, `Intent.React` or their component libraries), `Intent.UI.Guardrails.Contracts` or `Intent.Common.Drift`, nor the drift engine itself. House modules are § "House rules"'s.

**Check the designer before the first script.** Run `getDesignerSchema()` and `getStereotypeDefinitions()` on the User Interface designer and expect the element types, associations and stereotypes of § "Constructs", spelled so. A prerelease can change: if one differs, use the designer's own, and say so in the report.

## Constructs

Model the code with these. The last column says what the stock engine checks today; "house rule" means a type 1 house rule teaches it (§ "House rules").

| Construct | The code it describes | Engine today |
| --- | --- | --- |
| `Layout` | the app shell or window that hosts the routed content (`<RouterView>`, `<Outlet />`, `LayoutComponentBase`, `<router-outlet>`) | checked |
| `Region` | a named placement point in a layout, page, dialog or component (§ "Elements") | Blazor, MVC, MAUI, Jinja, Vue and Angular checked; React house rule |
| `Page`, with the `Page` stereotype's Route and Title | a screen a route mounts | checked |
| `Dialog` | a component the code opens as a modal or overlay | a MAUI popup and an Angular CDK or Material dialog checked; elsewhere its kind is `noRule`: house rule |
| `Component` | any other reusable piece of UI | checked |
| `Store`, with `Persisted` | state the UI shares; Persisted when it is saved and restored | checked |
| `View Model` | a stateful class one element creates for its own use | checked |
| `UI Service`, `Utility`, `Behaviour` | reusable client logic, pure helpers, behaviour attached to an element | checked |
| `Background Process` | code running in its own context: a web or service worker, an Electron main process | house rule |
| `App Event`, with `Publishes` and `Subscribes` | an app-wide message and who raises and handles it | checked as a class of its name; Publishes and Subscribes through a CommunityToolkit.Mvvm messenger, else house rule |
| `Proxy`, `Proxy Operation`, `Parameter`, with `Base URL` and `HTTP Request` | an API client, its methods, the base URL and request each sends | checked (a C# client's Base URL from its `AddHttpClient<T>`/`AddGrpcClient<T>` registration) |
| `Contract`, `Enum`, `Enum-Literal` | the front end's own data types | checked |
| `Property`, `Event Emitter`, with `[Route Parameter]`, `[Query Parameter]`, `[Bindable]` | what a parent sets and handles; a page's route and query values; a store's state | checked |
| `Secured` (Roles, Policy) | a screen only a signed-in user, a role or a policy may open | Blazor and Razor Pages checked; Vue, React and Angular house rule |
| `Implementation` Path | where a file isn't named for its element | checked |
| `Composition` (with `Entry`), `Uses`, `Navigation`, `Show Dialog`, `Call Service Operation Action` | what an element renders, depends on, navigates to, opens and calls (§ "Links") | checked; Entry MAUI checked, elsewhere house rule |
| `Folder`, `Diagram`, `Comment`, `Type-Definition` | | nothing to check |

- **User decision: no Component Operations.** Leave them out; draw a link from the element itself.
- **Facts no standard construct states** are left out and listed in the report (type 2, § "House rules"): a UI element's `[AllowAnonymous]`, which the designer's Secured has no opposite for, a component's route guard of the code's own.
- **User decision: names verbatim.** A component by its file, function or class name (`CartPage`), a prop as the code declares it (`imageUrl`, `Item`), a client method as written (`getProductById`), a module by its file name (`cart`, `format`), an event by the name the code raises it under. If the designer renames one, rename it back.
- **User decision: a value is modelled only where the code states it explicitly.** No Title for a computed title, no Roles the code doesn't write, no Base URL read from configuration, no Implementation Path where the file is where the name and folders put it.
- **User decision: the Guardrails stereotypes belong to the old system.** Never apply one.

## Extract the code

Extract as `references/extraction.md` § "Extract with scripts" says. In a stack the engine's parsers read, the code-facts file holds the front end's types: each component as a `component` type with its props, emits, state and functions, each store and module, each client method with the calls in its body (with what they resolve to), and each file's imports. It doesn't hold markup: read tags and link attributes with a script of your own over the component files (`.vue`, `.tsx`, `.jsx`, `.razor`, `.cshtml`, `.xaml`, Jinja, Angular's and Svelte's templates). In any other stack, plan an extractor, as that file says. Use read-only sub-agents (`references/extraction.md` § "Read-only sub-agents") only for what a script can't settle: which components the code opens as dialogs, links whose path is computed, guards, event buses, and the `U` lines below. Model the whole front end in one go and check it with the drift engine only once it is all modelled. The spec's format, names and types verbatim:

```text
Route   | file:line | path as written | component | parent route | title literal or - | guard or -
Element | Layout|Region|Page|Dialog|Component|Store|View Model|UI Service|Utility|Behaviour|Background Process|App Event|Proxy|Contract|Enum | name | file | folders | security: roles, policy, or - | persisted? | base URL literal
Member  | owner | Property|Event Emitter|Proxy Operation|Literal | name | type as written | route-param? query-param? bindable? | parameters: name: Type
Link    | source | Composition|Uses|Navigation|ShowDialog|Publishes|Subscribes|Call | target | file:line | entry: label, icon, shortcut, key literals
Request | proxy.operation | VERB | path as sent, base URL and query string dropped | file:line
U       | what | file:line | why a stock reader may not follow it (a house URL helper, a computed link, a guard, how a dialog opens, an event bus)
```

## Order of work

After each step validate (`getDesignerValidationErrors`) and save (`saveOnSuccess: true`): the engine reads the saved model. With the drift engine, check the front end once steps 1 to 7 are all modelled, never a step at a time: go round the loop in `references/drift-engine.md` (run the SF, read the report, make the model say what the code says).

1. **Package and references:** the package (§ "Package and folders"), a reference to `Intent.Common.Types`, and a reference to each backend's Services package (§ "API clients").
2. **Contracts and enums.**
3. **API clients:** proxies, their operations, and each operation's backend link or HTTP Request.
4. **App events,** with their payloads.
5. **Stores, view models, UI services, utilities, behaviours and background processes,** with their Properties.
6. **Layouts with their regions, pages, dialogs and components,** with their Properties and Event Emitters.
7. **Links:** Composition, Uses, Navigation, Show Dialog, Publishes, Subscribes, and the calls.
8. **Opt-in rows,** with the drift engine, once a run's report has nothing left but type 1 candidates (§ "Opt-in rows"), then round the loop again.
9. **House rules,** with the drift engine: offer the type 1 candidates (§ "House rules").

**Reconcile, don't recreate.** On an empty designer every spec entry is created. Otherwise, match each spec entry to the element of the same name in the same folder, and its members by name: update what differs, create what's missing, and move an element whose code moved rather than recreating it. Delete an element whose code is gone.

**Done** with the drift engine when a run with the opt-in rows on reports nothing but the type 1 candidates the user didn't choose to build (under initialize-brown-field, nothing but the candidates you recorded). Without it, when the model matches the extraction and validates clean.

## Package and folders

- **One package per front end,** named for its deployable (`WebApp`, `Storefront`), or the existing User Interface package.
- **Folders mirror the code's** below the source root, named as on disk: `src/pages/CartPage.vue` in `pages`; `Components/Pages/Cart/CartPage.razor` in `Components` › `Pages` › `Cart`. An element's own folder is compared with its file's folder (`references/matching-the-code.md` § 3): that tells two `Header` components apart, and says where a store, service, utility or proxy file is looked for.
- **Implementation Path** only where the file isn't named for the element: the Proxy `api` in `src/api/client.ts`. Any ending of the path will do (`api/client.ts`). A C# element is the type of its name, so Blazor never needs one. Owned Files stays empty.
- **Code outside this application's scope isn't modelled here,** such as a shared component library another application models. List it.

## Elements

- **Page:** a component a route mounts. Its **Route** in the designer's syntax, starting with `/`: a vue-router or react-router path with `:id` as `{id}` and a child route's path joined to its parent's (an index route is its parent's path); Blazor's `@page` text (`/item/{itemId:int}`), whose constraints are ignored but whose parameter names aren't; an Angular `Routes` entry; a file-system route as its file's path gives it (`app/products/[id]/page.tsx` is `/products/{id}`). Several routes go comma-separated. The designer may fill in a default Route: replace it with the code's, or clear it where no route mounts the page.
- **Title,** only from literal text: `<PageTitle>Shopping Bag | Shop</PageTitle>`, `meta: { title: 'Cart' }`, `document.title = 'Cart'`, `useTitle('Cart')`, `useHead({ title: 'Cart' })`, React 19's `<title>`, Angular's route `title`. eShop's `<PageTitle>@item.Name | Shop</PageTitle>` is computed: no Title.
- **Layout:** the app shell that hosts the routed content: Vue's `App.vue` or a layout component holding `<RouterView>`, a React component rendering `<Outlet />`, Blazor's `MainLayout`, Angular's component holding `<router-outlet>`. A component mounted only by routes with children and rendering the outlet is a layout, not a page.
- **Region:** where a layout, page, dialog or component has more than one placement point for content others supply, one Region per point, named as the code names it: vue-router's `<RouterView name="sidebar">`, a named `<slot name="toolbar">`, Angular's `<router-outlet name="aux">` and `<ng-content select="...">` (named by what the select names: `[slot=footer]` and `.footer` are `footer`), Blazor's `<SectionOutlet SectionName="toolbar">`. Beside named ones, the unnamed one (a bare `<slot />` or `<ng-content />`) is a Region too, under any name no placement point has (`default`). Compose into each the components, pages or dialogs it shows. A single unnamed outlet is no Region: what its routes mount is the layout's.
- **Dialog:** a component the code opens as one (`DialogService.ShowAsync<RemoveItemDialog>(...)`, a modal rendered behind a flag). Model it as a Dialog, because it is one.
- **Component:** any other component, one element however many places render it. Shared chrome (a header, a footer) is a component its layout renders, not part of every page. A component's own props type (`interface ProductCardProps`) isn't a Contract: its members are the component's Properties.
- **Store:** state the UI shares: a Pinia `defineStore`, a Redux Toolkit slice, a Zustand store, an NgRx store, a React Context provider holding state, a Blazor state class components inject (eShop's `BasketState`). Named by its file (`cart` for `stores/cart.ts`); a Pinia store may also be named by its `defineStore` id. **Persisted** where the code saves and restores its state (`persist: true`, Zustand's `persist(...)`, redux-persist, its own `localStorage` sync), with where and at what scope in its comment.
- **View Model:** a stateful class one element creates for its own use rather than injecting or sharing it: `new OrderFormModel()` in a component, a presenter, a tree node, the state behind a control.
- **UI Service:** reusable client logic with no UI of its own: a Vue composable, a React hook, an Angular `@Injectable` service, an injectable C# service, that isn't a store or an API client (`useAuth`, `theme.ts`).
- **Utility:** pure helper functions (`utils/format.ts`). **Behaviour:** behaviour attached to an element that renders nothing itself: a Vue or Angular directive, a Svelte action, a hook bound to a ref.
- **Background Process:** code running in its own execution context that exchanges messages with the UI: a web worker (`new Worker('./sync.worker.ts')`), a service worker, an Electron main process, a Tauri backend. Comment what starts it and how long it lives.
- **App Event:** an app-wide message that elements raise and handle without being parent and child: an event bus (`emitter.emit('cart-updated', cart)`, mitt), an RxJS `Subject`, a `CustomEvent` on `window`, a `BroadcastChannel`, a worker's `postMessage` channel, a Redux action other slices or listeners react to. One per message, named as the code raises it, with a Property per field of its payload. Comment when it is raised.
- **Contract:** each type the front end declares for its data, as an interface, an object type alias, a class or a record, with its Properties.
- **Enum:** a real `enum`, and a string-literal union (`type SortOrder = 'name' | 'price'`, also with `| null`, which makes what it types nullable), or a constant object's values (`type Role = (typeof ROLES)[keyof typeof ROLES]`), every literal in the code's order.
- **A literal type is its primitive:** `lang: 'en'` and `type: 'SIZE' | 'TOPPING'` are `string` Properties, a union of object types (`{ valid: true; code: string } | { valid: false; message: string }`) a Contract with every branch's Properties, nullable where a branch lacks one. Model the less precise type; the engine verifies it, so it is never a type 2 fact.

## Members

- **A component's, dialog's or layout's Properties** are what a parent sets: Vue's `defineProps`, React's props (its props type's members, or the names it destructures), Angular's `@Input()` or `input()`, Blazor's `[Parameter]`, `[CascadingParameter]` and `[SupplyParameterFromQuery]`. Never its internal state: a Blazor field modelled as a Property is contradicted ("not a parameter").
- **A page's Properties** are its route and query values: `{itemId}` in a Blazor route binding `ItemId`, `route.params.id` or `props: true` in Vue, `useParams().id` in React, `ActivatedRoute`'s `paramMap` in Angular; `[SupplyParameterFromQuery]`, `route.query.q`, `useSearchParams()`'s `get('q')`. A value read from the URL is a `string` unless the code converts it where it declares it (`[Parameter] public int ItemId`).
- **Type** each as the code does. An Angular signal's type is its type argument: `input<string>()`, `model<T>()`, `signal<User | null>(null)`; `input(true)` leaves it to inference.
- **Is Nullable** exactly where the value can be missing, which is checked wherever the code states nullability (TypeScript under `strict` or `strictNullChecks`, C# in a nullable context): an optional member or prop (`avatar?: string`), a union with `null` or `undefined`, a C# `string?`, and an Angular `input<T>()` or `model<T>()` given no initial value (`input.required<T>()` and `input<T>('')` never are). A value a page reads from its route is nullable unless every route showing the page has the parameter: a form at `users/create` and `users/:id/edit` reads a nullable `id`. A query value always is.
- **`[Route Parameter]`, `[Query Parameter]` and `[Bindable]` are checked on every such Property,** set or not, so each must match the code. Route and query as above. `[Bindable]` only where the code binds both ways: Blazor's `{Name}Changed` callback beside the parameter, Vue's `defineModel` or an `update:name` emit, React's `value` with `onChange` or a prop with an `on{Name}Change` callback, Angular's `model()` or an `@Input` with a `{name}Change` `@Output`.
- **Event Emitters:** a Vue emit, by its name; a React `on…` callback prop (`onSelected`); an Angular `@Output()` or `output()`; a Blazor `[Parameter] EventCallback<T>`, typed `T`, untyped when bare. The callback that makes a property bindable isn't one.
- **A store's Properties** are its state: Pinia's `state` or the refs its setup returns, a slice's `initialState` fields, a Zustand or NgRx store's fields, an Angular service's `signal<T>()` fields (its `computed()` and `asReadonly()` views are getters), a Blazor state class's public properties. No actions or getters: the designer gives a Store no operations; say what changes its state in its comment.
- **A view model's Properties** are the state other elements read from it. **An app event's** are its payload's fields.
- **UI Services, Utilities, Behaviours and Background Processes** have no members in the designer: say what they provide in their comment.

## API clients

- **Proxy:** the client that sends the requests: an object (`export const api = { … }` in `src/api/client.ts`, with Implementation Path), a module of exported functions (`catalogApi.ts` is `catalogApi`), a class (Blazor's `CatalogService` wrapping `HttpClient`, an Angular service over `HttpClient`), a gRPC client wrapper. **Base URL** where the code states it literally (`axios.create({ baseURL: '/api' })`, `BaseAddress = new Uri("https://api.example.com")`).
- **Proxy Operation:** one per method that sends a request, named as written, with its parameters by name and type, and its return unwrapped from `Promise<T>`, `Observable<T>` or `Task<T>` (`Task<CatalogItem?> GetCatalogItem(int id)` returns a nullable `CatalogItem`).
- **Types:** the front end's own: its Contracts, enums and library types (Type-Definitions). A type it shares with the backend (a C# contracts project both reference, modelled as a DTO in the Services designer) is that DTO, never a copy of it (`references/matching-the-code.md` § 4).
- **Link each Proxy Operation to the backend operation it reaches** with one `Call Service Operation Action` to the Operation in the backend application's Services designer. First add a reference to that package: save the backend's Services designer, find the package in `await getAvailablePackageReferences()` by name and `packageType` `"Services Package"`, and `await pkg.addReference(candidate.absolutePath, candidate.sourceType === "module" ? candidate.source : undefined)`. Add the same application's Domain package too, as the designer's own Connect to Services does, so the operations' types resolve. Match the code's verb and path to the backend service's Http Service Settings Route joined with the operation's Http Settings Route: a base URL is dropped (`` `${baseUrl}/api/products/${id}` `` is `api/products/{id}`), a C# path includes its base field (`api/catalog/items/{id}`). A gRPC client's method links to the gRPC service's operation the same way. At most one link per Proxy Operation.
- **A backend outside this solution** (a third-party API), or one not modelled yet, gets the **HTTP Request** stereotype instead: Verb and Route as sent, base URL and query string dropped. Never both. The designer requires one or the other on every Proxy Operation. A gRPC call to a service outside the solution has neither to state: leave both off and list the designer's validation message.
- **A request made inline,** in a component's, store's or service's own code with no client of its own, is a `Call Service Operation Action` from that element straight to the backend operation, as the designer allows for a backend with no client modelled.
- **User decision: no mappings** on interaction associations, neither on a Call Service Operation Action nor on a Navigation.

## Links

Draw each link once, from the element whose code makes it, to an element that is modelled; if the target isn't, draw nothing and list it.

| Association | To | The code |
| --- | --- | --- |
| `Composition` | a component, or into a Region a page or dialog | the child's tag in the template, JSX or markup (Pascal or kebab case; Angular's selector); for a Region, what its outlet or slot shows |
| `Uses` | a store, view model, UI service, utility, behaviour or proxy | a value import of its file (not `import type`), a hook call, `@inject`, `[Inject]`, constructor injection or `inject()`, a member of its type, a `new` of a view model, a directive applied |
| `Navigation` | a page | `<RouterLink to>`, `:to`, `<Link to>`, `<NavLink to>`, `<Navigate to>`, `routerLink`, an `<a href>`, a form `action`, `router.push` or `replace`, `navigate(…)`, `redirect(…)`, `NavigateTo(…)`, to its route |
| `Show Dialog` | a dialog | a tag rendering it; `Show`/`Open`(`Async`) with it as the type argument; `dialog.open(RemoveItemDialog)` |
| `Publishes`, `Subscribes` | an app event | the call that raises it (`emit`, `next`, `dispatchEvent`, `postMessage`); the one that handles it (`on`, `subscribe`, `addEventListener`, `onmessage`) |
| `Call Service Operation Action` | a Proxy Operation, or a backend operation (§ "API clients") | a call of it, through the code's own functions, classes and template |

- **Follow calls through the code's own code:** eShop's `CartPage` calls `BasketState`, which calls `BasketService`, so draw `CartPage` Uses `BasketState`, and `CartPage` calls the `BasketService` operation. A store, view model, service or utility that makes a call is a source too (`submitCheckout` calls `api.registerCustomer`).
- **Composition renders, Uses depends.** A Blazor Uses to a component is looked for as an injected member, so it fails.
- **Skip a Uses to a proxy whose operations the element already calls.**
- **A value in a link stands for a route parameter:** `` :to="`/products/${product.id}`" `` reads; a URL the code computes whole is a `U` line.
- **Pages that navigate to each other** get one Navigation, made bidirectional (`setBidirectional(true)`), as the designer requires; it is checked from its source page.
- **A layout's links start at the Layout itself,** or at its Region for what a named outlet shows: its menu is its Navigations, its chrome its Compositions. **Entry** on a Composition presented as a tab or menu entry, with only the label, icon, shortcut or key the code states literally.
- **User decision: intent is for a reviewer, not a call graph.** A link shows what a screen is made of and what it does: the components it is built from, the state and services it uses, where it navigates, what it opens, raises and calls. Helpers only feed that: a component most of the UI renders as a control (a button, an icon, a spinner), and a Uses of a utility (formatting, parsing). Model the element, draw no link to it, and list what was left off, with counts.

## Security

On a page, dialog, component or layout.

- **Secured** where only a signed-in user, a role or a policy may open it: Blazor's `@attribute [Authorize]` (Roles from `Roles = "Admin"`, Policy from `Policy =` or the first argument); a guard that checks the user (`meta: { requiresAuth: true }` read in `router.beforeEach`, a `<RequireAuth>` wrapping the route's element, an Angular `canActivate` or `canMatch` auth guard), with the roles it checks. A guard that checks something else (an empty cart) isn't security. Which guards secure a route is the code's own convention, so Secured is a type 1 house rule in Vue, React and Angular; in Angular the engine's route tables give each route's guards, so the rule only names the app's security guards.
- **`[AllowAnonymous]`** has no stereotype in the designer: leave the element without one, and list it (type 2).

## Opt-in rows

With the drift engine, once a run's report has nothing left but type 1 candidates, add the UI's rows (`references/drift-engine.md` § "Opt-in rows"): `optin/unmodelled.file`, `.type` and `.member`, each with a Glob over the front end's source folders and a Description (`UI: pages, components, stores and API clients`). Rerun: model what they report, or except code left out on purpose with its reason (an entry point, `vite.config.ts`, type declarations). A finding for code the model already describes, or that no standard construct can, is an engine bug: report it, never except it.

## House rules

House rules come in two types, both built by the **create-house-rules** skill (by name where the host lists it, else `<skills folder>/create-house-rules/SKILL.md`).

**Type 1, offered.** With the drift engine, once the model says what the code says, what's left in the report is something the standard designer states and the engine can't check yet (`references/drift-engine.md` § "When the model already says what the code says"): a construct no pack reads (a Background Process), code no stock reader handles (a Svelte component, a guard, a dialog service, an event bus, a React placement point, a file nothing reads), or a stock reader misreading the code. Offer to build them, in one `ask_user_question`: `multiSelect`, one option per concern (create-house-rules § 1 groups them), up to four per question and more questions in the same call, each saying what it would check, one example from the code and its size, with building them all recommended. Build the chosen ones with create-house-rules, all in one pass into the repository's one house module, then rerun. A candidate not chosen stays modelled, and its findings stay in the report: list them, and say create-house-rules builds them whenever the user wants. Report each engine bug for the Intent team as well.

**Type 2, listed.** A fact no construct of the standard designer states (§ "Constructs") is left out of the model. List each kind with one example in the report, and say a custom module can add the construct and its drift rules when the user asks: create-house-rules builds it, then this skill's next run models it.

**Under initialize-brown-field:** neither offer nor build. Record each type 1 candidate in the report (the claim and element, the file and line, a one-line example, the override it needs) and list the type 2 facts: its phase 7 offers them for every application at once.

## Diagrams

Read `references/diagrams.md` § "Areas are features, never chunks", § "Place diagrams by script", § "How the designers behave" and § "User Interface designer", and do what they say with `scripts/place-diagram.js` and `scripts/ui-diagram-layout.js`. Each kind of diagram answers one question: a **Shell** per Layout (what frames every screen, and its menu), the **Screen Map** (how a user moves between screens), a **Feature** diagram per feature (what its screens are built from and what they use, down to the backend operation each call reaches: the area's view of the API and of its state), and **Shared State** when stores are used from more than one area (how they fit together, with no screens). **User decision:** no diagram per store, event, proxy or backend service; they repeat the Feature diagrams and come out near-empty.

- **Modelling or redoing the whole front end:** place every diagram in one run, without `ONLY`, so its coverage check covers the model, and delete what the kinds replace (diagrams.md § 3 of the User Interface designer).
- **Revising some folders:** place again, with `ONLY`, each diagram whose boxes or lines the change touched: the Screen Map when a page, dialog, Navigation or Show Dialog was added or deleted; a Shell when its Layout, its menu or what it composes changed; each feature whose elements or their links changed; Shared State when a shared store, or a link between stores or to an app event, changed. Give a new feature its own diagram. Leave the other diagrams as they are.

**User decision:** no all-in-one diagrams.

## Finish

- **Validation:** `getDesignerValidationErrors` on the User Interface designer is clean but for any message you listed, and the designer is saved.
- **With the drift engine,** a final SF run with the opt-in rows on reports nothing but the type 1 candidates not chosen (under initialize-brown-field: nothing but the candidates you recorded).
- **No code changed:** `git status --short` shows nothing outside the Intent solution folder (the house module's `<SolutionName>.Modules.HouseRules` folder included) and, with the drift engine, its drift-report AI rule.
- **`PROGRESS.md`,** if the solution has one: update the UI's row and lists, and append the report.
- **Message:** a few lines: the modules installed; what changed, per element type (created, updated, deleted); whether the model is checked (the run's result) or unchecked (no drift engine); the house module and each concern it checks, the type 1 candidates not built, and the type 2 facts left out; each engine bug reported; each Exception added, with its reason; the links left off, by category; and the diagrams placed, by kind, with anything the layout script's coverage check listed.
