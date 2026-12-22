### Version 1.1.0

- New Feature: Reporters can declare the rules they check (`DeclareRule`), the areas of code they know (`DeclareCodeArea`), the known violations, rule exceptions, approvals and warn-only rules they honoured (`Suppress`), read and save the application's Suppression Files through the Software Factory (`GetSuppressionFiles`, `SaveSuppressionFile`), the folders they left out (`LeaveOut`), the application's stack and architecture style (`Describe`) and their Themes' order (`ThemeOrder`). A finding can name its declared rule (`RuleId`), its line of code (`CodeLine`), the code areas it runs from and to (`FromArea`, `ToArea`), and the Suppression File entry that would accept it with the file it goes in (`AcceptWith`, `SuppressionFile`), so the Drift tab can accept it.
- New Feature: After the reporters run, the module reports what they checked to the Software Factory through `ReportDrift()`, which feeds Intent Architect's Drift tab. A finding about a model element names that element as its violation's subject. A finding whose rule was never declared appears under a rule made up from its `Rule` or its report Area, with no Theme. An application whose reporters found nothing reports an empty result, so it reads as holding. The drift report and the CI/CD failure are unchanged.
- Improvement: The drift report and a CI/CD run's log give each finding with its declared rule and the rule's reason, and, for a finding that can be accepted, the `intent.drift.accept` call that accepts it as the Drift tab does, asking for the user's reason and their request in their own words, so an agent knows when and how to accept it and Intent Architect's Decision Log names the person, the agent and the request. They never give a Suppression File entry to write by hand. The Drift tab shows the finding's message alone.
- Improvement: Requires Intent Architect 5.5.0 or later and Intent.SoftwareFactory.SDK 3.18.0, the first with `ReportDrift` and Suppression Files.

### Version 1.0.2

- Fixed: A run with drift warnings but no errors logged a warning and wrote a drift report, so it listed a report as a change every run. Warnings are now reported only alongside an error.
- Improvement: The drift report is now written to the `.intent` folder beside the solution's `.isln`, at `.intent/drift/<application>/DriftReport.mdx`, instead of the `.cache` folder, and the drift report AI instruction names that path; a run deletes the report an earlier version left in `.cache/drift`.
- Improvement: Requires Intent Architect 5.4.1 or later, which tells the module a CI/CD run apart directly.
- Improvement: The drift report AI instruction says that a drift engine error which correcting the code or the model can't resolve is cleared by extending the engine with house rules, using the `create-custom-guardrails` skill.

### Version 1.0.1

- Improvement: A finding about a member names it with what owns it, `Order.Total`, each part a link to its element, in the report and in the log.
- Fixed: The drift report AI instruction, which every application in a solution writes to the same file, named the report path of whichever application ran last, so each application's Software Factory run changed it. It now names `.cache/drift/<Application Name>/DriftReport.mdx`.

### Version 1.0.0

- New Feature: One drift report per application. Modules that check the model and the code for drift subclass `DriftReporterBase` and add their findings to named Areas; this module runs them after template execution, logs one error when there are drift errors, or one warning when there are only drift warnings, with each Area's counts and the report's path, and stages the report at `.cache/drift/<application>/DriftReport.mdx` when there are findings. In a CI/CD run (`--param ensure-no-outstanding-changes=true`) the report isn't written, so the error lists every finding, and a drift error ends the run with an exception once every finding is logged, so the pipeline fails.
- New Feature: An always-on AI instruction that tells agents where drift findings appear after a run and how to read the report.
