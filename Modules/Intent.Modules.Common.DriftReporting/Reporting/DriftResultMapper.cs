using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modules.Common.DriftReporting.Api;
using Sdk = Intent.Engine.Drift;

namespace Intent.Modules.Common.DriftReporting.Reporting
{
    /// <summary>
    /// Adds what the run's reporters reported to the Software Factory's <see cref="Sdk.IDriftReporter"/>. A finding whose
    /// rule was never declared gets a made-up rule with no Theme, so a reporter that declares nothing still appears.
    /// </summary>
    internal static class DriftResultMapper
    {
        public static void Report(DriftCollector collector, string outputRoot, Sdk.IDriftReporter reporter, ITracing log)
        {
            reporter.Describe(collector.Stack, collector.Style);
            reporter.SetThemeOrder(collector.Themes.ToArray());

            foreach (var rule in collector.Rules)
            {
                reporter.AddRule(new Sdk.DriftRule(rule.Id, rule.Name, rule.RuleType)
                {
                    Theme = rule.Theme,
                    Reason = rule.Reason,
                    Severity = Severity(rule.Severity),
                    AreaId = rule.AreaId,
                    DefinedBy = Source(rule.DefinedBy)
                });
            }

            foreach (var area in collector.CodeAreas)
            {
                var codeArea = new Sdk.DriftCodeArea(area.Id, area.Name)
                {
                    Role = area.Role,
                    ParentId = area.ParentId,
                    Path = area.Path
                };
                foreach (var id in area.MayUse)
                {
                    codeArea.MayUse.Add(id);
                }

                reporter.AddCodeArea(codeArea);
            }

            var declared = new HashSet<string>(collector.Rules.Select(x => x.Id), StringComparer.Ordinal);
            foreach (var section in collector.Areas)
            {
                foreach (var finding in section.Findings)
                {
                    var ruleId = finding.RuleId ?? finding.Rule ?? section.Name;
                    if (declared.Add(ruleId))
                    {
                        reporter.AddRule(MadeUpRule(ruleId, finding.Rule ?? section.Name, section));
                    }

                    var file = FileOf(finding.Subject) ?? finding.Against.FirstOrDefault(x => x.Kind == DriftAnchorKind.File);
                    reporter.AddViolation(new Sdk.DriftViolation(ruleId, Severity(finding.Severity), finding.Message, Subject(finding.Subject, outputRoot))
                    {
                        Location = Location(file, finding.CodeLine),
                        SubjectElement = finding.Subject.Kind == DriftAnchorKind.Element ? Source(finding.Subject) : null,
                        FromAreaId = finding.FromArea,
                        ToAreaId = finding.ToArea,
                        AcceptWith = finding.AcceptWith,
                        SuppressionFile = finding.SuppressionFile
                    });
                }
            }

            foreach (var suppression in collector.Suppressions)
            {
                // The Drift tab needs the element or file line that records it; a Text anchor names neither.
                var recordedIn = Source(suppression.RecordedIn);
                if (recordedIn == null)
                {
                    log.Warning($"The {suppression.Kind} of rule {suppression.RuleId} on {Subject(suppression.Covers, outputRoot)} isn't shown on the Drift tab: it names no element or file line that records it.");
                    continue;
                }

                reporter.AddSuppression(new Sdk.DriftSuppression(Kind(suppression.Kind), suppression.RuleId, Subject(suppression.Covers, outputRoot), recordedIn)
                {
                    Location = Location(FileOf(suppression.Code) ?? FileOf(suppression.Covers), suppression.CodeLine),
                    Message = suppression.Message,
                    Reason = suppression.Reason,
                    RecordedBy = suppression.RecordedBy,
                    RecordedAt = suppression.RecordedAt,
                    ReviewBy = suppression.ReviewBy,
                    MatchesViolation = suppression.Kind == DriftSuppressionKind.KnownViolation ? suppression.MatchesViolation : null
                });
            }

            foreach (var (path, reason) in collector.LeftOut)
            {
                reporter.LeaveOut(path, reason);
            }
        }

        /// <summary>
        /// What a finding is about, as the Drift Result names it: an element by its owner-qualified name, a file by its path
        /// relative to the output root (without its line), anything else by its text.
        /// </summary>
        public static string Subject(DriftAnchor anchor, string outputRoot)
        {
            switch (anchor?.Kind)
            {
                case DriftAnchorKind.Element:
                    return string.Join(".", DriftReportRenderer.Owned(anchor.ModelElement).Select(x => x.Name));
                case DriftAnchorKind.File:
                    var path = DriftReportRenderer.FullPath(anchor.FilePath, outputRoot);
                    var root = string.IsNullOrEmpty(outputRoot) ? null : DriftReportRenderer.Root(outputRoot);
                    return root != null && path.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? path[root.Length..] : path;
                case DriftAnchorKind.Text:
                    return anchor.Value;
                default:
                    return string.Empty;
            }
        }

        // Errors win: a made-up rule is an error rule when any of its findings is an error.
        private static Sdk.DriftRule MadeUpRule(string id, string name, DriftArea section) => new(id, name, name)
        {
            Severity = section.Findings.Any(x => (x.RuleId ?? x.Rule ?? section.Name) == id && x.Severity == DriftSeverity.Error)
                ? Sdk.DriftSeverity.Error
                : Sdk.DriftSeverity.Warning
        };

        private static DriftAnchor FileOf(DriftAnchor anchor) => anchor?.Kind == DriftAnchorKind.File ? anchor : null;

        private static Sdk.DriftCodeLocation Location(DriftAnchor file, string codeLine) =>
            file == null ? null : new Sdk.DriftCodeLocation(file.FilePath, file.Line) { CodeLine = codeLine };

        private static Sdk.DriftSource Source(DriftAnchor anchor) => anchor?.Kind switch
        {
            DriftAnchorKind.Element => Sdk.DriftSource.Element(anchor.ModelElement.Id, anchor.ModelElement.Package?.DesignerId),
            DriftAnchorKind.File => Sdk.DriftSource.File(anchor.FilePath, anchor.Line),
            _ => null
        };

        private static Sdk.DriftSeverity Severity(DriftSeverity severity) =>
            severity == DriftSeverity.Warning ? Sdk.DriftSeverity.Warning : Sdk.DriftSeverity.Error;

        private static Sdk.DriftSuppressionKind Kind(DriftSuppressionKind kind) => kind switch
        {
            DriftSuppressionKind.KnownViolation => Sdk.DriftSuppressionKind.KnownViolation,
            DriftSuppressionKind.RuleException => Sdk.DriftSuppressionKind.RuleException,
            DriftSuppressionKind.Approval => Sdk.DriftSuppressionKind.Approval,
            DriftSuppressionKind.WarnOnly => Sdk.DriftSuppressionKind.WarnOnly,
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        };
    }
}
