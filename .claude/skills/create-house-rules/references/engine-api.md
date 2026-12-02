# The drift engine's extension API

Everything a house rule can use, for `Intent.Common.DriftEngine` 1.0.0. **This is the documentation: never decompile the engine or reflect into its types to find out what it does.** If no narrow extension point fits what a rule needs, take over a wider part of the engine: § "Takeovers" says how.

## Assemblies and namespaces

Compile against the installed engine's `lib` folder (`<solution folder>/.cache/modules/Intent.Common.DriftEngine.<version>/lib/`), never shipping its DLLs (§5 of the skill).

| DLL | Namespace | What a house module uses |
| --- | --- | --- |
| `Intent.Modules.Common.DriftEngine.dll` | `Intent.Modules.Common.DriftEngine.Api` | `DriftEngineExtensionBase`, the extension's base class |
| `Intent.Modules.Common.DriftEngine.Core.dll` | `Intent.Modules.Common.DriftEngine` | `DriftEngine.Run`, `DriftInput`, `RunResult`, `Claim`, `Finding`, `Anchor`, `Span`, `Reading`, `ClaimRef`, `ModelCorrection` |
| | `.Extensions` | `IDriftExtension`, `IClaimReader`, `ClaimContext`, `ClaimReading`, `IMemberRefiner`, `ICodeReader`, `ILanguage`, `IClaimingLanguage`, `FileClaim`, `ClaimEvidence`, `IClaimSource`, `ClaimSpec`, `ModelContext`, `ModelLink`, `IDriftRule`, `IOptInRule`, `StockOptInRules`, `UnmodelledCode`, `RuleContext`, `CodeScope`, `DriftScopeRow`, `IValueComparer`, `ValueComparer`, `ModelFeature` |
| | `.Code` | `CodeGraph` and its nodes |
| | `.Packs` | `Pack`, `KindDefinition` |
| `Intent.Modules.Common.DriftEngine.Stacks.dll` | `.Stacks` | `StockExtensions.All` (tests), the public stock readings: `CSharp.CSharpSyntax`, `EfCore.EfCoreModel`, `Java.JavaSyntax`, `TypeScript.TypeScriptSyntax` (§ "TypeScript syntax trees"), `Python.PythonSyntax`, `Protobuf.ProtobufSyntax`, `Xaml.XamlSyntax.Of(graph)` (each XAML view's XML document with positions, for any XAML framework: `Documents`, `DocumentOf(type)`), `Maui.MauiSite.Of(graph)` (.NET MAUI as the code states it: view kinds, Shell items and contents, registered routes, binding contexts, markup uses, navigations), `Angular.AngularRoutes.Of(graph)` and `.Of(graph, component)` (an Angular app's routes: each `AngularRoute(Path, Component, Title, Guards, Data, Parent, At)` with its parents' path joined, `Guards` each an `AngularGuard(Name, Arguments, At)` from `canMatch`, `canActivate` and `canActivateChild`, its parents' included) and `.Redirects(graph)`, and `Ui.Dependencies.Find(CodeGraph graph, TypeNode user, TypeNode used)`: the `Dependency(object Node, Span At)` through which a class uses another type (a field, property or constructor parameter of it, of an interface it implements or of a library interface the container registers it as, an object it creates, a call through a dependency's property), as the stock Uses readers find it, with `Others`, the places of its other fields, properties and parameters typed so; null for none |

Reference Stacks only to build on a stock reading. Roslyn (`Microsoft.CodeAnalysis*`), `Antlr4.Runtime.Standard` and `Microsoft.AspNetCore.Razor.Language` are in the same folder.

## How a run evaluates a claim

1. **Languages** read every in-scope file their extension names into the `CodeGraph`; then each **claiming language** (`IClaimingLanguage`) claims, from what the code says, files of an extension several frameworks share (`.html`), and reads them; then every extension's **`Readers`** (`ICodeReader`) run over the graph. An in-scope file nothing reads is a `scope/unread` finding.
2. **Claims** come from the packs' vocabulary and the extensions' `ClaimSources`, one per element and kind. A claim with `dependsOn` waits for that claim: until it is verified, this one is `blocked` (no finding of its own). The dependency's located type or member is what this claim reads (`context.Type`, `context.Member`).
3. **Refiners** of the claim's kind run, in extension order, each on the member as the one before left it.
4. **Claim readers** of the claim's kind are asked one by one; the first non-null `ClaimReading` is the reading. **The order:** extensions in registration order (the stock ones first, then every installed module's), all their readers in one list, **asked from the end**. So a house reader is always asked before any stock one, and within the house extension the **last** reader listed is asked first. A reader returning `null` passes the claim on; one that calls `context.ReadNext()` gets what the readers after it read, and may return that, an adjusted reading, or `null`.
5. When no reader answers, the engine's own rule for the kind reads it (`type.exists`, `member.exists`, `member.type`, `operation.returns` and the other core kinds), and a kind with no rule is can't verify `noRule`.
6. The kind's comparer compares the reading with `Expected`: verified, contradicted, or can't verify with a reason.
7. Then the **`Rules`** (`IDriftRule`), then the **opt-in rules** the Drift Check turns on, then the findings, report and links.

## The extension class

```csharp
using Intent.Modules.Common.DriftEngine.Api;

[IntentManaged(Mode.Merge)]
public class HouseRulesDriftExtension : DriftEngineExtensionBase
{
    public override string Id => "Acme.Modules.HouseRules.HouseRulesDriftExtension"; // generated; leave it
    [IntentManaged(Mode.Ignore)] public override int Order => 0;
    [IntentManaged(Mode.Ignore)] public override IEnumerable<Pack> Packs => [OrdersPack, UiPack];
    [IntentManaged(Mode.Ignore)] public override IEnumerable<IClaimReader> ClaimReaders => [new PermissionReader(), new ProxyRouteReader()];
}
```

Every part is optional and defaults to empty:

| Override | Type | For |
| --- | --- | --- |
| `Designers` | `IReadOnlyDictionary<string, string>` | A designer of the module's own: its name in packs to its designer id (from the designer's generated API, never typed in) |
| `Kinds` | `KindDefinition` | Claim kinds of its own, in code (a pack's `kinds` are the same as data) |
| `ClaimSources` | `IClaimSource` | Claims worked out in code, where vocabulary can't express them |
| `Packs` | `Pack` | Kinds, vocabulary, conventions and profiles, as data |
| `Languages` | `ILanguage` | A language the engine doesn't read; one named like a stock language replaces it |
| `Languages` | `IClaimingLanguage` (an `ILanguage`) | A framework's files of a shared extension, file by file: `MayClaim(path)` for the extension, `Claim(root, files, graph)` returning a `FileClaim(Path, ClaimEvidence.Named or .Folder, Why)` for each file its code names or a folder it declares holds, then `Read` gets them. Two frameworks claiming one file: the stronger evidence, then the one whose syntax the file is written in (`WrittenIn(text)`, a tie-break only), then the higher `Priority`, then the extension registered last |
| `Readers` | `ICodeReader` | A pass over the graph once it is read: a framework reading several claim readers share, or `Unmodellable` / `StatedByLink` entries |
| `ClaimReaders` | `IClaimReader` | Reading the code's value for claims of its kinds; asked before every stock reader |
| `Refiners` | `IMemberRefiner` | What a house helper means to a member every reader then reads |
| `Comparers` | `IValueComparer` | Equality for its own kinds, named by a kind's `comparer` |
| `Rules` | `IDriftRule` | A check over model and code that isn't one claim; one with a stock rule's `Id` replaces it |
| `OptInRules` | `IOptInRule` | A "must be modelled" rule the team turns on; one with a stock rule's `Id` replaces it |
| `Reads` | `ModelFeature` | Model features its code reads outside its packs' vocabulary, so they aren't `engine/noVocabulary` |
| `NonClaims` | `ModelFeature` | Model features it declares non-checkable, with a reason |

`ModelFeature(string Designer, string? Element = null, string? Stereotype = null, string? Property = null, string? Association = null, string? Reason = null)`: give one of `Element`, `Stereotype` (all its properties when `Property` is null) or `Association`.

Load an embedded pack once:

```csharp
private static readonly Pack OrdersPack = LoadPack("acme.orders.pack.json");

private static Pack LoadPack(string name)
{
    using var stream = typeof(HouseRulesDriftExtension).Assembly.GetManifestResourceStream(name)!;
    return Pack.Parse(JsonNode.Parse(stream)!);
}
```

## Claim readers

```csharp
public interface IClaimReader
{
    IReadOnlyCollection<string> Kinds { get; }
    IReadOnlyCollection<string> KindsWithoutMember => []; // kinds read even when the member isn't in the code
    ClaimReading? Read(ClaimContext context);             // null: not this reader's claim
}
```

**`ClaimContext`:**

| Member | Is |
| --- | --- |
| `Kind`, `Claim` | The claim |
| `Expected` | The model's value as canonical text |
| `ExpectedValue` | The model's value as the vocabulary evaluated it: text, a bool, an `IElement`, an `ITypeReference` |
| `Element` | The model element the claim is about (an `IAssociationEnd` for a navigation) |
| `Type`, `Member` | The type and member the claim's dependency located; null when none did |
| `Located<T>()` | What the claims this one waits on located, nearest first, that is a `T` |
| `TypeOf(element)`, `MemberOf(element)` | Another element's located type or member |
| `LocatedOf(element, kind, designer?)` | What another element's existence claim of `kind` located |
| `ClaimOn(element, kind, designer?)` | Another claim |
| `Owner(element)` | The element's parent, or for an association end the element at the other end |
| `TypeMatches(ITypeReference model, TypeRefNode code)` | The engine's type comparison, through the language profile |
| `ModelTypeName(TypeRefNode code)` | The model's name for a code type (`int`, `guid`), or null |
| `Model` | `ModelContext` (below) |
| `Scope` | `CodeScope` (below) |
| `Code` | The `CodeGraph` (below) |
| `ReadNext()` | What the claim readers after this one read (an earlier extension's, then the stock stacks'), as if this one had passed the claim on; null when none answers. For a reader that only adjusts a stock reading: narrow where a lookup looked, reword a finding, turn a can't-verify into a miss for its own code. If it then returns null, the engine's own rule for the kind reads the claim as usual |

**`ClaimReading`**, what a reader returns:

| Factory | When |
| --- | --- |
| `Found(TypeNode type)` | `type.exists`: the element's type, found where the engine wouldn't look (a house name) |
| `Found(MemberNode member)` | `member.exists`: the element's member, found where the engine wouldn't look |
| `Found(object located, Span at)` | An existence kind of the module's own; claims waiting on it get `located` through `Located<T>()` |
| `Stated(string value, Span at)` | The code states this value here; the kind's comparer compares it |
| `Compared(string actual, Span at, bool same, string? message = null)` | The reader compared it itself; `message` words the finding and its fix |
| `Absent(Span? at, string? value = null)` | The code doesn't state it; with a value the silence is that value (`"false"`), without one the claim is contradicted |
| `Missing(string where, string searched)` | Existence kind: not in the code; the finding says where was searched for what |
| `Defaulted(string value, Span at, string? unstated = null)` | Not stated, so the framework's default applies |
| `OutOfScope(string file)` | The code that would state it is in a file the Drift Scope leaves out |
| `CantVerify(string reason, string detail, Span? at = null, IReadOnlyList<Span>? candidates = null)` | It can't be read: `unresolved`, `ambiguous`, ... |

`reading.Through(spans)` adds the other code it was read through (linked from the element); `reading.Correcting(new ModelCorrection(kind, element) { ... })` gives the model change a contradiction needs, only when the code settles it.

A reading is readable, so a reader can adjust what `ReadNext()` gave: `From` (`found`, `code`, `compared:same`, `compared:different`, `absent`, `missing`, `default`, `outOfScope`, `cantVerify`), `Value`, `At`, `Reason`, `Detail` (for `outOfScope`, the file), `Candidates`, `Searched`, `Located`, `Message`, `Code`, `Corrections`.

## Refiners

```csharp
public interface IMemberRefiner
{
    IReadOnlyCollection<string> Kinds { get; }
    MemberNode? Refine(ClaimContext context); // context.Member as read; return member with { Type = ..., Parameters = ... }, or null
}
```

A refiner changes what every reader of its kinds sees, stock ones included, so the stock comparison runs as usual: a house `Http.created(body)` helper becomes the method's return type for `operation.returns`.

## Kinds and claim sources

`KindDefinition(string Kind, string Label, string ValueType = "text", string Comparer = "exact", string Stated = "always", bool Existence = false)`:

- `ValueType`: `text`, `bool`, `number`, `set` or `presence`.
- `Comparer`: `exact`, `ignoreCase`, `number`, `set`, `subset`, or a `Comparers` name; `ItemComparer` (init) for a set's items.
- `Stated`: `always`, or `whenSet` (no claim when the model leaves it empty).
- `Existence`: the claim is that the element is in the code at all.

`IClaimSource.Claims(ModelContext model)` returns `ClaimSpec`s: `Designer`, `Element`, `Kind` (required); `Expected` (canonical text), `Value` (the reader's `ExpectedValue`), `Discriminator` (one of several claims of the kind on the element), `DependsOn` and `WaitsOn` (`ClaimRef(designer, elementId, kind)`), `Source` (what the finding says states it), `Bindings`, `Area`. A spec with a pack claim's designer, element and kind replaces it.

**`ModelContext`:** `Designers`; `Packages(designer)`; `Elements(designer)` and `Elements(designer, type)`, each before its children; `References(designer)` and `ReferencedElements(designer)` (other applications' packages, read only); `Owner(element)`; `Links(element, associationType)` (each `ModelLink(End, Target)`); `HasStereotype(element, name)`; `Stereotype(element, name, property)`.

## Packs

A pack is JSON, embedded in the module (`<EmbeddedResource Include="Drift\*.pack.json" LogicalName="%(Filename)%(Extension)" />`):

```json
{
  "id": "acme.orders", "version": "1.0.0",
  "requires": [{ "id": "intent.services", "version": "^1.0.0" }],
  "designers": ["Services"],
  "kinds": [{ "kind": "command.identified", "label": "identified command", "valueType": "bool", "comparer": "exact", "stated": "always" }],
  "vocabulary": { "Services": { "designer": "Services", "entries": [
    { "kind": "command.identified", "for": { "element": "Command" }, "value": "hasStereotype('Identified Command')",
      "dependsOn": "type.exists", "source": "the command's Identified Command stereotype" }
  ], "nonClaims": [{ "for": { "stereotype": "Cache Settings" }, "reason": "runtime configuration, not code" }] } },
  "conventions": { "Services": { "designer": "Services", "types": {
    "Repository": { "typeKinds": ["interface", "class"], "name": "{Name}Store", "locations": ["src/{FolderPath}/**"], "states": ["method"] }
  } } }
}
```

- **A vocabulary entry:** `kind`; `for` with one of `element`, `association` or `associationEnd`, and optional `where`; `value` (an expression; none for a kind read from the code alone); `dependsOn` (a kind on the same element, or `parent:<kind>`), `waitsOn` (kinds); `bindings` (names to expressions, for readers); `each` and `discriminator` for one claim per item of a list; `source` (the finding's wording); `area` per designer section.
- **Expressions** evaluate against the element: `self`, `name`, `id`, `specialization`, `comment`, `parent`, `package`, `folderPath`, `type` (`.name`, `.element`, `.isCollection`, `.isNullable`), `abstract`, `static`, `value`, `genericTypes`; on an association end `source`, `target`, `otherEnd`, `isSource`, `isTarget`, `multiplicity`, `isNavigable`, `element`. Functions: `stereotype('X').Prop`, `hasStereotype('X')`, `exists(x)`, `associations('Type')`, `children('Type')`, `enclosing('Type')`, `inherited(...)`, `if(c, a, b)`, `split`, `join`, `count`, `lower`, `upper`, `camel`, `pascal`, `kebab`, `trimStart`, `trimEnd`, `replace`, `before`, `afterLast`, `number`, `where(...)`, `map(...)`, with `??`, comparisons, `&&`, `||` and `!`.
- **A type convention** (`conventions.<Designer>.types.<Element type>`): `typeKinds`, `name` (`{Name}` pattern), `locations` (globs, `{Name}` and `{FolderPath}`), `states` (member kinds `unmodelled.member` reports), `uniqueNames` (`true` when the designer names the element type's members uniquely, so `unmodelled.member` asks for only one of a type's overloads), `typeParameters` (`false` when the designer's Allow Generic Types is off for the element type, so `unmodelled.member` doesn't ask for a member typed by its class's own type parameter), and `find` with `files` to narrow `optin/unmodelled.type`. A house pack's convention overrides a stack's **field by field**: give only the fields that change (`"Store": { "states": ["property"] }`), and the stock pack's others still apply.
- **Other convention lists:** `members` (more code `unmodelled.member` reports: `find`, `files`, `kind`, `name`), `interactions` and `exposed` (for those opt-in rules).
- **Profiles** (`profiles.<language>`) are for a language of the module's own: `types`, `collections`, `async`, `nullable`, `untyped`, `naming`, `typeKinds`.

## The code graph

`context.Code`, a `CodeGraph`:

| Member | Gives |
| --- | --- |
| `Types`, `Files` | Every in-scope `TypeNode` and `FileNode` |
| `TypesNamed(name)`, `TypesNamed(names)` | Types by simple name |
| `TypeFor(TypeRefNode reference, TypeNode from)` | The type a reference names, resolved as the language resolves it; null for a library's |
| `MembersOf(type)` | Its members, then those it inherits, nearest first (constructors aren't inherited) |
| `Bases(type)`, `Supertypes(type)` | Its in-scope base types; every supertype's name |
| `ImplementationsOf(type)` | In-scope types implementing an interface |
| `CallsFrom(type, member, follow?)` | The calls a member makes, then those of the methods of its own type it calls, transitively |
| `Targets(name, receiver, receiverType, arguments, from)` | The methods a call can reach |
| `FieldOf(type, name)` | A field or property, as `FieldRef(Type, Member)` |
| `StringOf(value)`, `ConstantOf(name, from)`, `LiteralOf(name, from)` | A value's string, following constants, interpolation and concatenation |
| `StringOf(value, through)` | The same for a value written in a method the calls in `through` lead to, outermost first, each binding its method's parameters to its arguments; `through` is `CallNode`s, or `(CallNode Call, MemberNode Into)` pairs where the call doesn't say which method runs (one made on an interface runs an implementation's) |
| `MarkupOf(type)` | A component's markup (Razor, Vue, JSX) |
| `ImportsOf(file)`, `TypeOf(import)` | A file's imports |
| `Get<T>()`, `Set<T>(value)` | A reading kept on the graph: a stock one (`CSharpSyntax.Of(graph)?.Trees` for Roslyn trees, `EfCoreModel`) or the module's own |
| `Reindex()` | Call from a `Reader` that changed a type's `Files` or `BaseTypes` after the languages read (a view joining its code-behind), so lookups, bases, supertypes and inherited members are worked out again; adding or removing a file or type needs no call |
| `Unmodellable` | Members no designer can state, with why: `unmodelled.member` never reports them |
| `Unstatable` | Predicates `(elementType, type, member) => reason or null` for members one element type can't state though another describing the same code might (a Proxy's method that sends no request): `unmodelled.member` asks them only of members it would report |
| `StatedByLink` | Members a link states, not a member (an injected service is a Uses): `unmodelled.member` never reports them |
| `ProjectReferences` | Each in-scope project file and the projects it references (C#'s `<ProjectReference>`), relative to the output folder |
| `Failures` | Files a reader couldn't read |

**Nodes:**

- **`TypeNode`:** `Name`, `Namespace`, `Kind` (`class`, `interface`, `record`, `enum`, `component`, ...), `At`, `Files`, `Declarations`, `Attributes`, `Members`, `BaseTypes`, `TypeParameters`, `Access`, `IsAbstract`, `IsStatic`, `IsPartial`.
- **`MemberNode`** (a record: refine with `with`): `Name`, `Kind` (`property`, `field`, `method`, `constructor`, `enumMember`), `Type`, `Parameters`, `Attributes`, `Access`, `Modifiers`, `IsStatic`, `TypeParameters`, `Implements`, `Value`, `Body`, `Calls`, `Creations`, `At`, `Text`.
- **`TypeRefNode`:** `Text`, `Name`, `QualifiedName`, `Arguments`, `IsArray`, `Nullable` (`true`, `false`, `unknown`), `Union`, `Literal`, `Parameters` (a function type's, `(file: Blob) => void`; empty for any other type).
- **`ParameterNode`:** `Name`, `Type`, `Attributes`, `Default`, `IsOptional`, `At`.
- **`AttributeNode`** (also annotations and decorators): `Name` (without `Attribute`), `Arguments` (positional, as written), `Named`, `Values`, `TypeArguments`, `At`.
- **`CallNode`:** `Name`, `Receiver`, `ReceiverType`, `On` (the call it is made on, in a chain), `Arguments` (`ValueNode`s), `TypeArguments`, `Declared` (the type the code declares the call's result as: the typed variable it initializes, `const payload: PushPayload = event.data.json()`, or a cast of it; null for none), `Target` (`CallTarget(Type, Member)` when resolved), `IsReference` (a method handed over, not called here: a C# method group, Java's `orders::place`, JSX's `onClick={load}`), `Canonical`, `At`.
- **`ValueNode`:** `Text`, `Literal`, `Types`, `Creations`, `Function`, `Members`, `Items`, `Parameter`, `Field`, `Call`, `At`.
- **`FunctionNode`** (a body): `Parameters`, `Calls`, `Creations`, `Assignments`, `Returns`, `IsAsync`, `Reads` (values of a known type the body reads, where its language records them: TypeScript's locals' initializers and paths through its own fields).
- **`MarkupNode`:** `Tag`, `Component` (the type a tag names), `Attributes` (`Name`, `Directive`, `Argument`, `Value`, `Literal`), `Children`, `Content`, `DescendantsAndSelf()`.
- **`FileNode`:** `Path`, `Language`, `Project`, `Namespaces`, `Imports`, `Markup`, `TopLevel`.
- **`Span(File, Line, Column?, EndLine?, EndColumn?)`:** paths relative to the output folder, with `/`.

## TypeScript syntax trees

The graph has what TypeScript and JavaScript declare and call. For the code's own shape (an object literal's properties, a JSX element's attributes, an array of route objects), read the tree TypeScript's own parser built, which the engine keeps for every in-scope `.ts`, `.tsx`, `.js`, `.jsx` and `.vue` file. Never parse the text again.

```csharp
using Intent.Modules.Common.DriftEngine.Stacks.TypeScript;

if (TypeScriptSyntax.Of(graph)?.Trees.GetValueOrDefault(type.At.File) is { } file)
{
    foreach (var call in file.Root.Descendants().Where(x => x.Is("CallExpression")
                 && x["expression"] is { Kind: "Identifier", Value: "openModal" }))
    {
        var component = call.List("arguments").FirstOrDefault()?["tagName"]?.Value; // openModal(<LoginForm />)
    }
}
```

- **Nuxt and Nitro apps (`Stacks.Nuxt.NuxtProjects.Of(graph)`):** null when no `nuxt.config` or `nitro.config` is at or above an in-scope file. `For(file)` is the app a file is in, a `NuxtProject` with `Root`, `Source` (its source folder, `app` for Nuxt 4), `Server`, `Shared`, `IsNuxt` (false for a Nitro app), `IsServer(file)`, `Aliases` and `AutoImports(module, user)`. Its auto-imports are already in each file's `Imports`, as `ImportNode`s whose `Module` is `#imports`, so a call of an auto-imported function has its `Target`. A default export of a function, or of a framework helper given one (`export default defineEventHandler(async (event) => { ... })`), is its module's method `default`, with that function's body.
- **`TypeScriptSyntax.Of(graph)`:** null when no TypeScript or JavaScript is in scope. `Trees` is each file's `TypeScriptFile`, by path relative to the output folder. `TypeScriptSyntax.TypeOf(node)` is a type node as the graph's `TypeRefNode`.
- **`TypeScriptFile`:** `Path`, `Text` (a `.vue` file's with all but its scripts blanked, so positions are the file's), `Root` (the `SourceFile`: `Root.List("statements")`), `Errors` (what the parser couldn't read), `SpanOf(start, end)`, `Canonical(start, end)`.
- **`TypeScriptNode`:** `Kind` is its `SyntaxKind`'s name (`ClassDeclaration`, `Identifier`, `JsxSelfClosingElement`), and its properties carry TypeScript's own names, as the TypeScript compiler API documents them. `node["name"]` is the node a property holds and `node.List("members")` the nodes a list property holds (`statements`, `members`, `arguments`, `properties`, `elements`, `modifiers`, `parameters`, `declarations`), null or empty when it holds none. `Value` is an identifier's name, or a string literal's or template part's value with its escapes resolved. `Operator` is an operator's or heritage clause keyword's `SyntaxKind` name, and `Declared` is `const`, `let`, `var` or `using` on a variable list. `Flags` holds the properties that are `true` (`isTypeOnly`). `Has(modifier)` checks a modifier by kind (`ExportKeyword`, `StaticKeyword`). `Is(kind)` checks the node's own kind. `Parent`, `Children`, `Descendants()` and `Ancestors()` walk the tree, in the order the code is written. `Source` is the node as written and `Canonical` its tokens. `Span` is where it is, as findings give it, and `Start` and `End` are positions in `File.Text`.

## Rules and opt-in rules

```csharp
public interface IDriftRule { string Id { get; } IEnumerable<Finding> Check(RuleContext context); }
public interface IOptInRule { string Id { get; } IEnumerable<UnmodelledCode> Find(RuleContext context); } // Id without "optin/"
```

- **`RuleContext`:** `Code`, `Scope`, `Model`, `Claims` (every claim, evaluated), `Elements(designer)`, `ClaimOn(designer, element, kind)`, `TypeOf`/`MemberOf(designer, element)`, `LocatedOf(designer, element, kind)`, `IsLocated(type | member | file | span)`, `ElementOf(type)`, `TypeMatches(model, code)`.
- **`CodeScope`:** `Files` (every file, in or out); `Includes(path)` (read: In or Context); `Checks(path)` (held to the model: In only); `RowOf(path)`, the `DriftScopeRow(Id, Scope, BasePath, Globs, Reason)` that decides the file, null when no row covers it (out of scope, and possibly another application's code); `CodeScope.GlobMatches(glob, path)`, one glob matched as a scope row's line is; `CodeScope.GlobMatches(lines, path)`, a row's lines matched as the row matches them (a `#` line is a comment, a `!` line takes back what it matches, the last matching line decides, no lines match everything). A row's `Globs` are its lines as written, `!` included.
- **`StockOptInRules`:** `All`, and `Find(id)` (without `optin/`). A module's opt-in rule with a stock rule's `Id` replaces it; one that only adjusts it runs the stock rule and keeps what it wants: `StockOptInRules.Find(Id)!.Find(context).Where(...)`.
- **`Finding(string Rule, string Area, string Category, string Severity, string Message, Anchor Subject, ...)`**, with `Anchor(Element?, File?, Line?, Text?)`; `Severity` is `error`, `warning` or `info`.
- **`UnmodelledCode(string? Designer, Span At, string Name, string Message, string? Owner = null, string? Type = null)`**: the engine applies the row's Glob, the exceptions, Context rows and severity overrides.

## Takeovers: when a stock reading is wrong

A house rule may take over any stock reading, through these points only:

| What's wrong | The takeover |
| --- | --- |
| A stock reader misreads a claim (an engine bug, a house pattern) | A `ClaimReader` for that kind that answers only when the code matches the case it fixes (a house attribute, a house name, the misread shape) and returns `null` otherwise, so the stock reading keeps the rest |
| A stock reading is right but needs adjusting for the house's code (where a lookup may look, what a finding says) | A `ClaimReader` that calls `context.ReadNext()` and returns what it makes of that reading |
| The engine can't find an element's code (house names or folders) | A pack type convention (`name`, `locations`); or a `type.exists`/`member.exists` reader returning `Found(...)` |
| A house helper hides what a framework reading should see | A `Refiner` |
| `unmodelled.member` reports a member no construct can state | A `Reader` (`ICodeReader`) adding it to `graph.Unmodellable` with the reason; or, when only one element type can't state it, a predicate added to `graph.Unstatable` |
| `unmodelled.member` reports a member a link states | A `Reader` adding it to `graph.StatedByLink` |
| `unmodelled.member` reports a kind of member an element type can't state at all | A pack type convention giving only `states` (or `uniqueNames`, `typeParameters`) |
| `unmodelled.type` reports types that aren't an element's code (a component's props type) | A type convention's `find` with `files`, which keeps only the types it finds there |
| A stock opt-in rule reports some things the house can't model | An opt-in rule with its `Id` that runs `StockOptInRules.Find(Id)` and drops them |
| A stock rule is wrong as a whole | A rule with its `Id`, copied and changed (the stock one stops running; the SF log says so) |
| Code must be told apart by which scope row covers it | `context.Scope.RowOf(path)` and `CodeScope.GlobMatches` |
| A stock framework's language reads files that are the house framework's, or misses some | A claiming language that claims them with stronger evidence, or the same evidence and a higher `Priority`; the run result's `RunResult.Files`, each a `FileRead` whose `Claimed` says which won and why |

**Every finding can be fixed by a house rule.** The stock engine is a head start, so a module doesn't build the parsers and readers the engine already has; it is never a limit. When no narrow takeover above fits, go wider, in this order, until one does:

1. a `ClaimReader` that answers the whole kind for the house's code;
2. the stock rule or opt-in rule replaced by its `Id`;
3. the framework's files claimed by a claiming language of the module's own;
4. the stock language replaced by one named like it, with a real parser.

A wider takeover is bigger work (size L), never a reason to leave a finding. Replacing a stock part means owning all of what it did: its lookups and readings, for the code it now covers.

**Never:** reflect into the engine's internal types, re-run stock readers by hand where `ReadNext()` does it in the engine's order, reimplement the scope's row matching (`context.Scope.RowOf(path)` and `CodeScope.GlobMatches` do it), or parse source text with regular expressions (a language of the module's own uses a real parser).

**Engine bugs are noted, not left.** Where a stock reading is wrong on plain, standard code, the house rule still fixes it, and the bug is also reported to the Intent team (the claim, the file and line, why the code is right, and the takeover that covers it), so the engine improves and the takeover can go later. The one thing a house rule can't fix is the engine itself crashing, before any extension runs (loading the model, say): that is a failed run, not a finding. Stop, and report it to the Intent team with the SF log's error.

## Running it in a test

`references/HouseRuleTestKit.cs` runs the engine as the Software Factory does, over a model written as JSON:

```csharp
var result = HouseRuleRun.Run(model, files, new HouseRulesDriftExtension());
result.Claims    // each: Kind, Element (the model element's id), Outcome (verified, contradicted, cantVerify), Reason, Reading
result.Findings  // each: Rule (claim/<kind>, optin/<id>, a rule's id), Severity, Message, Subject
```

`HouseRuleRun.Over(folder, model, extensions)` runs over a real output folder, read only.
