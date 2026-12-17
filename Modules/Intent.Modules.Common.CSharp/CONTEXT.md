# Context: Intent.Common.CSharp

## Purpose
Common library support for templates that generate C# — chiefly the fluent `CSharpFile` builder
(`Builder/`), type resolution, and C# style settings. It is consumed as a code library by almost every
C# module, so its public API is a contract with modules this repository cannot see.

## Architectural Decisions
- **Type declarations opt out of an access modifier with `WithoutAccessModifier()`** (3.10.12) — on
  `CSharpClass` (so records too), `CSharpInterface` and `CSharpEnum`, plus `ICSharpClass` / `ICSharpInterface`.
  The name mirrors the member-level `WithoutAccessModifier()` that `CSharpProperty`, `CSharpClassMethod` and
  `CSharpInterfaceMethod` already had, so template authors find one spelling for one concept. Rejected: an
  accessibility enum/setter, which would duplicate the existing `Public()`/`Internal()`/... fluent set; and
  changing the default, which would rewrite every existing consumer's output. `ICSharpEnum` was deliberately
  not given the method because it exposes none of the access-modifier methods.
- **`required` is omitted, not rejected, below C# 11** (3.10.12) — `CSharpProperty` / `CSharpField` render the
  keyword only when `Helpers.SupportsRequiredMembers` says the target project's language version is 11+;
  `IsRequired` still records what the template asked for. This matches how `WithInstantiation` already adapts
  collection initialisers to the language version. The user chose omission over the alternatives: throwing a
  `FriendlyException` (stops generation for projects that merely use a lower `LangVersion`) and always emitting
  (generates code that does not compile). Trade-off accepted: below C# 11 the "must be set" guarantee is lost.
- **Class method modifiers are flags that clear only what C# forbids alongside them** (3.10.12) —
  `CSharpClassMethod` replaced its single `OverrideModifier` slot (where every call overwrote the last) with
  `static` / `new` / `virtual` / `abstract` / `sealed` / `override` flags. Each setter keeps compatible flags and
  clears conflicting ones, so conflicting calls stay last-call-wins — exactly the old output — and only
  compatible pairs (`abstract override`, `new virtual`, `new abstract`, `static new`, `sealed override`) render
  differently. A survey of this repository and Intent.Modules.NET found no template calling a compatible pair on
  one method, so no existing output changed. Rejected: making every modifier additive (would turn existing
  last-call-wins sequences such as `Virtual().Override()` into invalid C#). `Sealed()` also applies `override`,
  because C# rejects `sealed` without it. `OverrideModifier` remains as a computed, rendering-order string.
  `Sealed()` / `IsSealed` are declared on the shared `ICSharpMethodDeclaration<T>` beside `Override()`,
  `Virtual()` and `Abstract()` (the user's call, for consistency), not on the class-only interface; so
  `CSharpInterfaceMethod.Sealed()` is a no-op, matching its existing `Virtual()` / `Abstract()`.

- **Collection items and switch-case statements get a `Parent`, as invocation arguments always had** (3.10.12).
  Without one, `Remove`/`Replace`/`InsertAbove`/`InsertBelow` threw "unknown parent", and `AddInvocation` on an
  item silently built a statement nobody rendered. Rejected: setting a parent on a lambda's expression body as
  well - a parented collection there takes its semicolon decision from the lambda, which is a code block, and
  renders a stray `;`.
- **`AddInvocation` drops the default `;` only when it replaces a collection item.** Giving items a parent made
  `AddInvocation` on an item replace it, and an invocation carries `;` by default - `[a.B();]`. The fix is
  confined to that path, which could not run before, so no existing output changes; the caller's `configure`
  can still add one. Rejected, for blast radius: dropping a trailing `;` from every item when a collection
  renders (changes output for any caller that added an invocation as an item), and dropping it whenever the
  parent is not a code block (`CSharpSwitchCodeBlock` is not one either, and its statements need theirs).
- **Statement search does NOT look inside `CSharpAssignmentStatement.Rhs`, deliberately.** It was changed to and
  then reverted the same day: Intent.Modules.NET builds ~60 assignments with rich right-hand sides and calls
  `FindStatement` ~190 times, and searching the Rhs would change which statement an existing predicate finds
  first. Reach an assigned collection's items in two steps instead - find the assignment, then search its
  `Rhs` - which works now that items know their parent. Adding the Rhs to `Statements` was rejected too:
  `GetText` renders the `Rhs` field, so edits made through the list would not render.

- **A `C#` stereotype `Namespace` replaces the whole `GetNamespace` result, `additionalFolders` included**
  (3.11.0) — `ModelHasFolderTemplateExtensions.GetNamespace<TModel>` returns the trimmed value verbatim when the
  model carries a `C#` stereotype with a non-blank `Namespace`. A type reference to such an element resolves to
  that namespace alone in the type resolver, so the declaring template must emit exactly it, or declaration and
  references disagree. Rejected: appending `additionalFolders` (an earlier draft did) — the sub-folders the caller
  passes describe the default location, which the override deliberately discards. Blank values fall back to the
  OutputTarget namespace plus parent folders and `additionalFolders`, as before. Covered by `GetNamespaceTests`.
- **The module ships no AI instruction (developer decision, 2026-11-26, 3.11.1).** The `csharp-guidelines`
  static content (the `AIInstructionsTemplate` Static Content Template, role `AI.Context.Instructions`) was removed.
  It only told agents not to add `using` directives that implicit or global usings already cover. Current models
  manage that unprompted, and the instruction was loaded into context in every session. Don't reintroduce a
  general C# instruction here. Guidance worth carrying belongs in a skill that is loaded on demand, or in the module
  whose output it is about.
- **Removing a template needs a migration to remove its Template Outputs: `Migration_03_11_01_Pre_01`.** Intent
  Architect left the removed template's `Template Output` elements in the Codebase Structure designer, both on a
  same-version reinstall and on a real 3.11.0 → 3.11.1 update. They are harmless to the Software Factory, but they
  pile up in every application. The migration deletes Template Outputs named after the removed template id. It is at
  3.11.1-pre.1, not pre.0, because the test applications had already installed pre.0 and a migration runs only when
  an application upgrades past its version. Tested in a scratch copy of `TestMediator.NoEventing`: all four outputs,
  one per harness, were removed and nothing else changed.
- **`Migration_03_11_01_Pre_02` repeats the removal over both output designers.** Template Outputs live in
  whichever output designer the application uses: the Codebase Structure designer, or the Folder Structure designer
  (`Intent.Modules.OutputTargets.Folders`, its own Template Output type). Pre_01 only looked in the first, and the
  rollout found one application (`Intent.Modules.NET/Tests/Infrastructure.Terraform`) whose output sat in a Folder
  Structure designer. Pre_01 had already been installed everywhere, so it could not be changed: pre.2 added a new
  migration covering both designers. Re-cleaning the Codebase Structure designer is a no-op. Any future migration that
  removes Template Outputs must cover both designers from the start.

- **The `C#` stereotype's `Namespace` is normalised where it is read, not where it is emitted** (3.11.2). The
  property is free text and developers paste `My.Namespace;` or `using My.Namespace;` into it. Raw, it reached
  `AddUsing` and produced `using My.Namespace;;`, a stray `;` after the assembly attributes that made the next
  merge fail with the "top-level statements" error. `Utils/CSharpStereotypeNamespace.Normalize` (trim, trailing
  `;`, a leading `using` keyword) is applied at the three readers: `CSharpTypeResolver` (the stereotype branch),
  `CSharpTypesCache.AddFromCSharpStereotypes` and `GetNamespace`. A value that normalises to blank counts as
  blank (`GetNamespace` falls back to the output target). Rejected: making `CSharpUsing` / `CSharpFile.AddUsing`
  strip `;` and `using` itself - it is public API used with arbitrary strings (including `using static` and
  alias forms), and silently rewriting them would hide other callers' bugs while leaving the type cache and
  resolver reading the raw value.
- **Bad `C#` stereotype `Namespace` input also gets a Software Factory warning** (3.11.2, user decision
  2026-12-17: bad input left in the model breaks things later "and they have no idea where or how or why", so
  early validation is essential; start with a gentle warning). `CSharpStereotypeNamespace.NormalizeAndWarn` is what
  the three readers call: it logs `Logging.Log.Warning` naming the element (specialization, name, package) when the
  value needed cleaning up or is not a valid dotted C# namespace (optional `global::`, `@` identifiers allowed),
  once per element per run (`ResetWarnings` in `CSharpTypesCache.OnStart`). It warns, never fails, and never
  changes what is generated. Coverage is the Domain and Services designers up front (the type cache scan) plus any
  element the type resolver or `GetNamespace` meets; the SF runtime API cannot list every designer, so a stereotyped
  element in another designer that nothing references is not warned about. Not possible from a module: a designer
  Validate Function on the stereotype. The `C#` stereotype definition is owned by Intent Architect itself (its
  built-in `Intent.Common.Types` package; module packages only hold a cached copy), so designer-time validation
  needs a platform change. If the warning proves too gentle, the next step is an `ElementException` for the
  invalid-namespace case, not for the clean-up case.
- The Software Factory does not repair a merge-managed file that already contains the stray `;` line (it still
  fails to merge); that line has to be removed by hand once. Known gap: `Intent.Modules.ModuleBuilder`'s
  `Api/ModelerModelType.cs` reads the same stereotype property raw, outside this module, so it is not covered.

## Invariants & Constraints
- **Type declarations default to `public`.** `AccessModifier` starts as `"public "` on `CSharpClass`,
  `CSharpInterface` and `CSharpEnum`; templates across the module ecosystem rely on that without calling
  `Public()`. Opting out must stay explicit.
- **An empty `AccessModifier` means "no modifier".** Ordering in `CSharpFile` and `CSharpClass.Declarations`
  looks each declaration up in `ICSharpStyleSettings.ElementOrder`, which already has a `""` slot (between
  `protected` and `private readonly`), so modifier-less declarations sort deterministically — keep that slot if
  the order list changes.
- **Adding a member to an `ICSharp*` interface is safe only while the builder's own classes and the internal
  `InterfaceWrappers` are the sole implementers.** That held across this repository and Intent.Modules.NET as
  of 3.10.12; re-check before extending the interfaces again.
- **Each new .NET major needs a `GetDefaultLanguageVersion` case and a `latest` / `preview` move** (3.11.0:
  `net11.0` → C# 15, `latest` 14, `preview` 15). An unknown `netN.0` falls back to `preview` with a warning, so
  a missed release degrades rather than throws. Match the `netN.0` form: the bare `net11` case is .NET
  Framework 1.1 (C# 7.3), not .NET 11. `CSharpProjectTests.DescribeGetLanguageVersion` pins both.
- **A `CSharpFile` with no template assumes the latest language features.** Language-version checks in the
  builder must treat "no template / no output target" as supported, so builder-only use (including most of the
  snapshot tests) keeps its existing output.
- **Testing language-version behaviour means mocking `IOutputTarget.GetTargetPath()`.** It is an instance method
  on the SDK interface (not an extension), and `GetProject()` builds the `CSharpProject` from its `[0]` entry;
  left unmocked, NSubstitute returns an empty-metadata target. See `RequiredMemberTests`.
- **A migration looks a designer up with `app.GetDesigners().SingleOrDefault(d => d.Id == id)`, never
  `TryGetDesigner`.** Despite its name, `ApplicationPersistable.TryGetDesigner` throws when the application has no
  such designer, and a migration that throws fails the upgrade while the new version is still recorded, so it never
  runs again for that application. Pre_01 shipped with `TryGetDesigner` and failed on Folder Structure applications;
  it was corrected while still unpublished.
- **Method modifier rendering order is fixed by the compiler, not style.** `CSharpClassMethod` renders access,
  `static`, `new`, `virtual`/`abstract`, `sealed`, `override`, then `partial`, then `async`. `partial` must follow the
  other member modifiers (`partial static` is CS0267, `partial override` is CS1585); `partial async` is accepted,
  so it stays in that order to keep existing output stable. Verified by compiling the
  `MethodModifierTests.ValidModifierCombinationsTest` snapshot.
