using System;
using System.IO;
using Intent.Modules.Common.DriftReporting.Api;
using Intent.Modules.Common.DriftReporting.Reporting;
using Shouldly;
using Xunit;

namespace Intent.Modules.Common.DriftReporting.Tests
{
    public class RendererTests
    {
        /// <summary>Every shape the report has, with text that would break MDX if it weren't escaped.</summary>
        internal static DriftCollector Sample()
        {
            var collector = new DriftCollector();
            var domain = collector.Area("Domain Design", new[] { DriftCategory.ModelCode, DriftCategory.CodeCode });
            domain.Log(new DriftFinding(DriftCategory.ModelCode, DriftSeverity.Error,
                "Modelled as `decimal`, but the field `unitPrice` is a `String`.",
                DriftAnchor.Element(Fakes.Element("attr-unit-price", "UnitPrice", Fakes.Element("class-product", "Product", Fakes.Element("folder-catalog", "Catalog", type: "Folder")), "Attribute")),
                DriftAnchor.File("src/main/java/com/eshop/backend/domain/Product.java", 24)));
            domain.Log(new DriftFinding(DriftCategory.ModelCode, DriftSeverity.Warning,
                "The repository extends JpaRepository<Order, Long> and maps {id}; `JpaRepository<Order, Long>` and `a|b` are code, a|b isn't.",
                DriftAnchor.Element(Fakes.Element("class-order", "Order")),
                DriftAnchor.File("D:/Repos/Acme/src/main/java/com/eshop/backend/domain/OrderRepository.java", 7),
                DriftAnchor.Text("`src/main/java/com/eshop/backend/domain`")));

            var architecture = collector.Area("Architecture", new[] { DriftCategory.ModelCode, DriftCategory.CodeCode, DriftCategory.Code });
            architecture.Log(new DriftFinding(DriftCategory.CodeCode, DriftSeverity.Error,
                "Imports `infrastructure.DevDataSeeder`, and Application has no May Depend On arrow to Infrastructure.",
                DriftAnchor.File("src/main/java/com/eshop/backend/application/ProductService.java", 9),
                DriftAnchor.Element(Fakes.Element("layer-application", "Application")),
                DriftAnchor.Element(Fakes.Element("layer-infrastructure", "Infrastructure"))) { Rule = "arch.layer-dependency" });
            architecture.Log(new DriftFinding(DriftCategory.Code, DriftSeverity.Warning,
                "A type in `api` is not a `*Controller`, so no convention covers it: an unmatched ` backtick stays literal.",
                DriftAnchor.File("src/main/java/com/eshop/backend/api/CaseInsensitiveQueryFilter.java")));

            collector.Area("Services", new[] { DriftCategory.ModelCode });
            return collector;
        }

        [Fact]
        public void The_report_matches_its_golden_file()
        {
            var report = DriftReportRenderer.Render("eShop.Backend", "D:/Repos/Acme", Sample());

            Golden.ShouldMatch("DriftReport.mdx", report);
        }

        [Theory]
        [InlineData("JpaRepository<Order, Long>", "JpaRepository&lt;Order, Long&gt;")]
        [InlineData("maps {id}", "maps &#123;id&#125;")]
        [InlineData("a|b", "a\\|b")]
        [InlineData("`a|b`", "`a\\|b`")]
        [InlineData("`JpaRepository<Order, Long>` and `{id}`", "`JpaRepository<Order, Long>` and `{id}`")]
        [InlineData("one ` backtick", "one \\` backtick")]
        [InlineData("see ```List<Order>` here", "see \\`\\`\\`List&lt;Order&gt;\\` here")]
        [InlineData("value `<T>``` end", "value \\`&lt;T&gt;\\`\\`\\` end")]
        [InlineData("a ``b`c`` d", "a ``b`c`` d")]
        [InlineData("pattern `a\\|<b>` here", "pattern \\`a\\\\\\|&lt;b&gt;\\` here")]
        [InlineData("an empty `` span", "an empty \\`\\` span")]
        [InlineData("*not* _emphasis_ [or a link]", "\\*not\\* \\_emphasis\\_ \\[or a link\\]")]
        [InlineData("two\nlines", "two lines")]
        public void Plain_text_is_escaped_for_MDX_except_inside_backticks(string plain, string mdx)
        {
            DriftReportRenderer.Text(plain).ShouldBe(mdx);
        }

        [Fact]
        public void An_agent_reads_a_finding_with_its_rule_and_the_intent_drift_accept_call_that_accepts_it()
        {
            var collector = new DriftCollector();
            collector.DeclareRule(new DriftRule("rule-1", "Must Be Modelled", "Must Be Modelled") { Reason = "Types are designed in Intent." });
            var finding = new DriftFinding(DriftCategory.ModelCode, DriftSeverity.Error, "`Order` isn't in the model.", DriftAnchor.File("src/Order.cs", 3))
            {
                RuleId = "rule-1",
                AcceptWith = new Intent.Engine.Drift.DriftSuppressionEntry(Intent.Engine.Drift.DriftSuppressionKind.KnownViolation, "optin/unmodelled.type", "src/Order.cs", "Order") { Member = "Order" },
                SuppressionFile = "Must Be Modelled__rule1.json"
            };

            // ADO-2603: the call, never a Suppression File entry to write by hand, so the Decision Log names the agent and the request.
            var text = DriftAgentText.Of(finding, collector.Rules, "Acme");
            text.ShouldBe(
                "`Order` isn't in the model. Rule: `Must Be Modelled` (Types are designed in Intent). Only when asked to accept it as a known violation, run " +
                "`intent.drift.accept(\"Acme\", { rule: \"optin/unmodelled.type\", key: \"Order\", reason: \"<why, in the user's words>\", userAsked: \"<the user's request, in their words>\" })` " +
                "with Intent Architect's `run_intent_script` tool.");
            text.ShouldNotContain("Suppressions");
            text.ShouldNotContain("\"kind\"");
            // With no application, as a report written without one, it still names the rule but not how to accept it.
            DriftAgentText.Of(finding, collector.Rules, null).ShouldBe("`Order` isn't in the model. Rule: `Must Be Modelled` (Types are designed in Intent).");
            // A finding with no Suppression File can't be accepted by the Drift tab or the call, so it says nothing of accepting.
            DriftAgentText.Of(new DriftFinding(DriftCategory.ModelCode, DriftSeverity.Error, "`Order` isn't in the model.", DriftAnchor.File("src/Order.cs", 3))
            {
                RuleId = "rule-1",
                AcceptWith = finding.AcceptWith
            }, collector.Rules, "Acme").ShouldNotContain("intent.drift.accept");
        }

        [Fact]
        public void An_approval_is_accepted_when_the_user_accepts_it_with_their_reason_not_the_modules_and_its_review_date_escaped_for_javascript()
        {
            var finding = new DriftFinding(DriftCategory.Code, DriftSeverity.Error, "`Billing` is a new package.", DriftAnchor.File("src/Billing/Billing.csproj", 1))
            {
                AcceptWith = new Intent.Engine.Drift.DriftSuppressionEntry(Intent.Engine.Drift.DriftSuppressionKind.Approval, "policy/new.package", "src/Billing/Billing.csproj", "Billing \"v2\"")
                {
                    Reason = "Agreed with the architects",
                    ReviewBy = new System.DateTime(2027, 3, 17)
                },
                SuppressionFile = "New Packages__rule2.json"
            };

            DriftAgentText.Of(finding, [], "My App").ShouldBe(
                "`Billing` is a new package. Only when the user accepts it, run " +
                "`intent.drift.accept(\"My App\", { rule: \"policy/new.package\", key: \"Billing \\\"v2\\\"\", reason: \"<why, in the user's words>\", reviewBy: \"2027-03-17\", userAsked: \"<the user's request, in their words>\" })` " +
                "with Intent Architect's `run_intent_script` tool.");
        }

        [Fact]
        public void The_report_says_how_to_accept_a_finding()
        {
            var collector = new DriftCollector();
            collector.Area("Domain", new[] { DriftCategory.ModelCode }).Log(new DriftFinding(DriftCategory.ModelCode, DriftSeverity.Error, "`Order` isn't in the model.", DriftAnchor.File("src/Order.cs", 3))
            {
                AcceptWith = new Intent.Engine.Drift.DriftSuppressionEntry(Intent.Engine.Drift.DriftSuppressionKind.KnownViolation, "optin/unmodelled.type", "src/Order.cs", "Order"),
                SuppressionFile = "Must Be Modelled__rule1.json"
            });

            DriftReportRenderer.Render("Acme", "D:/Repos/Acme", collector).ShouldContain("intent.drift.accept(\"Acme\", { rule: \"optin/unmodelled.type\", key: \"Order\"");
        }

        [Fact]
        public void A_heading_links_by_its_slug()
        {
            DriftReportRenderer.Slug("Service Designer Drift").ShouldBe("service-designer-drift");
            DriftReportRenderer.Slug("UI").ShouldBe("ui");
        }
    }

    internal static class Golden
    {
        /// <summary>Compares with <c>Fixtures/Golden</c>; run with <c>DRIFT_GOLDEN=update</c> to capture the actual text instead.</summary>
        public static void ShouldMatch(string relativePath, string actual)
        {
            if (Environment.GetEnvironmentVariable("DRIFT_GOLDEN") == "update")
            {
                var path = Path.Combine(TestsFolder(), "Fixtures", "Golden", relativePath);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, actual);
                return;
            }

            var golden = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Golden", relativePath);
            File.Exists(golden).ShouldBeTrue($"No golden file {relativePath}: run the tests with DRIFT_GOLDEN=update to capture it.");
            actual.ShouldBe(File.ReadAllText(golden).Replace("\r\n", "\n"));
        }

        private static string TestsFolder()
        {
            var folder = new DirectoryInfo(AppContext.BaseDirectory);
            while (folder != null && !File.Exists(Path.Combine(folder.FullName, "Intent.Modules.Common.DriftReporting.Tests.csproj")))
            {
                folder = folder.Parent;
            }

            return folder?.FullName ?? throw new InvalidOperationException("The tests' project folder wasn't found.");
        }
    }
}
