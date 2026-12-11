using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;


namespace EcoAI.Knowledge.Infrastrucre.Connectors;

internal sealed class ZakonRadaConnector(HttpClient httpClient)
    : IKnowledgeSourceConnector
{
    private const string AllowedHost = "zakon.rada.gov.ua";
    public KnowledgeSourceType SourceType =>
        KnowledgeSourceType.OfficialLegislation;

    public bool CanHandle(KnowledgeSource source)
    {
        return Uri.TryCreate(source.BaseUrl, UriKind.Absolute, out var uri)
        && uri.Host.Equals(
            AllowedHost,
            StringComparison.OrdinalIgnoreCase);
    }

    public async Task<IReadOnlyList<DiscoveredKnowledgeDocument>> DiscoverAsync(
        string baseUrl,
        CancellationToken cancellationToken = default)
    {
        // Реализацию поиска документов добавим отдельно.
        await Task.CompletedTask;

        return [];
    }
}
