using EcoAI.Infrastructure.Extensions;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

internal sealed class KnowledgeDocumentRepository(
    KnowledgeDbContext context)
    : IKnowledgeDocumentRepository
{
    public Guid ContextId => context.ContextId.InstanceId;

    public async Task<PagedResult<KnowledgeDocument>> GetPagedAsync(
     PageRequest pageRequest,
     CancellationToken cancellationToken = default)
    {
        return await context.Documents
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenBy(x => x.Id)
            .ToPagedResultAsync(pageRequest, cancellationToken);
    }

    public async Task<KnowledgeDocument?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await context.Documents
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(
        KnowledgeDocument document,
        CancellationToken cancellationToken = default)
    {
        await context.Documents.AddAsync(document, cancellationToken);
    }

    public void Update(KnowledgeDocument document)
    {
        context.Documents.Update(document);
    }

    public void Remove(KnowledgeDocument document)
    {
        context.Documents.Remove(document);
    }

    public async Task<KnowledgeDocument?> GetByExternalIdAsync(
     string source,
     string externalDocumentId,
     CancellationToken cancellationToken = default)
    {
        return await context.Documents
            .FirstOrDefaultAsync(
                x => x.Source == source &&
                     x.ExternalDocumentId == externalDocumentId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeDocument>> GetByExternalIdsAsync(
     string source,
     IReadOnlyCollection<string> externalDocumentIds,
     CancellationToken cancellationToken = default)
    {
        return await context.Documents
            .AsNoTracking()
            .Where(x => x.Source == source &&
                        x.ExternalDocumentId != null &&
                        externalDocumentIds.Contains(x.ExternalDocumentId))
            .ToListAsync(cancellationToken);
    }
    public EntityState GetState(KnowledgeDocument document)
    => context.Entry(document).State;

    public async Task<IReadOnlyList<KnowledgeDocumentClassificationCandidate>> GetClassificationCandidatesAsync(CancellationToken cancellationToken = default)
    {
        return await context.Documents
            .AsNoTracking()
            .Select(x => new KnowledgeDocumentClassificationCandidate(
                x.Id,
                x.Title))
            .ToListAsync(cancellationToken);

    }

  
}
