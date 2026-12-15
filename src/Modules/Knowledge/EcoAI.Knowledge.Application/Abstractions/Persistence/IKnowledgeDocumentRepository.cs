

using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

public interface IKnowledgeDocumentRepository
{
    Guid ContextId { get; }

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

    Task AddAsync(
        KnowledgeDocument document,
        CancellationToken cancellationToken = default);


    void Update(KnowledgeDocument document);

    void Remove(KnowledgeDocument document);
    EntityState GetState(KnowledgeDocument document);
}

