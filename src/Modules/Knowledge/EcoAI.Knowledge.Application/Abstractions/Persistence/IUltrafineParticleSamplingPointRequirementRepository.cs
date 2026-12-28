
namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

public interface IUltrafineParticleSamplingPointRequirementRepository
    : IDocumentDataRepository<UltrafineParticleSamplingPointRequirement>
{
    /// <summary>
    /// Gets paged ultrafine particle sampling point requirements for a document.
    /// </summary>
    Task<PagedResult<UltrafineParticleSamplingPointRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default);
}