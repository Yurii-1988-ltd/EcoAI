

using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

public interface IKnowledgeDocumentRepository
{
    Guid ContextId { get; }
    Task<PagedResult<KnowledgeDocument>> GetPagedAsync(
    PageRequest pageRequest,
    CancellationToken cancellationToken = default);
    Task<IReadOnlyList<KnowledgeDocumentClassificationCandidate>>
    GetClassificationCandidatesAsync(
        CancellationToken cancellationToken = default);

    Task<KnowledgeDocument?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task<KnowledgeDocument?> GetByExternalIdAsync(
        string source,
        string externalDocumentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeDocument>> GetByExternalIdsAsync(
        string source,
        IReadOnlyCollection<string> externalDocumentIds,
        CancellationToken cancellationToken = default);
    //Task<PagedResult<KnowledgeDocument>> GetEnvironmentalCandidatesAsync(
    //PageRequest pageRequest,
    //string? search,
    //CancellationToken cancellationToken = default);

    Task AddAsync(
        KnowledgeDocument document,
        CancellationToken cancellationToken = default);


    void Update(KnowledgeDocument document);

    void Remove(KnowledgeDocument document);
    EntityState GetState(KnowledgeDocument document);

    Task<IReadOnlyList<KnowledgeDocument>> SearchAsync(
    string searchText,
    int take = 10,
    CancellationToken cancellationToken = default);
}

