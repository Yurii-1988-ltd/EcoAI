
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
        var startIndex = content.IndexOf(
            startHeading,
            StringComparison.OrdinalIgnoreCase);

        if (startIndex < 0)
        {
            return null;
        }

        var contentStart = startIndex + startHeading.Length;

        var endIndex = content.IndexOf(
            endHeading,
            contentStart,
            StringComparison.OrdinalIgnoreCase);

        if (endIndex < 0)
        {
            return null;
        }

        return content[contentStart..endIndex];
    }
}
