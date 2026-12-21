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

    public async Task<IReadOnlyList<KnowledgeDocument>> SearchAsync(
     string searchText,
     int take = 10,
     CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return [];

        var pattern = $"%{searchText.Trim()}%";

        return await context.Documents
            .AsNoTracking()
            .Where(x =>
                EF.Functions.Like(x.Title, pattern) ||
                (x.Description != null &&
                 EF.Functions.Like(x.Description, pattern)) ||
                (x.Content != null &&
                 EF.Functions.Like(x.Content, pattern)))
            .OrderByDescending(x => EF.Functions.Like(x.Title, pattern))
            .ThenByDescending(x => x.CreatedAtUtc)
            .Take(Math.Clamp(take, 1, 50))
            .ToListAsync(cancellationToken);
    }
}
