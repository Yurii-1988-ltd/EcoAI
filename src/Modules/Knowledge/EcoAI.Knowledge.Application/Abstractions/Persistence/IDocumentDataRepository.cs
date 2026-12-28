namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for extracted data associated with source documents.
/// </summary>
/// <typeparam name="T">The extracted data entity type.</typeparam>
public interface IDocumentDataRepository<T>
    where T : class
{
    /// <summary>
    /// Adds extracted data to the persistence context.
    /// </summary>
    /// <param name="entities">The entities to add.</param>
    void AddRange(IEnumerable<T> entities);

    /// <summary>
    /// Removes all extracted data associated with a document.
    /// </summary>
    /// <param name="documentId">The source document identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task<IReadOnlyList<T>> GetByDocumentIdAsync(
     Guid documentId,
     CancellationToken cancellationToken = default);
    Task DeleteByDocumentIdAsync(
        Guid documentId,
        CancellationToken cancellationToken = default);
}