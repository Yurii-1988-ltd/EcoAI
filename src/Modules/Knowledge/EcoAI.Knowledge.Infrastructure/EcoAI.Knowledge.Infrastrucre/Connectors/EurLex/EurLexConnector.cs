
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;
using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.EurLex;

internal sealed class EurLexConnector(HttpClient httpClient)
    : IKnowledgeSourceConnector
{
    private const string EurLexHost = "eur-lex.europa.eu";
    private const string PublicationsHost = "publications.europa.eu";

    private static readonly Regex DocumentUrlPattern = new(
        @"^/eli/(?<type>dir|reg|dec)/(?<year>\d{4})/(?<number>\d+)/oj/?$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex CelexUrlPattern = new(
        @"^/resource/celex/(?<celex>3\d{4}[LRD]\d+)$",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public KnowledgeSourceType SourceType =>
        KnowledgeSourceType.OfficialLegislation;

    public bool CanHandle(KnowledgeSource source)
    {
        if (!Uri.TryCreate(source.BaseUrl, UriKind.Absolute, out var uri))
            return false;

        if (uri.Host.Equals(EurLexHost, StringComparison.OrdinalIgnoreCase))
            return DocumentUrlPattern.IsMatch(uri.AbsolutePath);

        return uri.Host.Equals(PublicationsHost, StringComparison.OrdinalIgnoreCase)
               && CelexUrlPattern.IsMatch(uri.AbsolutePath);
    }

    public async Task<IReadOnlyList<DiscoveredKnowledgeDocument>> DiscoverAsync(
        string baseUrl,
        CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
            throw new ArgumentException("Invalid EUR-Lex URL.", nameof(baseUrl));

        string celex;

        if (uri.Host.Equals(EurLexHost, StringComparison.OrdinalIgnoreCase))
        {
            var match = DocumentUrlPattern.Match(uri.AbsolutePath);

            if (!match.Success)
                throw new ArgumentException("Invalid EUR-Lex document URL.", nameof(baseUrl));

            var type = match.Groups["type"].Value.ToLowerInvariant();

            var celexType = type switch
            {
                "dir" => "L",
                "reg" => "R",
                "dec" => "D",
                _ => throw new InvalidOperationException()
            };

            celex = $"3{match.Groups["year"].Value}{celexType}{match.Groups["number"].Value}";
        }
        else if (uri.Host.Equals(PublicationsHost, StringComparison.OrdinalIgnoreCase))
        {
            var match = CelexUrlPattern.Match(uri.AbsolutePath);

            if (!match.Success)
                throw new ArgumentException("Invalid CELEX URL.", nameof(baseUrl));

            celex = match.Groups["celex"].Value;
        }
        else
        {
            throw new ArgumentException("Unsupported EUR-Lex host.", nameof(baseUrl));
        }

        var documentUrl =
            $"http://publications.europa.eu/resource/celex/{celex}";

        using var request = new HttpRequestMessage(HttpMethod.Get, documentUrl);

        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/xhtml+xml"));

        request.Headers.AcceptLanguage.Add(
            new StringWithQualityHeaderValue("eng"));

        using var response = await httpClient.SendAsync(
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(
            cancellationToken);

        var title = ExtractTitle(content);

        if (string.IsNullOrWhiteSpace(title))
            title = $"EUR-Lex document {celex}";

        return
             [
                 new DiscoveredKnowledgeDocument(
                    Title: title,
                    Url: documentUrl,
                    PublishedAt: null,
                    EffectiveFrom: null,
                    EffectiveTo: null,
                    ExternalDocumentId: celex)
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
