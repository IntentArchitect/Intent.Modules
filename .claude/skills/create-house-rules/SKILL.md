---
description: Extends Intent Architect for what a codebase needs and the standard modules don't cover - drift checks for frameworks and patterns the drift engine doesn't read, and new designer constructs (stereotypes, element types, designers) with their checks - all in the solution's house module.
short-description: "Build the house module: designer extensions a codebase needs, and the drift checks for them and for whatever the engine can't check yet; tested, installed and proven."
argument-hint: "[pattern, findings, or application]"
intent-updates: automatic
requiredTools:
  - get_applications
  - run_solution_query
  - ask_user_question
  - create_application
  - update_application_settings
  - install_or_update_modules
  - get_designer_rules
  - run_designer_query
  - run_designer_script
  - run_software_factory
  - apply_staged_file_changes
  - stop_software_factory
  - bash
group: Modelling
---

# Create house rules

**Goal.** The model states everything the code has, and the drift engine checks every fact it states. A **house rule** makes both true where they aren't yet. The rules live in the repository's **house module**, `<SolutionName>.Modules.HouseRules`: a Module Builder module in a folder of that name in the Intent solution folder, that generates no code. It extends the designers with any construct the model needs and no installed designer offers (§ "Designer constructs"), with live validation and AI rules, and it extends `Intent.Common.DriftEngine` in C# so the engine checks those constructs and whatever else it can't check yet. The engine reads the model and the code; the module brings only rules: what the model states, what a house pattern in the code means, and the wording of the finding. **A module never parses source files for its checks.** The one exception is a whole language the engine doesn't read (§2). The module is tested, installed, each rule proven by a planted break, and the run then reports no drift.

**User decision: one house module holds every house rule of the repository,** type 1 and type 2, each concern a folder of it. The team can split it later; one module is the simpler start: one Module Builder application, one build, one install per application.

**House rules come in two types:**

- **Type 1: modellable, not checked yet.** The standard designers state it, and the model does, but the engine can't check it: a construct no pack reads, a stack or pattern no stock reader handles, a stock reader misreading the code, even in a stack it supports. The house module extends only the engine: vocabulary and readers, no designer change. The reverse-engineer skills offer these once a layer is modelled, and hand over the ones the user chooses; initialize-brown-field hands over every one, without asking.
- **Type 2: not modellable with the standard modules.** No standard construct states it: a HiLo sequence, a scheduled job, soft delete, a UI element's `[AllowAnonymous]`, a framework's concepts no designer fits. The house module adds the modelling (§ "Designer constructs") and the drift rules for it. Built only when the user asks for it; the modelling skills list these facts and never build them on their own.

**User decision: the model is never limited by what the engine reads,** and a fact is never taken out of the model, or excepted, to clear a finding.

**How it's run:** the same skill, whoever calls it.

- **By the user, on its own:** for the findings of a drift report; for a pattern they want checked ("read our `[RequiresPermission]` attributes as roles"); or for a designer enhancement with its checks ("model our Hangfire jobs", "a Soft Delete stereotype on our entities", "a Front End designer for our framework"). Type 1 or type 2.
- **By a reverse-engineer skill** (reverse-engineer-domain, -services, -ui), with the type 1 candidates the user chose when it offered them.
- **By initialize-brown-field's phase 7,** one sub-agent for the whole module, with every type 1 candidate from every application. The brief says what differs.

**Load first,** with `use_skill` where the host lists them: generating-and-applying-code for every SF run, and scripting-the-model, exploring-the-model and changing-the-model before any designer script. This skill points to these rather than repeating them: **module-building-strategies**, **configuring-designers**, **add-designer-extension**, **intent-metadata-consumer**, **file-builder-expert** (only for a template, which a drift extension normally doesn't need), **module-context-capture**, **module-version-increment**, **module-dependency-audit**, **creating-applications** and **working-with-modules**.

**Read before writing any rule:** `references/engine-api.md`, the engine's extension API and the only documentation of it. Never decompile the engine or reflect into it. What a narrow extension point doesn't cover, a wider takeover does (its § "Takeovers"): the stock engine is a head start, never a limit.

## Before you start

1. **The drift engine is installed** in each application the rules are for (`listInstalledModules`). Without it there is nothing to extend: stop and say so.
2. **The findings.** Take the candidates you were handed, and build those only. Otherwise run the SF for each application with `autoApply: false`; a run with drift fails, and its one error names `<solution folder>/.cache/drift/<application>/DriftReport.mdx`, which is one of its staged changes: apply just that file with `apply_staged_file_changes`, and read it. A pattern the user names with no finding yet is a candidate too: its tests (§6) say what it checks.
3. **A designer enhancement asked for (type 2):** settle what in the code the construct describes (find every occurrence, with one example), and which construct fits (§ "Designer constructs"). Ask the user with `ask_user_question` where the request leaves that open (a stereotype on the operation a job calls, or a Job element of its own), saying what each option changes.
4. **The house module there already:** a `<SolutionName>.Modules.HouseRules` application in the solution (`get_applications`), or an installed module named `<SolutionName>.Modules.*`. If there is one, every candidate goes into it (§ "Changing a house module"); an older repository with several house modules adds to the one whose concern fits, or to a new `HouseRules` one.
5. **The tools:** the .NET SDK the repository's `global.json` allows, and git.

Then sort every finding (§1) and build every candidate in one pass (§ "One module, one pass").

## 1. What each finding needs

The model was drawn from unchanged code, so every baseline finding is a defect: in the model, or in what the engine knows. Sort each one:

| The finding comes from | Type | Fix |
| --- | --- | --- |
| The model drawn wrong (name, type, link, stereotype, a construct that doesn't describe the code) | – | Fix the model; rerun the SF |
| A standard construct modelled from the code that no pack reads (`engine/noVocabulary`): a View Model, a DocumentDB container, an OpenAPI setting | 1 | Vocabulary for it, with a reader where no stock kind covers it |
| A pattern of the code's own no stock reader understands (`noRule`, can't verify): a house dispatcher, a permission attribute, a URL helper | 1 | A reader for that pattern |
| A stock reader misreading code the model states correctly, in a stack it supports too | 1 | A reader that takes over that reading. Where the code is a plain, standard use of the framework, it is an engine bug as well: report it for the Intent team (claim, file and line, finding, why the code is right) |
| A stack no stock reader handles: a framework (Svelte, Django, MongoDB) or a language (Go, Kotlin) | 1 | Framework readers, or for a language a `Languages` extension (L) |
| A file nothing reads (`scope/unread`) that is the design: a template of a framework the engine doesn't read, or one a stock framework renders by a name the code builds | 1 | A claiming language (`IClaimingLanguage`) that claims the files its code names or a folder it declares, and reads them (M) |
| Which route guards secure a page, in an Angular, Vue or React app | 1 | A claim reader for `security` and `security.roles` that names the app's security guards; in Angular, read each route's guards from the stock `AngularRoutes` (S) |
| An opt-in rule reporting code the model already describes, or code no standard construct can (a generic method) | 1 | An engine bug: report it; meanwhile a convention's `find` narrows the rule (§2) |
| A fact the code states that no standard construct can: HiLo, enum storage, a concurrency token, delete behaviour, a scheduled job, a UI element's `[AllowAnonymous]` | 2 | The construct (§ "Designer constructs") and its drift rules; then model the fact with it. Only when the user asks |
| An opt-in rule reporting code the model leaves out on purpose (plumbing) | – | A Drift Check Exception with its reason: not a house rule |

- **Claims can't be excepted,** and a fact is never taken out of the model to clear a finding. A module's reader is asked before the stock ones, so a house rule can take over any reading.
- **The stock reading already follows a lot:** an attribute deriving from `AuthorizeAttribute`, a send through a wrapper naming the command as a type argument (`Send(new IdentifiedCommand<CancelOrderCommand, bool>(...))` sends `CancelOrderCommand`), calls and URIs built in the code's own helpers, and inherited members. A candidate stands only when a finding shows the stock reading doesn't get this code right.
- **A candidate records** the claim (kind and element), the file and line, a short code example, and the override it needs (§2).
- **Group the candidates by concern,** each concern covering every candidate of a pattern (every parameter one `Http.parseEnum(...)` helper parses is one pattern). A concern is a folder of the house module (`Drift/<Concern>/`), with its own pack file and test file.
- **A standard framework the engine doesn't read, or misreads** (MVC views, XAML, a stock reader's bug on plain framework code), is also an engine gap: report it for the Intent team alongside the rule, so it moves into the engine.

## One module, one pass

**One agent builds the whole module.** Never split it into a sub-agent per rule or per concern: each would re-read this skill and the engine, rebuild, reinstall and rerun every application, which is where the time goes. When a caller hands over several candidates, the one agent builds them all, in this order:

1. **Set it up once** (§3 to §5): the Module Builder application, the build setup, `HouseRulesDriftExtension`, and the test project with `references/HouseRuleTestKit.cs`. With a house module there already, skip to 2.
2. **Plan every concern before writing code:** its override from §2, or a takeover from `references/engine-api.md` § "Takeovers", the kinds it reads, and its size. A candidate no narrow takeover fits gets a wider one, up to replacing the stock rule or language (`references/engine-api.md` § "Takeovers"): every candidate is built.
3. **Write the rules concern by concern, smallest first,** each with its tests (§6). Build and run the tests after each concern; that takes seconds. Never install or run the SF between concerns.
4. **Install once** into every consumer whose code has any of the patterns, then run each consumer's SF, all at once (§7).
5. **Prove every rule** with plants batched per application (§7).
6. **Close out once:** `CONTEXT.md`, the version gate, the dependency audit.

**Sizes:** S takes minutes, M about half an hour, and L hours. L means a designer, or a reader for a language or markup the engine doesn't read (XAML, Razor `.cshtml` views). Build S and M first, so one L can't hold up the rest.

## Designer constructs (type 2): stock first, extend second, create last

When the user asks for a construct the installed designers don't offer (§1's type 2 row, or a designer enhancement), use the cheapest one that lets the model state the fact and a house rule check it.

**Stock first.** A designer or metadata module may already have it. Search (`searchAvailableModules('Intent.Modelers', { includePrerelease: true })`, and `'Intent.Metadata'`), read the schema it adds (`getDesignerSchema()`, `getStereotypeDefinitions()`) before deciding it fits, and install it into the consumer (working-with-modules). For example, confirming each id with the search:

| Concern | Module |
| --- | --- |
| Document database containers and partition keys | `Intent.Metadata.DocumentDB` |
| Validation constraints on entities (DataAnnotations, Bean Validation, pydantic) | `Intent.Metadata.Domain.Constraints` |
| Stored procedures | `Intent.Modules.Modelers.Domain.StoredProcedures` |
| GraphQL | `Intent.Modelers.Services.GraphQL` |
| API gateway routes | `Intent.Metadata.ApiGateway` |
| Workflows | `Intent.Modules.Modelers.Workflows` |

Only designer and metadata modules: never one that generates code (`Intent.Entities.*`, `Intent.EntityFrameworkCore.*`, `Intent.AspNetCore.*`, `Intent.Java.*`, `Intent.Hangfire`, `Intent.QuartzScheduler`, eventing transports, the Guardrails Contracts modules), even for a stereotype it carries: they write into the code. Define that stereotype in the house module instead. A stock construct the engine doesn't read gets its house rule like any other (§1).

**Extend second, create last,** in the house module's Module Builder model, with configuring-designers and add-designer-extension:

| Need | Construct | Examples |
| --- | --- | --- |
| A fact about an existing element | A **stereotype**, with properties, targeting that element type | HiLo, enum storage, `Scheduled` with its cron on the operation a job calls, `Soft Delete` on a Class, `Cached` on an Operation, a topic name, Unsecured on a UI element |
| Rules, validation or AI guidance on an existing element type | An **Element Extension** (Validate Function, AI rules), an Association Extension | naming rules on Attribute, route rules on Operation |
| A new kind of thing in an existing designer | An **element type** added through a Package or Element Extension, with a context-menu option | a Job element, a Layer in Codebase Structure, a File Convention |
| A new relationship | An **association type**, with its source and target types and ends | May Depend On (Layer → Layer) |
| A whole concern no designer covers | A **designer** of the module's own: designer, package type, element and association types, visuals | a Front End designer for a framework the User Interface designer doesn't fit |

Cross-cutting patterns (scheduled jobs, workers, sagas, caching, feature flags, auditing, soft delete, multitenancy) usually have no stock construct: a stereotype on an existing element first, then an element type.

**Every construct the module adds comes with:**

- **Its house rule:** a pack vocabulary entry, and a reader where no stock kind covers it (§2), so the engine checks it. Without one it is `engine/noVocabulary`.
- **A Validate Function** saying what the check would otherwise reject: the agreed naming, required settings (a Job has its cron, a Layer its path), link cardinality, identifiers valid in the target language, uniqueness, no self-reference. Its body is JavaScript with `element` in scope (`getName()`, `getStereotype(name)?.getProperty(name)?.getValue()`, `getAssociations(type)`, `typeReference.getType()`), returning a message or `null`. An Element Extension's Validate Function replaces the base designer's: restate any base rule still needed.
- **AI rules** on the designer and the element type: how a code construct maps to it, when to add it or a link, its naming, and what not to do ("never add a May Depend On arrow to silence a violation"; "the code is hand-written: the Software Factory doesn't write it"). Keep them in step with the checks.
- **Module Settings on the module's package:** `Include in Module` true, and `Reference in Designer` set to the designer it extends. Without them its stereotypes never reach the consumer.

Once installed (§7), the construct is modelled in the consumer wherever the code has it.

## 2. Gap → override

Each override is a property of the module's `DriftEngineExtensionBase` subclass. Size: **S** is one class and its tests; **M** adds a stereotype and a pack entry; **L** is a designer or a parser.

| Gap | Override | Size | Worked example |
| --- | --- | --- | --- |
| A house construct hides a fact a stock kind reads | `ClaimReaders` for that kind, returning `null` for code without the construct, so the stock reader keeps the rest | S | A `[RequiresPermission("orders.write")]` not deriving from `AuthorizeAttribute`: a reader for `security` and `security.roles`. The same shape takes over a misread stock claim |
| A house helper changes what a framework reading should see | `Refiners` (`IMemberRefiner`) on the stock kind: the member as the house reads it; the stock comparison runs as usual | S | A house `Http` helper class: `Http.created(body)` for `operation.returns`, `Http.parseEnum(...)` for `operation.parameters` |
| A house stereotype states a fact the engine already has a kind for | The stereotype in the Module Builder model, and `Packs` with a vocabulary entry. The stock reader reads it | M | Enum storage (`column.enumStorage`, from EF Core's `HasConversion<string>()`), a concurrency token (`column.version`), `column.hilo`, `relationship.onDelete`, `relationship.reference` |
| A house stereotype states a fact nothing reads | The stereotype, `Packs` (vocabulary, plus `kinds` when the engine has none), and `ClaimReaders` | M | An Identified Command stereotype: `command.identified` is a class deriving `IdentifiedCommandHandler<X, R>`. A Backing Field stereotype: `member.exists` found as the private field the stereotype names |
| What the model states takes code to work out (links, several elements) | `Kinds` and `ClaimSources` (a `ClaimSpec` per element), with `ClaimReaders` | M | An operation.s links read as the set of commands it sends through a house dispatcher |
| A designer of the module's own | `Designers` (its name to the designer id from the designer's generated API; never typed in), then the rows above | L | A house Front End designer for a UI framework the stock User Interface designer doesn.t fit |
| A check over model and code that isn't one claim's value | `Rules` (`IDriftRule`, with an `Id`). The `Id` of a stock rule replaces it, and the SF log says `scope/replacedRule` | M | Layer imports (§ "Architecture layers"). Turning `messaging/unmodelled` off with a rule of that id that reports nothing |
| House code that must always be modelled | `OptInRules` (`IOptInRule`, `Id` without `optin/`). The team turns it on with a Drift Check Opt-in Rules row `optin/<Id>` | S | `ui.unmodelled.component`: a Razor component no Component describes |
| The stock convention doesn't find an element's code (house names or folders), or an opt-in rule reports code no construct describes | `Packs` with `conventions` (type kinds, name pattern, locations). A house pack's convention overrides a stack's, and a convention's `find` narrows `optin/unmodelled.type` to the types it finds within its `files` | S | Repositories named `{Name}Store`; `.vue` components only, not the props types declared beside them |
| A house kind whose values are equal in a way `exact` or `set` isn't | `Comparers` (`IValueComparer`), named by the kind's `comparer` | S | Codes compared without case |
| A house framework several readers need, read once | `Readers` (`ICodeReader`) over the graph, kept with `graph.Set<T>()` | M | Like the stock `EfCoreModel`, which a house reader reuses (`context.Code.Get<EfCoreModel>()`) |
| A language the engine doesn't read | `Languages` (`ILanguage`) plus a pack with its `profiles` (types, collections, async, nullable, naming), then readers as above | L | The stock Protobuf extension's shape. A real grammar (ANTLR, or the language's own parser on Intent's Node.js), never regular expressions. Offer it to the engine too |
| Files of an extension several frameworks share (`.html`) that a framework the engine doesn't read renders | `Languages` with an `IClaimingLanguage`: `MayClaim` the extension, `Claim` each file the code names (`ClaimEvidence.Named`) or a folder it declares holds (`ClaimEvidence.Folder`), then `Read` them | M | The stock Angular templates (`templateUrl`) and Jinja (`Jinja2Templates(directory)`). Never a language named like a stock one to take its files: claims share the extension with the stock frameworks |
| Always, when code reads the model outside a pack's vocabulary | `Reads` for each element type, stereotype, property or association it reads; `NonClaims`, with a reason, for one it doesn't check | – | Architecture `Reads` Layer Settings and May Depend On. Otherwise: `engine/noVocabulary` |

**Shapes worth copying.** A vocabulary entry for an engine kind (row 3), in a pack embedded in the module:

```json
{
  "id": "acme.domain", "version": "1.0.0",
  "requires": [{ "id": "intent.domain", "version": "^1.0.0" }],
  "designers": ["Domain"],
  "vocabulary": { "Domain": { "designer": "Domain", "entries": [
    { "kind": "column.enumStorage",
      "for": { "element": "Attribute", "where": "hasStereotype('Enum Storage')" },
      "value": "stereotype('Enum Storage').As",
      "dependsOn": "member.exists",
      "source": "the attribute's Enum Storage As" }
  ] } }
}
```

A claim reader (row 4). The vocabulary entry is `"value": "hasStereotype('Identified Command')"` on every Command:

```csharp
public sealed class IdentifiedCommandReader : IClaimReader
{
    public IReadOnlyCollection<string> Kinds { get; } = new[] { "command.identified" };

    public ClaimReading? Read(ClaimContext context)
    {
        var command = context.Element.Name;
        var handler = context.Code.Types.FirstOrDefault(t => t.BaseTypes.Any(b =>
            b.Name == "IdentifiedCommandHandler" && b.Arguments.Count == 2 && b.Arguments[0].Name == command));
        return handler is not null
            ? ClaimReading.Stated("true", handler.At)
            : ClaimReading.Absent(context.Type?.At, "false"); // silence says it isn't one
    }
}
```

A refiner (row 2) returns `member with { Parameters = ... }` or `member with { Type = ... }`, or `null` to leave the member alone; a refiner for a house `Http.parseEnum` helper gives the handler.s `String status` the type `OrderStatus` wherever `Http.parseEnum(OrderStatus.class, status, "status")` binds it.

A reader returns a `ClaimReading` (`Stated`, `Absent`, `Found`, `Missing`, `Defaulted`, `OutOfScope`, `CantVerify`), or `Compared(actual, at, same, message)` to word the finding and its fix itself. It sees in-scope code only, through the graph, and writes nothing. Every signature, the order readers are asked in, and the takeovers for a stock reading that is wrong are in `references/engine-api.md`.

## 3. Name and place

- **Name:** `<SolutionName>.Modules.HouseRules`, `<SolutionName>` being the Intent solution's name, its `.isln` file name (`Acme.Modules.HouseRules` for `Acme.isln`). Call it `<Module>` below.
- **Settle the name first.** It becomes the module id, project, namespaces and extension `Id`; renaming means a clean uninstall and fresh install in every consumer.
- **Layout:** everything in one folder, `<solution folder>/<Module>/`, where `<solution folder>` is the folder holding the `.isln`: the application's Intent files, `<Module>/<Module>.csproj`, the tests beside it (`<Module>.Tests/`), `Directory.Build.props` and `CONTEXT.md`. The `.imod` packs into `<solution folder>/Intent.Modules/`. Never put it under an `intent/modules` folder, or anywhere outside the solution folder.
- **Inside:** `Drift/<Concern>/` per concern, holding its readers and its pack (`<solutionname>.<concern>.pack.json`), and a `<Concern>Tests.cs` per concern in the tests. One extension class lists them all.

## 4. The Module Builder application

1. **Create it** with creating-applications, architecture **Intent Module Builder**, in the target repo's solution. Set **Agents Folder Name** to the folder the repo already uses (`.claude`, `.agents`...). Its Intent files go in `<solution folder>/<Module>/`. **Immediately after `create_application`,** before any SF run, read its `outputLocation` (`get_applications` with its id): it must be `<solution folder>/<Module>` itself, so the project lands in `<solution folder>/<Module>/<Module>/`. If it isn't, set it with `update_application_settings` (`relativeLocation`, relative to the application's metadata folder, where its `.application.config` lives: `"."` when that is `<solution folder>/<Module>/`), and check the returned `outputLocation`. If a run has already written the project anywhere else, delete what it created (`git status` shows it as new).
2. **Add the module-building skills:** install `Intent.ModuleBuilder.AI.Guidelines` and `Intent.ModuleBuilder.AI.Modelers`. Load those skills with `use_skill` and the module application's id.
3. **Install the designer modules it reads, metadata-only:** `install_or_update_modules` with `disabledFeatures: ["factoryExtensions", "designers", "templateOutputs"]` for each (older hosts: `enableFactoryExtensions: false`, `installDesigners: false`, `installTemplateOutputs: false`). Use the versions the consumer has. They become the `.imodspec`'s dependencies. Add the matching `Intent.Modules.*` NuGet package when the code needs a designer's typed API.
4. **Model what the module adds** with configuring-designers and add-designer-extension, after `get_designer_rules`: the constructs, Validate Functions, AI rules and Module Settings § "Designer constructs" lists.
5. **Add a Factory Extension** named `HouseRulesDriftExtension` and run the module's SF. Then edit the generated class as `references/engine-api.md` § "The extension class" shows: `[IntentManaged(Mode.Merge)]` on the class (so regeneration keeps the base), base class `DriftEngineExtensionBase` (namespace `Intent.Modules.Common.DriftEngine.Api`), the generated `Id` left as it is, and `[IntentManaged(Mode.Ignore)]` on `Order` and on each override.
6. **Write the rules in `Drift/<Concern>/`**, hand-written. Embed the packs (`<EmbeddedResource Include="Drift\**\*.pack.json" LogicalName="%(Filename)%(Extension)" />`) and load each once, as the reference shows. Read the module's own stereotypes through its generated API (intent-metadata-consumer), such as `new LayerModel(element).GetLayerSettings()?.Path()`; the engine's `ModelContext` reads anything else by name.

## 5. Packing and the engine reference

**User decision: pack locally.** A house module packs its `.imod` into `<solution folder>/Intent.Modules`, never a module folder other solutions share: other solutions' modules at the same id and version share that folder and overwrite each other. The setup:

`<solution folder>/<Module>/Directory.Build.props`, which deliberately doesn't import the repository's own:

```xml
<Project>
  <PropertyGroup>
    <IntentModuleOutputPath>$(MSBuildThisFileDirectory)..\Intent.Modules</IntentModuleOutputPath>
  </PropertyGroup>
</Project>
```

`<solution folder>/<Module>/Directory.Packages.props`, when the repository uses central package management: the same shape, with `<ManagePackageVersionsCentrally>false</ManagePackageVersionsCentrally>`.

`<solution folder>/intent.repositories.config`, beside the `.isln` (address relative to it):

```xml
<?xml version="1.0" encoding="utf-8"?>
<assetRepositories>
  <entries>
    <entry>
      <name><SolutionName> Local Modules</name>
      <address>Intent.Modules</address>
      <isBuiltIn>false</isBuiltIn>
      <order>1</order>
    </entry>
  </entries>
</assetRepositories>
```

If the module still isn't offered for install after the entry is added, ask the user to restart Intent Architect.

**The engine has no NuGet package.** Compile against its DLLs and ship none of them (`Private` false); the `Intent.Common.DriftEngine` module provides them at run time:

```xml
<PropertyGroup>
  <DriftEngineBin>$(MSBuildThisFileDirectory)..\..\.cache\modules\Intent.Common.DriftEngine.<version>\lib\</DriftEngineBin>
</PropertyGroup>
<ItemGroup>
  <Reference Include="Intent.Modules.Common.DriftEngine"><HintPath>$(DriftEngineBin)Intent.Modules.Common.DriftEngine.dll</HintPath><Private>false</Private></Reference>
  <Reference Include="Intent.Modules.Common.DriftEngine.Core"><HintPath>$(DriftEngineBin)Intent.Modules.Common.DriftEngine.Core.dll</HintPath><Private>false</Private></Reference>
  <!-- only when building on a stock reading, such as EfCoreModel -->
  <Reference Include="Intent.Modules.Common.DriftEngine.Stacks"><HintPath>$(DriftEngineBin)Intent.Modules.Common.DriftEngine.Stacks.dll</HintPath><Private>false</Private></Reference>
</ItemGroup>
```

- **`DriftEngineBin`:** use the installed engine's `lib` folder in the solution's module cache, as above, at the consumer's version. The cache isn't committed: a fresh clone builds once Intent has installed the engine.
- **`.imodspec` dependency:** `<dependency id="Intent.Common.DriftEngine" version="<the consumer's version>" />`, added by hand; regeneration keeps it. Confirm it with module-dependency-audit.

### Setup checklist

Each of these cost an earlier build time to find. Do them before the first build:

- **Package versions.** Module Builder scaffolds older ones: raise `Intent.SoftwareFactory.SDK` to 3.17.0 and `Intent.Modules.Common` to 3.11.9 in the module's `.csproj` before the first build. Never suppress NU1605.
- **`supportedClientVersions`** in the module's `.imodspec`: `[5.4.2-a,6.0.0)`. Module Builder has no field for it: edit the `.imodspec` once; regeneration keeps it.
- **Nullable.** Module Builder's project has nullable reference types off, and the SF owns the `.csproj`'s Nullable property. Put `#nullable enable` at the top of each hand-written file that uses `?` annotations, and keep it there: removing it turns every annotation into a warning, and a hand-edit of the `.csproj` is reclaimed. To change it project-wide, set `C# Project Options` Nullable on the module's project in its Visual Studio designer.
- **The test project** (§6): `MSTest.Sdk` (or the repo's test SDK) with `NSubstitute`, plus `System.Collections.Immutable` and `System.Reflection.Metadata` (the engine's Roslyn needs them at run time), the engine DLLs copied, and `references/HouseRuleTestKit.cs`. If `dotnet test` refuses to run it (a newer SDK refuses VSTest mode for MSTest.Sdk), run the built test executable in `bin/<Configuration>/<framework>/` directly.
- **Output into `<solution folder>/Intent.Modules`** (§5's `Directory.Build.props`), checked on the first build's `Successfully created module` line.

### The engine API

`references/engine-api.md`: the assemblies and namespaces, how a claim is evaluated and the order readers are asked in, every extension point's signature, `ClaimContext` and `ClaimReading`, packs and their expressions, the code graph, rules and opt-in rules, and the takeovers for a stock reading that is wrong.

## 6. Tests first

Write each concern's tests before its rule, and see them fail first.

- **The project:** the test SDK the repository's `global.json` allows (`MSTest.Sdk`, as in §5's checklist). Reference the module project, NSubstitute, and from `DriftEngineBin`, copied this time, the engine's Core and Stacks DLLs plus the parsers the stacks need (`Microsoft.CodeAnalysis` and `Microsoft.CodeAnalysis.CSharp` for C#, `Antlr4.Runtime.Standard` for Java, `Microsoft.AspNetCore.Razor.Language` for Razor). Copy `references/HouseRuleTestKit.cs` in unchanged, setting only its namespace.
- **A test is a model, the code and what it expects.** The model is JSON in the engine's fixture format (the kit's header describes it); the code is file contents by path; `HouseRuleRun.Run` runs the engine with the stock extensions and the module's, as the Software Factory does. Never reshape the extension to make it testable.

```csharp
// The house names its domain classes {Name}Entity; a type.exists reader finds them.
[TestMethod]
public void A_class_is_found_by_the_house_name()
{
    var model = $$"""
        { "designers": {
            "Domain": { "packages": [{ "id": "domain", "name": "Shop.Domain", "elements": [
              { "id": "order", "type": "Class", "name": "Order", "children": [
                { "id": "order-number", "type": "Attribute", "name": "Number", "typeRef": { "type": "string" } } ] } ] }] },
            {{HouseRuleRun.Scope(["src/**"], "optin/unmodelled.type")}} } }
        """;
    var files = new Dictionary<string, string>
    {
        ["src/OrderEntity.cs"] = "namespace Shop.Domain;\n\npublic class OrderEntity\n{\n    public string Number { get; set; } = \"\";\n}\n"
    };

    var result = HouseRuleRun.Run(model, files, new HouseRulesDriftExtension());

    Assert.AreEqual("verified", result.Claims.Single(x => x.Kind == "type.exists" && x.Element == "order").Outcome);
    Assert.AreEqual("verified", result.Claims.Single(x => x.Kind == "member.type" && x.Element == "order-number").Outcome);
    Assert.IsFalse(result.Findings.Any(x => x.Severity == "error"));
}
```

Without the house reader, the same run has `type.exists` contradicted ("`Order` isn't in the code.") and `optin/unmodelled.type` reporting `OrderEntity`: that is the failing test to start from.

- **One test per rule each way:** the code that matches is clean, with the module's claims verified; one planted wrong fact gives exactly one error finding, whose `Rule` (`claim/<kind>`, or the rule's id) and full `Message` are asserted exactly.
- **Real code is clean:** `HouseRuleRun.Over(<the deployable's output folder>, model, extension)`, read only, with a model of the slice the claims are on. Assert no findings of the module's kinds or rules, and at least one claim of each verified.
- **The engine's existing kinds** are the `Kinds` of `Pack.Stock("intent.domain")`, `"intent.services"`, `"intent.ui"`, and of `StockExtensions.All` and their packs.

## 7. Build, install, prove

Once every concern's tests pass (§ "One module, one pass"):

1. **Build** with `dotnet build <module csproj> --no-incremental`; read the line `Successfully created module '<path>'` and check it is `<solution folder>\Intent.Modules`. Run `dotnet test`, or the built test executable when `dotnet test` refuses (§5 "Setup checklist").
2. **Version.** While this version exists only in the solution's own `Intent.Modules` folder, keep it and reinstall with `forceReinstall: true` at the **top level** of `install_or_update_modules`; inside a module entry it is ignored, and the result says `SameVersion`. Raise it (module-version-increment) once that version has been installed anywhere else (a commit, a teammate, CI, another solution): their installs never pick up a same-version rebuild. A version number is not a debugging tool.
3. **Save every designer**, with no validation errors, before a rebuild or install, or Intent can lock in a "metadata changed" state. On "files are still in use", `stop_software_factory` and retry.
4. **Install once into every consumer** whose code has any of the module's patterns: one `install_or_update_modules` call with all their `applicationIds`, every feature on (its factory extension must run; its metadata brings the stereotypes). Check `<solution folder>\.cache\modules\<id>.<version>\` holds the new build, and that any dependency installed with it is designer metadata, never a code-generating module.
5. **Model the new stereotypes** where the code has the pattern. A kind stated `always`, such as `command.identified`, is claimed on every element of its type, so the run is clean only once each element the code marks has it.
6. **Rerun every consumer's SF,** all at once: the findings the module was built for are gone. A finding left is a rule to fix: fix it, rerun its tests, rebuild, reinstall with `forceReinstall`, rerun that consumer.
7. **Prove it bites:** one planted wrong fact per rule, in code only that rule catches (change one `[RequiresPermission("orders.write")]` to `"orders.read"`; turn a `HasConversion<string>()` into `HasConversion<int>()`), in a file git shows clean, with the file-editing tools (`patch_file` or Edit), never a shell write. **Batch them per application:** the plants of different rules go into one run of that application when each is in a different file and gives a finding of its own; expect exactly those findings, one per plant, each the rule's and its wording. The run fails and applies nothing, as it should. Revert every plant with `git restore <file>`, check `git status --short` shows none of them, and run the SF clean again. This is the only time the code is touched, and only for that run.
8. **Run the module's own SF** and confirm it proposes no change to the hand-written code.
9. **Close out** with module-version-increment, module-dependency-audit and module-context-capture: `CONTEXT.md` records each concern with its candidates, the decisions, the plant that proved each rule, and the engine bugs reported.

## Changing a house module

- **Every new candidate, construct or check goes into the house module:** a new concern is a new `Drift/<Concern>/` folder, built in one pass like the first (§ "One module, one pass").
- **Change its Module Builder model, or its hand-written `Drift/` code and tests;** never its generated files (`*.designer.settings`, `Api/*`, the `.imodspec` beyond the hand-kept engine dependency and client versions). If you catch yourself editing one, revert and model it.
- **A changed check changes its tests and its AI rule text** in the same change: failing test first.
- **Then as for a new one** (§7): rebuild, the version gate, reinstall, rerun the consumer clean, a planted break for what changed, and the module's own SF proposing no change to its hand-written code.

## Architecture layers

The house module's `Architecture` concern checks which layer may import which. Build it only when the user asks for it: read `references/architecture-module.md` and do what it says, in the same pass as the other concerns.

## Gotchas

- `dotnet build --no-incremental` writes the `.imod`. Building another branch overwrites the local module repository's `.imod`: rebuild from the working tree afterwards.
- `NU1605` between `Intent.Common*` / `Intent.SoftwareFactory.SDK` and a dependency's NuGet: raise the module's package versions in the `.csproj`; never downgrade the dependency or suppress the warning.
- Fully qualify model types that exist in several modeler APIs (`AttributeModel`), and avoid record names such as `Index`.
- Some RDBMS accessors synthesise items (indexes from stereotypes): check the element's real children when you mean "modelled as an element".
- Association end names default to unique, so two links of the same type from one element fail. Make end names non-unique in the module.
- A module application's own skills load only when `use_skill` is given that application's id.
- **Renaming a module is expensive.** Rename the Module Builder package (it becomes the module id), the project and the hand-written files (`git mv`), then clean uninstall the old and fresh install the new. Installing the new one first and then uninstalling the old removes shared designer and package entries. Choose the final name up front.
- **Install one module per call** (the house module into all its consumers at once), every designer saved first. "Files are still in use" means a running SF or open designer holds the module cache: `stop_software_factory` for the application (with `force` if a staged report is pending), wait, retry.
- **"Underlying metadata files have changed."** Never answer `keep-my-changes`: stop, and report the dialog's text and what was unsaved. It is a blocker.

## Finish

- **Every candidate you were given or asked for is covered** by the house module, and each consumer's SF run with its opt-in rows on reports none of the findings the module was built for.
- **Two ways round:** for every rule the module's AI rules or Validate Functions state, its tests check it both ways, model to code and code to model.
- **Each rule caught its planted break** and the code is back as it was: `git status --short` shows nothing outside the Intent solution folder (the house module included) and the drift-report AI rules.
- **Message:** a few lines: the module (its name, the applications it is installed in), each concern it checks (the candidates it covers, its size), the constructs it added to which designers and where they were modelled, each engine bug to report to the Intent team (claim, file and line, why the code is right), and anything blocked, with why.

