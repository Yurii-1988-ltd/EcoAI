
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;
using System.Net;
using System.Text.RegularExpressions;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.EurLex;

internal sealed class EurLexConnector(HttpClient httpClient)
    : IKnowledgeSourceConnector
{
    private const string AllowedHost = "eur-lex.europa.eu";

    private static readonly Regex DocumentUrlPattern = new(
        @"^/eli/(?<type>dir|reg|dec)/(?<year>\d{4})/(?<number>\d+)/oj/?$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public KnowledgeSourceType SourceType =>
        KnowledgeSourceType.OfficialLegislation;

    public bool CanHandle(KnowledgeSource source)
    {
        return Uri.TryCreate(
                   source.BaseUrl,
                   UriKind.Absolute,
                   out var uri)
               && uri.Host.Equals(
                   AllowedHost,
                   StringComparison.OrdinalIgnoreCase)
               && DocumentUrlPattern.IsMatch(uri.AbsolutePath);
    }

    public async Task<IReadOnlyList<DiscoveredKnowledgeDocument>> DiscoverAsync(
        string baseUrl,
        CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
            !uri.Host.Equals(AllowedHost, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid EUR-Lex URL.",
                nameof(baseUrl));
        }

        var match = DocumentUrlPattern.Match(uri.AbsolutePath);

        if (!match.Success)
        {
            throw new ArgumentException(
                "Expected a direct EUR-Lex document URL, for example /eli/dir/2024/2881/oj.",
                nameof(baseUrl));
        }

        var type = match.Groups["type"].Value.ToLowerInvariant();
        var year = match.Groups["year"].Value;
        var number = match.Groups["number"].Value;

        var celexType = type switch
        {
            "dir" => "L",
            "reg" => "R",
            "dec" => "D",
            _ => throw new InvalidOperationException()
        };

        var celex = $"3{year}{celexType}{number}";

        using var response = await httpClient.GetAsync(
            uri,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(
            cancellationToken);

        var title = ExtractTitle(html);

        if (string.IsNullOrWhiteSpace(title))
            title = $"EUR-Lex document {celex}";

        return
        [
            new DiscoveredKnowledgeDocument(
                Title: title,
                Url: $"https://eur-lex.europa.eu/legal-content/EN/TXT/?uri=CELEX:{celex}",
                PublishedAt: null,
                EffectiveFrom: null,
                EffectiveTo: null)
        ];
    }

    private static string? ExtractTitle(string html)
    {
        var match = Regex.Match(
            html,
            @"<title[^>]*>(?<title>.*?)</title>",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);

        if (!match.Success)
            return null;

        return WebUtility.HtmlDecode(
            Regex.Replace(match.Groups["title"].Value, @"\s+", " "))
            .Trim();
    }
}
