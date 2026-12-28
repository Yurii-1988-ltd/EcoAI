namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for sampling point requirements.
/// </summary>
public interface ISamplingPointRequirementRepository
    : IDocumentDataRepository<SamplingPointRequirement>
{
    /// <summary>
    /// Gets a paginated list of sampling point requirements for a document.
    /// </summary>
    /// <param name="documentId">The source knowledge document identifier.</param>
    /// <param name="pageRequest">The pagination parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A paginated collection of sampling point requirements.</returns>
    Task<PagedResult<SamplingPointRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default);
}