
namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for average exposure sampling point requirements.
/// </summary>
public interface IAverageExposureSamplingPointRequirementRepository
    : IDocumentDataRepository<AverageExposureSamplingPointRequirement>
{
    /// <summary>
    /// Gets a paginated list of average exposure sampling point requirements for a document.
    /// </summary>
    /// <param name="documentId">The source knowledge document identifier.</param>
    /// <param name="pageRequest">The pagination parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A paginated collection of average exposure sampling point requirements.</returns>
    Task<PagedResult<AverageExposureSamplingPointRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default);
}


