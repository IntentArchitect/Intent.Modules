# Architecture layers in the house module

Built only when the user asks for them: the concern `Architecture` of the repository's one house module (`Drift/Architecture/`), in the same pass as its other rules (SKILL.md § "One module, one pass"), and installed into every consumer.

- **Designer:** it extends Codebase Structure through a package extension on the Root Folder, named **Architecture Root Folder** ("Root Folder" generated a class inheriting from itself). `Intent.Modelers.CodebaseStructure` installs no Module Builder metadata, so reference that module.s Module Builder package from the house module.s own.
- **Elements:** **Layer** (context menu "Add Layer"), with the **Layer Settings** stereotype's **Path**: the Layer's folder, relative to the application's output location, forward slashes, no leading or trailing `/`, no `..`.
- **Association:** **May Depend On**, Layer to Layer (context menu "New May Depend On"), with non-unique end names so one Layer can depend on several.
- **Validate Function on Layer:** it has a Path; the Path is well formed; no sibling Layer has the same Path; no arrow to itself.
- **AI rules** on the designer, Layer and May Depend On: model Layers from today's folders and imports; the arrow is the permission; never add an arrow or a Layer just to make a violation go away, ask.
- **Pack:** one kind, `layer.exists` (`valueType` presence, `existence` true), claimed on each Layer from its Path.
- **`LayerReader`:** no Path is can't verify; an in-scope file under the Path verifies it; files there that the Drift Scope leaves out are can't verify; none at all is missing (a stale Layer).
- **`ImportRule`** (`IDriftRule`, with an `Id` such as `architecture/import`): a file belongs to the Layer with the longest matching Path, a namespace to the Layers whose files declare it. An import of a namespace only other Layers declare needs a May Depend On arrow to one of them, or it is an error at the import's line, worded with both fixes (remove the import, or add the arrow). A namespace no Layer declares is ignored. It reads the graph's files, namespaces and imports, so any language whose reader fills them works.
- **`Reads`:** Layer Settings and May Depend On.
- **Opt-in by modelling.** With no Layer, nothing is checked; a file in no Layer is an info line in the SF log, not drift. The Drift Scope decides what is read: don't rebuild the retired Architecture Scope.
- **Baseline:** draw an arrow for every import the code has today, so the first run is clean. Forbidding a dependency is a later change: fix the code, then remove the arrow.
- **Proof:** plant a Domain to Infrastructure import, then a wrong Layer Path: each is one finding.
