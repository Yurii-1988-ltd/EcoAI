

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for critical level sampling point requirements.
/// </summary>
public interface ICriticalLevelSamplingPointRequirementRepository
    : IDocumentDataRepository<CriticalLevelSamplingPointRequirement>
{
    /// <summary>
    /// Gets paginated critical level sampling point requirements for a document.
    /// </summary>
    Task<PagedResult<CriticalLevelSamplingPointRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default);
}