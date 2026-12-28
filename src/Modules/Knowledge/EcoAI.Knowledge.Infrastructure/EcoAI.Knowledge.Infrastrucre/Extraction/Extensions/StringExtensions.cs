
using System.Text.RegularExpressions;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Extensions;

/// <summary>
/// Provides helper methods for extracting regulatory text.
/// </summary>
internal static class StringExtensions
{
    /// <summary>
    /// Checks whether the text contains the specified phrase.
    /// </summary>
    public static bool ContainsPhrase(
        this string content,
        string phrase)
    {
        return content.Contains(
            phrase,
            StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Extracts text between two headings.
    /// </summary>
    public static string? ExtractBetween(
    this string content,
    string startHeading,
    string endHeading)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(startHeading);
        ArgumentException.ThrowIfNullOrWhiteSpace(endHeading);

        var startIndex = FindMarkerIndex(content, startHeading, 0);

        if (startIndex < 0)
        {
            return null;
        }
        var startMatch = Regex.Match(
        content[startIndex..],
        $@"(?<![\p{{L}}\p{{N}}]){string.Join(@"\s+", Regex.Split(startHeading.Trim(), @"\s+").Select(Regex.Escape))}(?![\p{{L}}\p{{N}}])",
        RegexOptions.IgnoreCase,
        TimeSpan.FromSeconds(2));

        if (!startMatch.Success)
        {
            return null;
        }

        var contentStart = startIndex + startMatch.Index + startMatch.Length;

        var endIndex = FindMarkerIndex(content, endHeading, contentStart);

        if (endIndex < 0)
        {
            return null;
        }

        return content[contentStart..endIndex];
    }

    private static int FindMarkerIndex(
        string content,
        string marker,
        int startFrom)
    {
        if (startFrom < 0 || startFrom >= content.Length)
        {
            return -1;
        }

        var parts = Regex.Split(marker.Trim(), @"\s+");

        var pattern =
            $@"(?<![\p{{L}}\p{{N}}]){string.Join(@"\s+", parts.Select(Regex.Escape))}(?![\p{{L}}\p{{N}}])";

        var match = Regex.Match(
            content,
            pattern,
            RegexOptions.IgnoreCase,
            TimeSpan.FromSeconds(2));

        while (match.Success && match.Index < startFrom)
        {
            match = match.NextMatch();
        }

        return match.Success ? match.Index : -1;
    }
}
