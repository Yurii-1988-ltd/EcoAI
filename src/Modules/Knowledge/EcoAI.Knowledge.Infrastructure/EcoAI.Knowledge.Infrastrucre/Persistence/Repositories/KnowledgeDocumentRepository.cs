using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

internal sealed class KnowledgeDocumentRepository(
    KnowledgeDbContext context)
    : IKnowledgeDocumentRepository 
{
    public Guid ContextId => context.ContextId.InstanceId;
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
     int externalDocumentId,
     CancellationToken cancellationToken = default)
    {
        return await context.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Source == source &&
                     x.ExternalDocumentId == externalDocumentId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeDocument>> GetByExternalIdsAsync(
     string source,
     IReadOnlyCollection<int> externalDocumentIds,
     CancellationToken cancellationToken = default)
    {
        var result = await context.Documents
    .AsNoTracking()
    .Where(x => x.Source == source &&
                x.ExternalDocumentId.HasValue &&
                externalDocumentIds.Contains(x.ExternalDocumentId.Value))
    .ToListAsync(cancellationToken);
        var totalInDatabase = await context.Documents.CountAsync(
    cancellationToken);

        var connection = context.Database.GetDbConnection();

        await context.Database.OpenConnectionAsync(cancellationToken);


        await context.Database.CloseConnectionAsync();

        return result;
    }
    public EntityState GetState(KnowledgeDocument document)
    => context.Entry(document).State;
}
