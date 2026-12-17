#nullable enable
using System;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using Intent.Metadata.Models;
using Intent.Utils;

namespace Intent.Modules.Common.CSharp.Utils;

/// <summary>
/// Cleans up and checks the free-text <c>Namespace</c> property of the <c>C#</c> stereotype, which developers
/// sometimes fill in by pasting a whole using directive (<c>using My.Namespace;</c>) or a namespace with a
/// trailing semicolon (<c>My.Namespace;</c>). Left as-is, that text is emitted into a <c>using</c> directive and
/// produces <c>using My.Namespace;;</c>, i.e. a stray <c>;</c> statement after the file's attributes.
/// </summary>
/// <remarks>
/// The clean-up keeps such models generating, but a value that only works because of it is a value that can break
/// unnoticed when output changes, so <see cref="NormalizeAndWarn(string?, ICanBeReferencedType?)"/> also logs a Software Factory warning naming the
/// element, once per element per run. The stereotype itself is defined by Intent Architect (Intent.Common.Types), so
/// no module can attach a designer validation to it; the warning is the earliest feedback a module can give.
/// </remarks>
internal static class CSharpStereotypeNamespace
{
    private const string UsingKeyword = "using";
    private const string Identifier = @"@?[\p{L}\p{Nl}_][\p{L}\p{Nl}\p{Nd}\p{Mn}\p{Mc}\p{Pc}\p{Cf}]*";

    private static readonly Regex ValidNamespace = new(
        $@"^(global::)?{Identifier}(\.{Identifier})*$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly ConcurrentDictionary<string, byte> WarnedElementIds = new();

    /// <summary>
    /// Returns <paramref name="value"/> without surrounding whitespace, trailing semicolons or a leading
    /// <c>using</c> keyword. Returns <see cref="string.Empty"/> when nothing remains, or when
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var result = value!.Trim();

        while (true)
        {
            var previous = result;

            result = result.TrimEnd(';', ' ', '\t', '\r', '\n');

            // "using" on its own is a keyword, never a namespace: the user typed a directive with nothing in it.
            if (result == UsingKeyword)
            {
                return string.Empty;
            }

            if (result.Length > UsingKeyword.Length &&
                result.StartsWith(UsingKeyword, StringComparison.Ordinal) &&
                char.IsWhiteSpace(result[UsingKeyword.Length]))
            {
                result = result[UsingKeyword.Length..].TrimStart();
            }

            if (result == previous)
            {
                return result;
            }
        }
    }

    /// <summary>
    /// <see cref="Normalize"/>s <paramref name="value"/> and, when it needed cleaning up or is not a valid C#
    /// namespace, logs a warning naming <paramref name="element"/>. Each element is warned about at most once
    /// until <see cref="ResetWarnings"/> is called at the start of the next Software Factory run.
    /// </summary>
    public static string NormalizeAndWarn(string? value, ICanBeReferencedType? element)
    {
        return NormalizeAndWarn(value, element, warning => Logging.Log?.Warning(warning));
    }

    internal static string NormalizeAndWarn(string? value, ICanBeReferencedType? element, Action<string> warn)
    {
        var normalized = Normalize(value);

        if (element == null)
        {
            return normalized;
        }

        var description = Describe(element);
        if (GetWarning(value, normalized, description) is { } warning &&
            WarnedElementIds.TryAdd(element.Id ?? description, 0))
        {
            warn(warning);
        }

        return normalized;
    }

    /// <summary>
    /// Forgets which elements have been warned about.
    /// </summary>
    public static void ResetWarnings() => WarnedElementIds.Clear();

    /// <summary>
    /// The warning for a <c>Namespace</c> of <paramref name="rawValue"/> on <paramref name="elementDescription"/>,
    /// or <see langword="null"/> when the value is blank or already a valid C# namespace.
    /// </summary>
    internal static string? GetWarning(string? rawValue, string normalized, string elementDescription)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return null;
        }

        if (normalized.Length > 0 && !ValidNamespace.IsMatch(normalized))
        {
            return $"The C# stereotype on {elementDescription} has Namespace \"{rawValue}\", which is not a valid C# " +
                   "namespace, so code that uses this type may not compile. Set it to a dotted namespace such as " +
                   "My.Company.Types, or clear it.";
        }

        if (normalized != rawValue.Trim())
        {
            return normalized.Length > 0
                ? $"The C# stereotype on {elementDescription} has Namespace \"{rawValue}\". The field should hold only " +
                  $"the namespace, without the using keyword or a trailing semicolon. Intent Architect is using " +
                  $"\"{normalized}\" for now; change the field to {normalized}."
                : $"The C# stereotype on {elementDescription} has Namespace \"{rawValue}\", which holds no namespace. " +
                  "Intent Architect is ignoring it for now; clear the field or enter the namespace only.";
        }

        return null;
    }

    private static string Describe(ICanBeReferencedType element)
    {
        if (element is IElement { Package: { } package } fullElement)
        {
            return $"{fullElement.SpecializationType} '{fullElement.Name}' (package '{package.Name}')";
        }

        return $"'{element.Name}'";
    }
}
