namespace EcoAI.Knowledge.Application.Abstractions.Connectors;

public interface IKnowledgeDocumentDownloader
{
    Task<DownloadedKnowledgeDocument> DownloadAsync(
        string url,
        CancellationToken cancellationToken = default);
}

public sealed record DownloadedKnowledgeDocument(
    byte[] Content,
    string? ContentType,
    string FinalUrl);