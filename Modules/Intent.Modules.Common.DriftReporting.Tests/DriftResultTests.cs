using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.Modules.Common.DriftReporting.Api;
using Intent.Modules.Common.DriftReporting.FactoryExtensions;
using Intent.Modules.Common.DriftReporting.Reporting;
using Intent.Plugins.FactoryExtensions;
using Intent.Utils;
using NSubstitute;
using Shouldly;
using Xunit;
using Sdk = Intent.Engine.Drift;

namespace Intent.Modules.Common.DriftReporting.Tests
{
    /// <summary>What the module reports to the Software Factory through <c>ReportDrift()</c>.</summary>
    [Collection(nameof(LoggingCollection))]
    public sealed class DriftResultTests : IDisposable
    {
        private const string OutputRoot = "D:/Repos/Acme";
        private readonly ITracing _previous = Logging.Log;
        private readonly RecordingTracing _tracing = new();

        public DriftResultTests()
        {
            Logging.SetTracing(_tracing);
        }

        public void Dispose() => Logging.SetTracing(_previous);

        [Fact(DisplayName = "Declared rules, areas, suppressions and left-out folders map through")]
        public void DeclarationsMapThrough()
        {
            var ruleElement = Element("rule-1", "Domain may not use Infrastructure", "designer-1");
            var collector = new DriftCollector();
            var context = new DriftContext(Fakes.Application(), collector);
            context.ThemeOrder("Boundaries", "Code hygiene");
            context.Describe("C# · .NET", "Layered");
            context.Describe("Java", "Vertical Slice");
            context.DeclareRule(new DriftRule("rule-1", "Domain may not use Infrastructure", "Layer may depend on")
            {
                Theme = "Boundaries", Reason = "Keeps the domain portable", AreaId = "domain", DefinedBy = DriftAnchor.Element(ruleElement)
            });
            context.DeclareRule(new DriftRule("rule-1", "Duplicate", "Other"));
            var domain = new DriftCodeArea("domain", "Domain") { Role = "Domain", ParentId = "core", Path = "src/Domain" };
            domain.MayUse.Add("shared");
            context.DeclareCodeArea(domain);
            context.Suppress(new DriftSuppression(DriftSuppressionKind.KnownViolation, "rule-1", DriftAnchor.File("src/Domain/Order.cs", 12), DriftAnchor.File("intent/known.json", 4))
            {
                CodeLine = "using Infrastructure;", Message = "imports Infrastructure", Reason = "Until the split", RecordedBy = "Sam",
                RecordedAt = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero), ReviewBy = new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero), MatchesViolation = true
            });
            context.Suppress(new DriftSuppression(DriftSuppressionKind.RuleException, "rule-1", DriftAnchor.Text("Generated code"), DriftAnchor.Element(ruleElement)) { MatchesViolation = true });
            context.LeaveOut("src/Generated", "generated");
            var reporter = new RecordingDriftReporter();

            DriftResultMapper.Report(collector, OutputRoot, reporter, new RecordingTracing());

            reporter.Themes.ShouldBe(new[] { "Boundaries", "Code hygiene" });
            (reporter.Stack, reporter.ArchitectureStyle).ShouldBe(("C# · .NET", "Layered"));
            var rule = reporter.Rules.ShouldHaveSingleItem();
            rule.Name.ShouldBe("Domain may not use Infrastructure");
            rule.RuleType.ShouldBe("Layer may depend on");
            rule.Theme.ShouldBe("Boundaries");
            rule.Reason.ShouldBe("Keeps the domain portable");
            rule.Severity.ShouldBe(Sdk.DriftSeverity.Error);
            rule.AreaId.ShouldBe("domain");
            rule.DefinedBy.ElementId.ShouldBe("rule-1");
            rule.DefinedBy.DesignerId.ShouldBe("designer-1");
            var area = reporter.CodeAreas.ShouldHaveSingleItem();
            (area.Id, area.Name, area.Role, area.ParentId, area.Path).ShouldBe(("domain", "Domain", "Domain", "core", "src/Domain"));
            area.MayUse.ShouldBe(new[] { "shared" });
            var known = reporter.Suppressions[0];
            known.Kind.ShouldBe(Sdk.DriftSuppressionKind.KnownViolation);
            (known.Covers, known.Location.FilePath, known.Location.Line, known.Location.CodeLine).ShouldBe(("src/Domain/Order.cs", "src/Domain/Order.cs", (int?)12, "using Infrastructure;"));
            (known.RecordedIn.FilePath, known.RecordedIn.Line).ShouldBe(("intent/known.json", (int?)4));
            (known.Message, known.Reason, known.RecordedBy, known.MatchesViolation).ShouldBe(("imports Infrastructure", "Until the split", "Sam", (bool?)true));
            known.RecordedAt.ShouldBe(new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero));
            known.ReviewBy.ShouldBe(new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero));
            var exception = reporter.Suppressions[1];
            exception.Kind.ShouldBe(Sdk.DriftSuppressionKind.RuleException);
            exception.Covers.ShouldBe("Generated code");
            exception.Location.ShouldBeNull();
            exception.RecordedIn.ElementId.ShouldBe("rule-1");
            exception.RecordedIn.DesignerId.ShouldBe("designer-1");
            exception.MatchesViolation.ShouldBeNull();
            exception.Reason.ShouldBeNull();
            reporter.LeftOut.ShouldHaveSingleItem().ShouldBe(("src/Generated", "generated"));
        }

        [Fact(DisplayName = "A suppression recorded in plain text is left out with a warning, as the Drift tab can't open where it is recorded")]
        public void TextRecordedSuppressionIsLeftOut()
        {
            var collector = new DriftCollector();
            var context = new DriftContext(Fakes.Application(), collector);
            context.Suppress(new DriftSuppression(DriftSuppressionKind.Approval, "rule-1", DriftAnchor.Text("New package"), DriftAnchor.Text("somewhere")));
            var log = new RecordingTracing();
            var reporter = new RecordingDriftReporter();

            DriftResultMapper.Report(collector, OutputRoot, reporter, log);

            reporter.Suppressions.ShouldBeEmpty();
            log.Lines.ShouldHaveSingleItem().ShouldStartWith("Warning: The Approval of rule rule-1");
        }

        [Fact(DisplayName = "An approval maps to the Software Factory's Approval kind")]
        public void ApprovalMapsToApproval()
        {
            var collector = new DriftCollector();
            var context = new DriftContext(Fakes.Application(), collector);
            context.Suppress(new DriftSuppression(DriftSuppressionKind.Approval, "rule-1", DriftAnchor.Text("MediatR"), DriftAnchor.File("intent/Suppressions/Packages__packages.json", 3)));
            var reporter = new RecordingDriftReporter();

            DriftResultMapper.Report(collector, OutputRoot, reporter, new RecordingTracing());

            reporter.Suppressions.ShouldHaveSingleItem().Kind.ShouldBe(Sdk.DriftSuppressionKind.Approval);
        }

        [Fact(DisplayName = "The context reads and saves Suppression Files through the Software Factory's drift reporter")]
        public void SuppressionFilesPassThrough()
        {
            var application = Fakes.Application();
            var reporter = Capture(application);
            var file = new Sdk.DriftSuppressionFile("Packages__packages.json", "Suppressions/Packages__packages.json", new List<Sdk.DriftSuppressionEntry>(), null);
            reporter.Files.Add(file);
            var context = new DriftContext(application, new DriftCollector());
            var entries = new List<Sdk.DriftSuppressionEntry> { new(Sdk.DriftSuppressionKind.KnownViolation, "optin/unmodelled.type", "src/A.cs", "A") };

            context.GetSuppressionFiles().ShouldHaveSingleItem().ShouldBeSameAs(file);
            context.SaveSuppressionFile(file.Name, entries);

            reporter.Saved.ShouldHaveSingleItem().ShouldBe((file.Name, (IReadOnlyList<Sdk.DriftSuppressionEntry>)entries));
        }

        [Fact(DisplayName = "A finding maps to a Violation with its rule, line of code, areas and the entry that would accept it")]
        public void FindingMapsToViolation()
        {
            var collector = new DriftCollector();
            var context = new DriftContext(Fakes.Application(), collector);
            context.DeclareRule(new DriftRule("rule-1", "Domain may not use Infrastructure", "Layer may depend on"));
            context.Area("Architecture").Log(new DriftFinding(DriftCategory.CodeCode, DriftSeverity.Warning, "imports Infrastructure",
                DriftAnchor.File(OutputRoot + "/src/Domain/Order.cs", 12))
            {
                RuleId = "rule-1", CodeLine = "using Infrastructure;", FromArea = "domain", ToArea = "infrastructure",
                AcceptWith = new Sdk.DriftSuppressionEntry(Sdk.DriftSuppressionKind.KnownViolation, "layers/dependency", "src/Domain/Order.cs", "Infrastructure"),
                SuppressionFile = "Domain may not use Infrastructure__rule1.json"
            });
            var reporter = new RecordingDriftReporter();

            DriftResultMapper.Report(collector, OutputRoot, reporter, new RecordingTracing());

            reporter.Rules.ShouldHaveSingleItem();
            var violation = reporter.Violations.ShouldHaveSingleItem();
            (violation.RuleId, violation.Severity, violation.Message, violation.Subject).ShouldBe(("rule-1", Sdk.DriftSeverity.Warning, "imports Infrastructure", "src/Domain/Order.cs"));
            (violation.Location.FilePath, violation.Location.Line, violation.Location.CodeLine).ShouldBe((OutputRoot + "/src/Domain/Order.cs", (int?)12, "using Infrastructure;"));
            (violation.FromAreaId, violation.ToAreaId).ShouldBe(("domain", "infrastructure"));
            violation.AcceptWith.Key.ShouldBe("Infrastructure");
            violation.SuppressionFile.ShouldBe("Domain may not use Infrastructure__rule1.json");
            violation.SubjectElement.ShouldBeNull();
        }

        [Fact(DisplayName = "A finding about a model element names that element, with its designer, as the Violation's subject element")]
        public void ElementFindingSetsSubjectElement()
        {
            var collector = new DriftCollector();
            var context = new DriftContext(Fakes.Application(), collector);
            var order = Element("order", "Order", "domain-designer");
            context.Area("Domain").Log(new DriftFinding(DriftCategory.ModelCode, DriftSeverity.Error, "missing", DriftAnchor.Element(order),
                DriftAnchor.File("src/Domain/Order.cs", 3)));
            var reporter = new RecordingDriftReporter();

            DriftResultMapper.Report(collector, OutputRoot, reporter, new RecordingTracing());

            var violation = reporter.Violations.ShouldHaveSingleItem();
            violation.Subject.ShouldBe("Order");
            (violation.SubjectElement.ElementId, violation.SubjectElement.DesignerId, violation.SubjectElement.FilePath).ShouldBe(("order", "domain-designer", (string)null));
            (violation.Location.FilePath, violation.Location.Line).ShouldBe(("src/Domain/Order.cs", (int?)3));
        }

        [Fact(DisplayName = "A finding of a rule never declared gets a made-up rule with no Theme")]
        public void UndeclaredRuleIsMadeUp()
        {
            var collector = new DriftCollector();
            var context = new DriftContext(Fakes.Application(), collector);
            var order = Fakes.Element("order", "Order");
            context.Area("Domain").Log(new DriftFinding(DriftCategory.ModelCode, DriftSeverity.Error, "missing", DriftAnchor.Element(order)) { Rule = "domain.missing-class" });
            context.Area("Domain").Log(new DriftFinding(DriftCategory.ModelCode, DriftSeverity.Warning, "odd", DriftAnchor.Text("Thing")));
            var reporter = new RecordingDriftReporter();

            DriftResultMapper.Report(collector, OutputRoot, reporter, new RecordingTracing());

            reporter.Rules.Select(x => (x.Id, x.Name, x.RuleType, x.Theme, x.AreaId, x.Severity)).ShouldBe(new[]
            {
                ("domain.missing-class", "domain.missing-class", "domain.missing-class", (string)null, (string)null, Sdk.DriftSeverity.Error),
                ("Domain", "Domain", "Domain", null, null, Sdk.DriftSeverity.Warning)
            });
            reporter.Violations.Select(x => (x.RuleId, x.Subject)).ShouldBe(new[] { ("domain.missing-class", "Order"), ("Domain", "Thing") });
        }

        [Fact(DisplayName = "Reporters that find nothing still call ReportDrift, so the application has drift checks")]
        public void CleanRunReportsEmptyResult()
        {
            var application = Fakes.Application();
            var reporter = Capture(application);

            Run(application, new DriftChecks(), new FakeReporter("Clean", 0, _ => { }));

            application.Received(1).ReportDrift();
            reporter.Rules.ShouldBeEmpty();
            reporter.Violations.ShouldBeEmpty();
        }

        [Fact(DisplayName = "With no reporters ReportDrift is never called, so the application has no drift checks")]
        public void NoReportersReportNothing()
        {
            var application = Fakes.Application();
            Capture(application);

            Run(application, new DriftChecks());

            application.DidNotReceive().ReportDrift();
        }

        [Fact]
        public void Every_reporter_reports_into_one_result_once_per_run()
        {
            var application = Fakes.Application();
            var reporter = Capture(application);
            var first = new FakeReporter("First", 0, c => c.DeclareRule(new DriftRule("a", "A", "T")));
            var second = new FakeReporter("Second", 1, c => c.Area("Arch").Log(new DriftFinding(DriftCategory.Code, DriftSeverity.Error, "m", DriftAnchor.Text("s")) { RuleId = "a" }));

            Run(application, new DriftChecks(), first, second);

            application.Received(1).ReportDrift();
            reporter.Rules.Select(x => x.Id).ShouldBe(new[] { "a" });
            reporter.Violations.ShouldHaveSingleItem().RuleId.ShouldBe("a");
        }

        private static RecordingDriftReporter Capture(IApplication application)
        {
            var reporter = new RecordingDriftReporter();
            application.ReportDrift().Returns(reporter);
            application.ClearReceivedCalls();
            return reporter;
        }

        private static IElement Element(string id, string name, string designerId)
        {
            var element = Fakes.Element(id, name);
            var package = Substitute.For<IPackage>();
            package.DesignerId.Returns(designerId);
            element.Package.Returns(package);
            return element;
        }

        private static void Run(IApplication application, DriftChecks checks, params DriftReporterBase[] reporters)
        {
            var extensions = reporters.Cast<object>().Prepend(checks).Cast<IExecutionLifeCycle>().ToList();
            foreach (var step in new[] { ExecutionLifeCycleSteps.Start, ExecutionLifeCycleSteps.BeforeTemplateRegistrations, ExecutionLifeCycleSteps.AfterTemplateExecution })
            {
                extensions.ForEach(x => x.OnStep(application, step));
            }
        }

        /// <summary>Records what is added to it, as the Software Factory's drift reporter receives it.</summary>
        private sealed class RecordingDriftReporter : Sdk.IDriftReporter
        {
            public List<Sdk.DriftRule> Rules { get; } = new();
            public List<Sdk.DriftCodeArea> CodeAreas { get; } = new();
            public List<Sdk.DriftViolation> Violations { get; } = new();
            public List<Sdk.DriftSuppression> Suppressions { get; } = new();
            public List<(string Path, string Reason)> LeftOut { get; } = new();
            public List<string> Themes { get; } = new();
            public string Stack { get; private set; }
            public string ArchitectureStyle { get; private set; }
            public List<Sdk.DriftSuppressionFile> Files { get; } = new();
            public List<(string Name, IReadOnlyList<Sdk.DriftSuppressionEntry> Entries)> Saved { get; } = new();

            public IReadOnlyList<Sdk.DriftSuppressionFile> GetSuppressionFiles() => Files;
            public void SaveSuppressionFile(string name, IReadOnlyList<Sdk.DriftSuppressionEntry> entries) => Saved.Add((name, entries));
            public void AddRule(Sdk.DriftRule rule) => Rules.Add(rule);
            public void AddCodeArea(Sdk.DriftCodeArea area) => CodeAreas.Add(area);
            public void AddViolation(Sdk.DriftViolation violation) => Violations.Add(violation);
            public void AddSuppression(Sdk.DriftSuppression suppression) => Suppressions.Add(suppression);
            public void LeaveOut(string path, string reason = null) => LeftOut.Add((path, reason));
            public void SetThemeOrder(params string[] themes) => Themes.AddRange(themes);

            public void Describe(string stack, string architectureStyle)
            {
                Stack ??= stack;
                ArchitectureStyle ??= architectureStyle;
            }
        }
    }
}
