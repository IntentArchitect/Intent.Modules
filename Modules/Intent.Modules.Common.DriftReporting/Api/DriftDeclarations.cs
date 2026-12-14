using System;
using System.Collections.Generic;

namespace Intent.Modules.Common.DriftReporting.Api
{
    /// <summary>A rule a reporter checks, declared so the Drift tab shows it whether or not anything violates it.</summary>
    public sealed class DriftRule
    {
        /// <param name="id">Stable across runs: the id of the element that defines the rule, else the reporter's own rule id.</param>
        /// <param name="name">The rule's name.</param>
        /// <param name="ruleType">The kind of rule, shared by every rule of that kind in every application.</param>
        public DriftRule(string id, string name, string ruleType)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Name = name ?? id;
            RuleType = ruleType ?? name ?? id;
        }

        public string Id { get; }
        public string Name { get; }
        public string RuleType { get; }

        /// <summary>The Theme it is grouped under; none shows it under Other.</summary>
        public string Theme { get; set; }

        /// <summary>Why the rule exists, where it records a reason.</summary>
        public string Reason { get; set; }

        /// <summary>Whether violating it is an error or a warning.</summary>
        public DriftSeverity Severity { get; set; } = DriftSeverity.Error;

        /// <summary>The id of the code area it covers; none means it covers all code.</summary>
        public string AreaId { get; set; }

        /// <summary>The designer element or file that defines it.</summary>
        public DriftAnchor DefinedBy { get; set; }
    }

    /// <summary>An area of code a reporter knows, e.g. a layer.</summary>
    public sealed class DriftCodeArea
    {
        /// <param name="id">Stable across runs.</param>
        /// <param name="name">The area's name.</param>
        public DriftCodeArea(string id, string name)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Name = name ?? id;
        }

        public string Id { get; }
        public string Name { get; }

        /// <summary>Its role, e.g. <c>Domain</c>, where known.</summary>
        public string Role { get; set; }

        /// <summary>The id of the area that contains it, where one does.</summary>
        public string ParentId { get; set; }

        /// <summary>The ids of the areas it may use.</summary>
        public IList<string> MayUse { get; } = new List<string>();

        /// <summary>The folder it covers: absolute, or relative to the application's output root.</summary>
        public string Path { get; set; }
    }

    /// <summary>The kinds of suppression.</summary>
    public enum DriftSuppressionKind
    {
        /// <summary>A violation accepted for now, to be fixed later.</summary>
        KnownViolation,

        /// <summary>Code the rule deliberately does not cover.</summary>
        RuleException,

        /// <summary>A change a person approved, such as a new package.</summary>
        Approval,

        /// <summary>A rule turned down from an error to a warning.</summary>
        WarnOnly
    }

    /// <summary>A known violation, rule exception, approval or warn-only rule a reporter honoured.</summary>
    public sealed class DriftSuppression
    {
        /// <param name="kind">The kind of suppression.</param>
        /// <param name="ruleId">The id of the rule it suppresses.</param>
        /// <param name="covers">
        /// What it covers. A known violation gives the subject of the finding it accepts, so the two are matched.
        /// </param>
        /// <param name="recordedIn">The designer element, or file line, that records it.</param>
        public DriftSuppression(DriftSuppressionKind kind, string ruleId, DriftAnchor covers, DriftAnchor recordedIn)
        {
            Kind = kind;
            RuleId = ruleId ?? throw new ArgumentNullException(nameof(ruleId));
            Covers = covers ?? throw new ArgumentNullException(nameof(covers));
            RecordedIn = recordedIn ?? throw new ArgumentNullException(nameof(recordedIn));
        }

        public DriftSuppressionKind Kind { get; }
        public string RuleId { get; }
        public DriftAnchor Covers { get; }
        public DriftAnchor RecordedIn { get; }

        /// <summary>The file and line of the code it covers, when <see cref="Covers"/> is not that file.</summary>
        public DriftAnchor Code { get; set; }

        /// <summary>The text of the line of code it covers.</summary>
        public string CodeLine { get; set; }

        /// <summary>The message of the finding it accepts, where there is one.</summary>
        public string Message { get; set; }

        /// <summary>Its reason, only where the suppression records one.</summary>
        public string Reason { get; set; }

        /// <summary>Who recorded it, only where the suppression records it.</summary>
        public string RecordedBy { get; set; }

        /// <summary>When it was recorded, only where the suppression records it.</summary>
        public DateTimeOffset? RecordedAt { get; set; }

        /// <summary>Its Review Date, only where the suppression records one.</summary>
        public DateTimeOffset? ReviewBy { get; set; }

        /// <summary>For a known violation: whether it still matches a finding in the code.</summary>
        public bool? MatchesViolation { get; set; }
    }
}
