using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Intent.Modules.Common.DriftReporting.Api;
using Sdk = Intent.Engine.Drift;

namespace Intent.Modules.Common.DriftReporting.Reporting
{
    /// <summary>
    /// A finding as an agent reads it in the drift report and the run's log: its message for a person, then its rule with
    /// the rule's reason, then how to accept it where it can be. That is the <c>intent.drift.accept</c> call, which accepts it
    /// as the Drift tab does, so the Decision Log names the person, the agent and their request; never the Suppression File
    /// entry, as one written by hand names neither the agent nor the request. The Drift tab shows the message alone.
    /// </summary>
    internal static class DriftAgentText
    {
        private const string ReasonToGive = "<why, in the user's words>";
        private const string RequestToGive = "<the user's request, in their words>";

        /// <param name="application">The application's name, as <c>intent.drift.accept</c> takes it; null leaves out how to accept it.</param>
        public static string Of(DriftFinding finding, IReadOnlyList<DriftRule> rules, string application)
        {
            var text = finding.Message;
            if (finding.RuleId != null && rules.FirstOrDefault(x => x.Id == finding.RuleId) is { } rule)
            {
                text += string.IsNullOrWhiteSpace(rule.Reason) ? $" Rule: `{rule.Name}`." : $" Rule: `{rule.Name}` ({rule.Reason.Trim().TrimEnd('.')}).";
            }

            // The Drift tab and intent.drift.accept offer only a finding with both, so the hint does too.
            if (finding.AcceptWith is { } entry && !string.IsNullOrEmpty(finding.SuppressionFile) && !string.IsNullOrEmpty(application))
            {
                var how = $"run {Code(Accept(application, entry))} with Intent Architect's `run_intent_script` tool.";
                text += entry.Kind == Sdk.DriftSuppressionKind.Approval
                    ? $" Only when the user accepts it, {how}"
                    : $" Only when asked to accept it as a known violation, {how}";
            }

            return text;
        }

        /// <summary>
        /// The call that accepts the finding: its rule and key, which find it among the latest check's violations, and the
        /// placeholders for the reason and request the person gives, as a module's own reason would be logged as theirs. The
        /// kind is the finding's own, which the call takes when it is left out.
        /// </summary>
        private static string Accept(string application, Sdk.DriftSuppressionEntry entry)
        {
            var text = $"intent.drift.accept({Json(application)}, {{ rule: {Json(entry.Rule)}, key: {Json(entry.Key)}";
            text += $", reason: {Json(ReasonToGive)}";
            text += entry.ReviewBy is { } reviewBy ? $", reviewBy: {Json(reviewBy.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))}" : "";
            return text + $", userAsked: {Json(RequestToGive)} }})";
        }

        /// <summary>A code span: fenced by two backticks when the text holds one.</summary>
        private static string Code(string text) => text.Contains('`') ? $"`` {text} ``" : $"`{text}`";

        private static string Json(string value) =>
            JsonSerializer.Serialize(value, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }
}
