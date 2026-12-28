using EcoAI.Admin.Contracts;
using EcoAI.Shared.Pagination;

namespace EcoAI.Admin.Services.Knowledge;

public interface IKnowledgeApiClient
{
    Task<PagedResult<KnowledgeDocumentDto>> GetDocumentsAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeSourceDto>> GetSourcesAsync(
        CancellationToken cancellationToken = default);

    Task CreateSourceAsync(
        string name,
        string baseUrl,
        int type,
        CancellationToken cancellationToken = default);

    Task DeactivateSourceAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<int> ImportSourceAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> IsApiAvailableAsync(
        CancellationToken cancellationToken = default);
    Task<DocumentRegulatoryDataDto?> GetDocumentRegulatoryDataAsync(
    Guid documentId,
    CancellationToken cancellationToken = default);
}