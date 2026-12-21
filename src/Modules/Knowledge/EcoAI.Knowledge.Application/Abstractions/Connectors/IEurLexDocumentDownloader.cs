

namespace EcoAI.Knowledge.Application.Abstractions.Connectors;

public interface IEurLexDocumentDownloader
{
    Task<DownloadedKnowledgeDocument> DownloadAsync(
        string url,
        CancellationToken cancellationToken = default);
}