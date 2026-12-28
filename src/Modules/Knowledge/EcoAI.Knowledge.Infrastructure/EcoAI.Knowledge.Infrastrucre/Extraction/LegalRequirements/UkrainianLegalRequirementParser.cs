
using System.Text.RegularExpressions;
using EcoAI.Knowledge.Application.Features.LegalRequirements;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.LegalRequirements;

/// <summary>
/// Extracts articles from Ukrainian and European regulatory documents.
/// </summary>
internal sealed class UkrainianLegalRequirementParser
{
    private static readonly Regex ArticleHeaderRegex = new(
        @"^[ \t]*(?<prefix>Стаття|Статья|Article)[ \t]+(?<number>\d+(?:-\d+)?[a-zа-яіїєґ]?)(?:[ \t]*(?:[.:–—-][ \t]*(?<title>[^\r\n]+?)|[ \t]+(?<title>[^\r\n]+?)))?[ \t]*[.:]?[ \t]*$",
        RegexOptions.Compiled |
        RegexOptions.IgnoreCase |
        RegexOptions.Multiline |
        RegexOptions.CultureInvariant);

    private static readonly Regex StructuralHeadingRegex = new(
        @"^[ \t]*(?:CHAPTER|SECTION|РОЗДІЛ|ГЛАВА)[ \t]+(?:[IVXLCDM]+|\d+|[А-ЯІЇЄҐ]+)\b[ \t]*$",
        RegexOptions.Compiled |
        RegexOptions.IgnoreCase |
        RegexOptions.Multiline |
        RegexOptions.CultureInvariant);

    private static readonly Regex DocumentEndRegex = new(
        @"^[ \t]*(?:ANNEX(?:ES)?|SCHEDULES?|APPENDIX|APPENDICES|ДОДАТОК|ДОДАТКИ|ПРИКІНЦЕВІ(?:\s+ТА\s+ПЕРЕХІДНІ)?\s+ПОЛОЖЕННЯ|DONE\s+AT|THE\s+PRESIDENT|FOR\s+THE\s+EUROPEAN\s+PARLIAMENT|FOR\s+THE\s+COUNCIL)\b[^\r\n]*$",
        RegexOptions.Compiled |
        RegexOptions.IgnoreCase |
        RegexOptions.Multiline |
        RegexOptions.CultureInvariant);

    private static readonly Regex OtherHeadingRegex = new(
        @"^[ \t]*(?:CHAPTER|SECTION|РОЗДІЛ|ГЛАВА|ANNEX(?:ES)?|SCHEDULES?|APPENDIX|APPENDICES|ДОДАТОК|ДОДАТКИ)\b",
        RegexOptions.Compiled |
        RegexOptions.IgnoreCase |
        RegexOptions.Multiline |
        RegexOptions.CultureInvariant);

    private static readonly Regex BodyParagraphStartRegex = new(
        @"^(?:(?:\(?\d+\)?[.)])|(?:\(?[a-zа-яіїєґ]\)?[.)]))\s",
        RegexOptions.Compiled |
        RegexOptions.IgnoreCase |
        RegexOptions.CultureInvariant);

    public IReadOnlyCollection<ExtractedLegalRequirement> Parse(
        string documentContent,
        string sourceDocument)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceDocument);

        var endMatch = DocumentEndRegex.Match(documentContent);

        var content = endMatch.Success
            ? documentContent[..endMatch.Index]
            : documentContent;

        var matches = ArticleHeaderRegex.Matches(content);
        var headers = new List<ArticleHeader>();

        foreach (Match match in matches)
        {
            var title = match.Groups["title"].Value.Trim();
            var bodyStart = match.Index + match.Length;

            if (title.Length == 0)
            {
                if (!TryReadTitle(content, bodyStart, out title, out bodyStart))
                    continue;
            }
            else if (!IsTitle(title))
            {
                continue;
            }

            headers.Add(new ArticleHeader(
                match.Groups["prefix"].Value,
                match.Groups["number"].Value,
                title,
                match.Index,
                bodyStart));
        }

        var requirements = new List<ExtractedLegalRequirement>(headers.Count);

        for (var index = 0; index < headers.Count; index++)
        {
            var header = headers[index];

            var bodyEnd = index + 1 < headers.Count
                ? headers[index + 1].Start
                : content.Length;

            var articleContent = content[header.BodyStart..bodyEnd];

            articleContent = RemoveStructuralHeading(articleContent);
            articleContent = articleContent.Trim();

            if (articleContent.Length == 0)
                continue;

            requirements.Add(new ExtractedLegalRequirement(
                Article: $"{header.Prefix} {header.Number}",
                Title: header.Title,
                Content: articleContent,
                RequirementType: "RegulatoryFramework",
                SourceDocument: sourceDocument));
        }

        return requirements;
    }

    private static string RemoveStructuralHeading(string content)
    {
        var chapterMatch = StructuralHeadingRegex.Match(content);

        if (chapterMatch.Success)
            return content[..chapterMatch.Index];

        var lines = content.Split('\n').ToList();

        var headingIndex = lines.FindIndex(
            line => OtherHeadingRegex.IsMatch(line.Trim()));

        if (headingIndex >= 0)
            return string.Join('\n', lines.Take(headingIndex));

        return content;
    }

    private static bool TryReadTitle(
        string content,
        int startIndex,
        out string title,
        out int bodyStart)
    {
        title = string.Empty;
        bodyStart = startIndex;

        var lineStart = content.IndexOf('\n', startIndex);

        if (lineStart < 0)
            return false;

        lineStart++;

        while (lineStart < content.Length)
        {
            var lineEnd = content.IndexOf('\n', lineStart);

            if (lineEnd < 0)
                lineEnd = content.Length;

            var candidate = content[lineStart..lineEnd].Trim();

            if (candidate.Length > 0)
            {
                if (ArticleHeaderRegex.IsMatch(candidate) ||
                    OtherHeadingRegex.IsMatch(candidate))
                {
                    return false;
                }

                if (!IsTitle(candidate))
                    return false;

                title = candidate;
                bodyStart = lineEnd < content.Length
                    ? lineEnd + 1
                    : lineEnd;

                return true;
            }

            if (lineEnd == content.Length)
                return false;

            lineStart = lineEnd + 1;
        }

        return false;
    }

    private static bool IsTitle(string value)
    {
        if (value.Length is 0 or > 300 ||
            ".!?;".Contains(value[^1]) ||
            BodyParagraphStartRegex.IsMatch(value))
        {
            return false;
        }

        var firstLetter = value.FirstOrDefault(char.IsLetter);

        return firstLetter != default &&
               char.IsUpper(firstLetter);
    }

    private sealed record ArticleHeader(
        string Prefix,
        string Number,
        string Title,
        int Start,
        int BodyStart);
}
