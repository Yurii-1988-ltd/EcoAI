

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides common persistence operations for extracted document data.
/// </summary>
/// <typeparam name="T">The extracted data entity type.</typeparam>
internal abstract class DocumentDataRepository<T>(
    KnowledgeDbContext context)
    : IDocumentDataRepository<T>
    where T : class
{
    /// <inheritdoc />
    public void AddRange(IEnumerable<T> entities)
    {
        context.Set<T>().AddRange(entities);
    }

    /// <inheritdoc />
    public async Task DeleteByDocumentIdAsync(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var entities = await context.Set<T>()
            .Where(x => EF.Property<Guid>(x, "DocumentId") == documentId)
            .ToListAsync(cancellationToken);

        context.Set<T>().RemoveRange(entities);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<T>> GetByDocumentIdAsync(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        return await context.Set<T>()
            .AsNoTracking()
            .Where(x => EF.Property<Guid>(x, "DocumentId") == documentId)
            .OrderBy(x => EF.Property<Guid>(x, "Id"))
            .ToListAsync(cancellationToken);
    }
}