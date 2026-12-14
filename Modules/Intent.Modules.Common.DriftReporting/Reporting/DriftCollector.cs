using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Modules.Common.DriftReporting.Api;
using Sdk = Intent.Engine.Drift;

namespace Intent.Modules.Common.DriftReporting.Reporting
{
    /// <summary>Everything the run's reporters reported, by Area, in the order the Areas were first asked for.</summary>
    internal sealed class DriftCollector
    {
        private readonly List<DriftArea> _areas = new();
        private readonly List<DriftRule> _rules = new();
        private readonly List<DriftCodeArea> _codeAreas = new();
        private readonly List<DriftSuppression> _suppressions = new();
        private readonly List<(string Path, string Reason)> _leftOut = new();
        private readonly List<string> _themes = new();

        public IReadOnlyList<DriftArea> Areas => _areas;

        public IEnumerable<DriftFinding> Findings => _areas.SelectMany(x => x.Findings);

        public IReadOnlyList<DriftRule> Rules => _rules;
        public IReadOnlyList<DriftCodeArea> CodeAreas => _codeAreas;
        public IReadOnlyList<DriftSuppression> Suppressions => _suppressions;
        public IReadOnlyList<(string Path, string Reason)> LeftOut => _leftOut;
        public IReadOnlyList<string> Themes => _themes;
        public string Stack { get; private set; }
        public string Style { get; private set; }

        public void DeclareRule(DriftRule rule)
        {
            if (rule != null && _rules.All(x => x.Id != rule.Id))
            {
                _rules.Add(rule);
            }
        }

        public void DeclareCodeArea(DriftCodeArea area)
        {
            if (area != null && _codeAreas.All(x => x.Id != area.Id))
            {
                _codeAreas.Add(area);
            }
        }

        public void Suppress(DriftSuppression suppression)
        {
            if (suppression != null)
            {
                _suppressions.Add(suppression);
            }
        }

        public void LeaveOut(string path, string reason)
        {
            if (!string.IsNullOrWhiteSpace(path))
            {
                _leftOut.Add((path, string.IsNullOrWhiteSpace(reason) ? null : reason));
            }
        }

        public void Describe(string stack, string style)
        {
            Stack ??= string.IsNullOrWhiteSpace(stack) ? null : stack;
            Style ??= string.IsNullOrWhiteSpace(style) ? null : style;
        }

        public void ThemeOrder(IEnumerable<string> themes)
        {
            foreach (var theme in themes ?? Enumerable.Empty<string>())
            {
                if (!string.IsNullOrWhiteSpace(theme) && !_themes.Contains(theme))
                {
                    _themes.Add(theme);
                }
            }
        }

        public DriftArea Area(string name, IEnumerable<DriftCategory> checks)
        {
            name = string.IsNullOrWhiteSpace(name) ? "General" : name.Trim();
            var area = _areas.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.Ordinal));
            if (area == null)
            {
                _areas.Add(area = new DriftArea(name));
            }

            area.Declare(checks ?? Enumerable.Empty<DriftCategory>());
            return area;
        }
    }

    internal sealed class DriftArea : IDriftArea
    {
        private readonly HashSet<DriftCategory> _declared = new();
        private readonly List<DriftFinding> _findings = new();

        public DriftArea(string name)
        {
            Name = name;
        }

        public string Name { get; }
        public IReadOnlyList<DriftFinding> Findings => _findings;
        public int Errors => _findings.Count(x => x.Severity == DriftSeverity.Error);
        public int Warnings => _findings.Count(x => x.Severity == DriftSeverity.Warning);

        /// <summary>
        /// The categories the report shows for the Area, in their fixed order: those declared, and any other that has
        /// findings.
        /// </summary>
        public IReadOnlyList<DriftCategory> Categories =>
            Enum.GetValues<DriftCategory>().Where(x => _declared.Contains(x) || _findings.Any(f => f.Category == x)).ToList();

        public void Declare(IEnumerable<DriftCategory> checks) => _declared.UnionWith(checks);

        public void Log(DriftFinding finding)
        {
            if (finding != null)
            {
                _findings.Add(finding);
            }
        }
    }

    internal sealed class DriftContext : IDriftContext
    {
        private readonly DriftCollector _collector;

        public DriftContext(IApplication application, DriftCollector collector)
        {
            Application = application;
            _collector = collector;
        }

        public IApplication Application { get; }

        public IDriftArea Area(string name, params DriftCategory[] checks) => _collector.Area(name, checks);

        public void DeclareRule(DriftRule rule) => _collector.DeclareRule(rule);

        public void DeclareCodeArea(DriftCodeArea area) => _collector.DeclareCodeArea(area);

        public void Suppress(DriftSuppression suppression) => _collector.Suppress(suppression);

        public IReadOnlyList<Sdk.DriftSuppressionFile> GetSuppressionFiles() => Application.ReportDrift().GetSuppressionFiles();

        public void SaveSuppressionFile(string name, IReadOnlyList<Sdk.DriftSuppressionEntry> entries) => Application.ReportDrift().SaveSuppressionFile(name, entries);

        public void LeaveOut(string path, string reason = null) => _collector.LeaveOut(path, reason);

        public void Describe(string stack, string style) => _collector.Describe(stack, style);

        public void ThemeOrder(params string[] themes) => _collector.ThemeOrder(themes);
    }
}
