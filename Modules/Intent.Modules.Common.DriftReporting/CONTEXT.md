# Context: Intent.Common.DriftReporting

## Purpose

Gives an application one drift report. Reporter modules subclass `DriftReporterBase` and add findings to named Areas; this module runs them after template execution, logs one error or warning summarising each Area, and stages `DriftReport.mdx` when there are findings. It also generates the always-on `drift-report` AI instruction that says where the report is.

## Architectural Decisions

- **The report lives in `.intent/drift/<application>/DriftReport.mdx` beside the solution's `.isln` (user decision, 2026-11-26, from 1.0.2-pre.0).** Before that it was `.cache/drift/<application>/`. The sub-path stayed the same; only the root folder changed. Intent's solution `.gitignore` ignores both `**/.intent/*` and `.cache/`, so the report stays out of git. Only the report moved: the per-machine baselines other modules keep in `.cache` (for example Intent.Common.Drift's `.cache/guardrails/<application>/`) stay where they are.
- **A run deletes the report an earlier version left in `.cache/drift/<application>/`** (`DriftReports.LegacyFullPath`, in `DriftChecks.DeleteLastReport`). Otherwise consumers updating from 1.0.0 would keep a stale report that an agent could find and trust. The deletion runs whenever the current report is deleted, at the start of every run outside CI/CD.
- **Paths that guidance shows are relative to the parent of the solution folder** (`DriftReports.RelativePath`, e.g. `intent/.intent/drift/eShop/DriftReport.mdx`), never absolute, because guidance is committed and absolute paths differ per machine. The AI instruction uses `<Application Name>` in place of the name (`GuidancePath`), because every application of a solution writes the same file.

- **A CI/CD run is read with `ISoftwareFactoryExecutionContext.GetParameter("ensure-no-outstanding-changes")`, built against Intent.SoftwareFactory.SDK 3.16.0 (user decision, 2026-11-26, from 1.0.2-pre.0).** Up to 1.0.1 the module built against SDK 3.14.0-pre.0 and found `GetParameter` by reflection. 3.16.0 is the first SDK with the method, and it raises `supportedClientVersions` to `[5.4.1-a,6.0.0)`: the Software Factory refuses a lower floor for that SDK. Don't go back to reflection to keep an older floor.

## Module Interactions

- **Reporter modules** (Intent.Common.DriftEngine, Intent.Common.Drift) reference this module's assembly as the `Intent.Modules.Common.DriftReporting` NuGet package to compile, and depend on the module in their `.imodspec` for the runtime copy. The package and the module share one version. From 1.0.2-pre.0 the package depends on Intent.SoftwareFactory.SDK 3.16.0, so a reporter that references the SDK directly at a lower version hits NU1605 once it moves to this package: Intent.Common.Drift (SDK 3.14.0, on DriftReporting 1.0.0-pre.0) has to raise its SDK reference when it moves. Intent.Common.DriftEngine is on SDK 3.17.0.
- **Intent.Common.Drift's guidance** gets the report path from `DriftReports.RelativePath`, but its own prose names the folder ("in the `.cache` folder beside the solution's `.isln` file"). When the report's location changes, that prose has to change with Drift's dependency on this module, or Drift's guidance contradicts itself.
