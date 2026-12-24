
using System.Text.RegularExpressions;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;
using HtmlAgilityPack;

namespace EcoAI.Knowledge.Infrastrucre.Connectors;

/// <summary>
/// Connector for discovering legal documents
/// from the official Ukrainian legislation portal.
/// </summary>
internal sealed class ZakonRadaConnector(HttpClient httpClient)
    : IKnowledgeSourceConnector
{
    private const string AllowedHost = "zakon.rada.gov.ua";
    private const string PathPrefix = "/laws/show/";

    public KnowledgeSourceType SourceType =>
        KnowledgeSourceType.OfficialLegislation;

    /// <summary>
    /// Determines whether this connector can handle the specified source.
    /// </summary>
    public bool CanHandle(KnowledgeSource source)
    {
        return Uri.TryCreate(
                   source.BaseUrl,
                   UriKind.Absolute,
                   out var uri)
               && uri.Host.Equals(
                   AllowedHost,
                   StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Discovers a legal document and retrieves its title and revision date.
    /// </summary>
    public async Task<IReadOnlyList<DiscoveredKnowledgeDocument>> DiscoverAsync(
        string baseUrl,
        CancellationToken cancellationToken = default)
    {
        // Validate the URL, host, and document path.
        if (!Uri.TryCreate(
                baseUrl,
                UriKind.Absolute,
                out var uri)
            || !uri.Host.Equals(
                AllowedHost,
                StringComparison.OrdinalIgnoreCase)
            || !uri.AbsolutePath.StartsWith(
                PathPrefix,
                StringComparison.OrdinalIgnoreCase))
        {
            return [];
        }

        // Preserve the complete identifier, including slashes.
        var documentId = Uri.UnescapeDataString(
            uri.AbsolutePath[PathPrefix.Length..].TrimEnd('/'));

        if (string.IsNullOrWhiteSpace(documentId))
            return [];

        // Encode each identifier segment while preserving slashes.
        var encodedDocumentId = string.Join(
            "/",
            documentId.Split('/').Select(Uri.EscapeDataString));

        var documentUrl =
            $"https://{AllowedHost}{PathPrefix}{encodedDocumentId}";

        // Download the printable version containing the full document text.
        using var response = await httpClient.GetAsync(
            documentUrl + "/print",
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync(
            cancellationToken);

        // Parse the HTML document.
        var htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(html);

        // Extract and normalize the document title.
        var titleNode =
            htmlDocument.DocumentNode.SelectSingleNode("//title");

        var rawTitle = HtmlEntity.DeEntitize(
            titleNode?.InnerText ?? string.Empty).Trim();

        var title = CleanTitle(rawTitle);

        if (string.IsNullOrWhiteSpace(title))
            title = $"Document {documentId}";

        // Extract the revision date from the HTML title.
        var publishedAt = ExtractDate(html);

        return
        [
            new DiscoveredKnowledgeDocument(
                Title: title,
                Url: documentUrl,
                PublishedAt: publishedAt,
                EffectiveFrom: null,
                EffectiveTo: null,
                ExternalDocumentId: documentId)
        ];
    }

    /// <summary>
    /// Removes the document number and additional information from the title.
    /// </summary>
    private static string CleanTitle(string title)
    {
        return Regex.Replace(
            title,
            @"\s*\|\s*№.*$",
            string.Empty,
            RegexOptions.IgnoreCase).Trim();
    }

    /// <summary>
    /// Extracts the document revision date from the HTML title.
    /// </summary>
    private static DateTime? ExtractDate(string html)
    {
        var htmlDocument = new HtmlDocument();
        htmlDocument.LoadHtml(html);

        var title = HtmlEntity.DeEntitize(
            htmlDocument.DocumentNode
                .SelectSingleNode("//title")?
                .InnerText ?? string.Empty).Trim();

        var match = Regex.Match(
            title,
            @"(?<date>\d{2}\.\d{2}\.\d{4})");

        if (!match.Success)
            return null;

        return DateTime.TryParseExact(
            match.Groups["date"].Value,
            "dd.MM.yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out var date)
            ? date
            : null;
    }
}
