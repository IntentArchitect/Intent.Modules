using System.Collections.Generic;
using Intent.Engine;
using Sdk = Intent.Engine.Drift;

namespace Intent.Modules.Common.DriftReporting.Api
{
    /// <summary>What a reporter gets to report with: the application, and the report's Areas.</summary>
    public interface IDriftContext
    {
        /// <summary>The application: its metadata, output root, template instances and configuration.</summary>
        IApplication Application { get; }

        /// <summary>
        /// The Area with the given name, created the first time it is asked for. Areas appear in the report in that order,
        /// and reporters that name the same Area share it.
        /// </summary>
        /// <param name="name">The Area's name, as plain text, e.g. <c>Architecture</c>.</param>
        /// <param name="checks">
        /// The categories this reporter checks in the Area. A declared category with no findings shows as clean; one that
        /// isn't declared and has no findings is left out. Reporters that share an Area add their declarations together.
        /// </param>
        IDriftArea Area(string name, params DriftCategory[] checks);

        /// <summary>Declares a rule the reporter checks. Rules are merged by id; the first declared wins.</summary>
        void DeclareRule(DriftRule rule);

        /// <summary>Declares an area of code, e.g. a layer. Not a report section: see <see cref="Area"/> for those.</summary>
        void DeclareCodeArea(DriftCodeArea area);

        /// <summary>Records a known violation, rule exception, approval or warn-only rule the reporter honoured.</summary>
        void Suppress(DriftSuppression suppression);

        /// <summary>The application's Suppression Files as the Software Factory read them at the start of the run.</summary>
        IReadOnlyList<Sdk.DriftSuppressionFile> GetSuppressionFiles();

        /// <summary>Reports a Suppression File's entries as the run leaves them, in order; the Software Factory stages the rewrite.</summary>
        void SaveSuppressionFile(string name, IReadOnlyList<Sdk.DriftSuppressionEntry> entries);

        /// <summary>Records a folder left out of checking, with its reason where one is recorded.</summary>
        void LeaveOut(string path, string reason = null);

        /// <summary>Describes the application's stack and architecture style; the first reporter to give each wins.</summary>
        void Describe(string stack, string style);

        /// <summary>The order the Themes of the declared rules are shown in.</summary>
        void ThemeOrder(params string[] themes);
    }

    /// <summary>One section of the drift report, e.g. Architecture or Domain.</summary>
    public interface IDriftArea
    {
        /// <summary>
        /// Adds a finding. An Error fails the run and is reported; a Warning never fails it, and is reported only as context
        /// for an error: a run with warnings alone reports nothing.
        /// </summary>
        void Log(DriftFinding finding);
    }
}
