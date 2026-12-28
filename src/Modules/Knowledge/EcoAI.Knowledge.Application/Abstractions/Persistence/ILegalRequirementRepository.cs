

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Provides persistence operations for extracted legal requirements.
/// </summary>
public interface ILegalRequirementRepository
    : IDocumentDataRepository<LegalRequirement>
{
    /// <summary>
    /// Gets a paginated list of legal requirements for a document.
    /// </summary>
    Task<PagedResult<LegalRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default);
}