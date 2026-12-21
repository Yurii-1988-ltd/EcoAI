
using System.Net.Http.Json;
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;
using EcoAI.Knowledge.Infrastrucre.Connectors.Who.Models;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Who;

internal sealed class WhoConnector(HttpClient httpClient)
    : IKnowledgeSourceConnector
{
    private const string AllowedHost = "www.who.int";

    private const string PublicationsApiUrl =
        "https://www.who.int/api/hubs/publications";

    private static readonly Uri WhoBaseUri =
        new("https://www.who.int/");


    private static readonly string[] RelevantKeywords =
    [
        // Загальні поняття
        "air pollution",
    "ambient air",
    "air quality",
    "air pollutants",
    "atmospheric pollution",
    "air quality guidelines",
    "environmental health",

    // Тверді частинки
    "particulate matter",
    "fine particulate matter",
    "ultrafine particles",
    "pm2.5",
    "pm10",

    // Оксиди азоту
    "nitrogen dioxide",
    "nitrogen oxides",
    "nitric oxide",
    "no2",
    "nox",

    // Сполуки сірки
    "sulfur dioxide",
    "sulphur dioxide",
    "sulfur oxides",
    "sulphur oxides",
    "so2",

    // Озон
    "ground-level ozone",
    "tropospheric ozone",
    "ozone",
    "o3",

    // Інші газоподібні забруднювачі
    "carbon monoxide",
    "carbon dioxide",
    "ammonia",
    "nh3",

    // Органічні сполуки
    "benzene",
    "benzo[a]pyrene",
    "benzo(a)pyrene",
    "volatile organic compounds",
    "voc",
    "polycyclic aromatic hydrocarbons",
    "pah",
    "formaldehyde",

    // Важкі метали
    "lead",
    "arsenic",
    "cadmium",
    "nickel",
    "mercury",

    // Інші забруднювачі
    "black carbon",
    "elemental carbon",
    "methane",

    // Вплив на здоров'я
    "health effects of air pollution",
    "air pollution and health",
    "household air pollution",
    "indoor air pollution",
    "outdoor air pollution",

    // Українська термінологія
    "забруднення атмосферного повітря",
    "якість атмосферного повітря",
    "забруднення повітря",
    "якість повітря",
    "забруднюючі речовини",
    "забруднювальні речовини",
    "тверді частинки",
    "діоксид азоту",
    "оксиди азоту",
    "діоксид сірки",
    "оксиди сірки",
    "озон",
    "оксид вуглецю",
    "чадний газ",
    "бензол",
    "бензоапірен",
    "свинець",
    "миш'як",
    "кадмій",
    "нікель",
    "ртуть",
    "аміак",
    "формальдегід"
    ];


    public KnowledgeSourceType SourceType =>
        KnowledgeSourceType.InternationalOrganization;

    public bool CanHandle(KnowledgeSource source)
    {
        return source.Type == SourceType
               && Uri.TryCreate(
                   source.BaseUrl,
                   UriKind.Absolute,
                   out var uri)
               && (uri.Host.Equals(
                       AllowedHost,
                       StringComparison.OrdinalIgnoreCase)
                   || uri.Host.Equals(
                       "who.int",
                       StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IReadOnlyList<DiscoveredKnowledgeDocument>> DiscoverAsync(
        string baseUrl,
        CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var sourceUri)
            || (!sourceUri.Host.Equals(
                    AllowedHost,
                    StringComparison.OrdinalIgnoreCase)
                && !sourceUri.Host.Equals(
                    "who.int",
                    StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException(
                "Некоректна адреса джерела WHO.",
                nameof(baseUrl));
        }

        var response =
            await httpClient.GetFromJsonAsync<WhoPublicationsResponse>(
                PublicationsApiUrl,
                cancellationToken);

        var publications = response?.Value ?? [];

        var documents = new List<DiscoveredKnowledgeDocument>();

        foreach (var publication in publications)
        {
            if (string.IsNullOrWhiteSpace(publication.Title))
                continue;

            if (!IsRelevant(publication))
                continue;

            var publicationUrl =
                ResolveUrl(publication.ItemDefaultUrl)
                ?? ResolveUrl(publication.DownloadUrl);

            if (publicationUrl is null)
                continue;

            documents.Add(new DiscoveredKnowledgeDocument(
                Title: publication.Title.Trim(),
                Url: publicationUrl,
                PublishedAt: publication.PublicationDate,
                EffectiveFrom: null,
                EffectiveTo: null,
                ExternalDocumentId: GetExternalDocumentId(publicationUrl)));
        }

        return documents;
    }

    private static bool IsRelevant(WhoPublication publication)
    {
        var searchableText = string.Join(
            " ",
            publication.Title,
            publication.Summary,
            publication.MetaDescription);

        return RelevantKeywords.Any(keyword =>
            searchableText.Contains(
                keyword,
                StringComparison.OrdinalIgnoreCase));
    }

    private static string? ResolveUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (!Uri.TryCreate(WhoBaseUri, value, out var uri))
            return null;

        if (!uri.Host.Equals(
                AllowedHost,
                StringComparison.OrdinalIgnoreCase)
            && !uri.Host.Equals(
                "who.int",
                StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return uri.AbsoluteUri;
    }

    private static string GetExternalDocumentId(string url)
    {
        var uri = new Uri(url);

        return uri.Segments
            .Last()
            .Trim('/');
    }
}
