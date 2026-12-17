using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Intent.Modules.Common.DriftReporting.Api;
using Sdk = Intent.Engine.Drift;

namespace Intent.Modules.Common.DriftReporting.Reporting
{
    /// <summary>
    /// A finding as an agent reads it in the drift report and the run's log: its message for a person, then its rule with
    /// the rule's reason, then how to accept it where it can be. The Drift tab shows the message alone.
    /// </summary>
    internal static class DriftAgentText
    {
        private const string ReasonToGive = "<why, in the user's words>";

        /// <param name="suppressionsFolder">The application's Suppressions folder; null leaves out how to accept it.</param>
        public static string Of(DriftFinding finding, IReadOnlyList<DriftRule> rules, string suppressionsFolder)
        {
            var text = finding.Message;
            if (finding.RuleId != null && rules.FirstOrDefault(x => x.Id == finding.RuleId) is { } rule)
            {
                text += string.IsNullOrWhiteSpace(rule.Reason) ? $" Rule: `{rule.Name}`." : $" Rule: `{rule.Name}` ({rule.Reason.Trim().TrimEnd('.')}).";
            }

            if (finding.AcceptWith is { } entry && !string.IsNullOrEmpty(finding.SuppressionFile) && !string.IsNullOrEmpty(suppressionsFolder))
            {
                var file = $"{suppressionsFolder.Replace('\\', '/').TrimEnd('/')}/{finding.SuppressionFile}";
                text += entry.Kind == Sdk.DriftSuppressionKind.Approval
                    ? $" Only when the user accepts it, add {Code(Entry(entry))} to `{file}`."
                    : $" Only when asked to accept it as a known violation, add {Code(Entry(entry))} to `{file}`.";
            }

            return text;
        }

        /// <summary>The entry as its Suppression File holds it, asking for the reason a person gives where it has none.</summary>
        private static string Entry(Sdk.DriftSuppressionEntry entry)
        {
            var kind = entry.Kind == Sdk.DriftSuppressionKind.Approval ? "approval" : "knownViolation";
            var text = $"{{ \"kind\": {Json(kind)}, \"rule\": {Json(entry.Rule)}, \"file\": {Json(entry.File)}";
            text += string.IsNullOrEmpty(entry.Member) ? "" : $", \"member\": {Json(entry.Member)}";
            text += $", \"key\": {Json(entry.Key)}";
            text += entry.Description is null ? "" : $", \"description\": {Json(entry.Description)}";
            text += $", \"reason\": {Json(string.IsNullOrWhiteSpace(entry.Reason) ? ReasonToGive : entry.Reason)}";
            text += entry.ReviewBy is { } reviewBy ? $", \"reviewBy\": {Json(reviewBy.ToString("yyyy-MM-dd"))}" : "";
            return text + " }";
        }

        /// <summary>A code span: fenced by two backticks when the text holds one.</summary>
        private static string Code(string text) => text.Contains('`') ? $"`` {text} ``" : $"`{text}`";

        private static string Json(string value) =>
            JsonSerializer.Serialize(value, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }
}
