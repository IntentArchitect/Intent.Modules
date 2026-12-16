using System;

namespace Intent.Modules.Common.CSharp.Utils;

/// <summary>
/// Cleans up the free-text <c>Namespace</c> property of the <c>C#</c> stereotype, which developers sometimes
/// fill in by pasting a whole using directive (<c>using My.Namespace;</c>) or a namespace with a trailing
/// semicolon (<c>My.Namespace;</c>). Left as-is, that text is emitted into a <c>using</c> directive and
/// produces <c>using My.Namespace;;</c>, i.e. a stray <c>;</c> statement after the file's attributes.
/// </summary>
internal static class CSharpStereotypeNamespace
{
    private const string UsingKeyword = "using";

    /// <summary>
    /// Returns <paramref name="value"/> without surrounding whitespace, trailing semicolons or a leading
    /// <c>using</c> keyword. Returns <see cref="string.Empty"/> when nothing remains, or when
    /// <paramref name="value"/> is <see langword="null"/>.
    /// </summary>
    public static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var result = value.Trim();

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
}
