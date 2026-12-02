using System.Text.RegularExpressions;

namespace TextMatch.Utilities;

/// <summary>
/// Normalises raw text and splits it into words.
/// </summary>
public static class TextPreprocessor
{
    // Apostrophes are removed so "don't" becomes "dont" instead of "don" + "t".
    private static readonly Regex Apostrophes = new("['\u2019\u2018`]", RegexOptions.Compiled);

    // Anything that is not a letter, digit or whitespace becomes a space.
    private static readonly Regex NonWordChars = new(@"[^\p{L}\p{N}\s]+", RegexOptions.Compiled);

    private static readonly Regex Whitespace = new(@"\s+", RegexOptions.Compiled);

    /// <summary>Lowercases the text and strips punctuation.</summary>
    public static string Clean(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var result = text.ToLowerInvariant();
        result = Apostrophes.Replace(result, string.Empty);
        result = NonWordChars.Replace(result, " ");
        result = Whitespace.Replace(result, " ").Trim();
        return result;
    }

    /// <summary>Cleans the text and splits it into words (duplicates preserved).</summary>
    public static List<string> Tokenize(string? text)
    {
        var cleaned = Clean(text);
        return cleaned.Length == 0
            ? new List<string>()
            : cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
    }
}
