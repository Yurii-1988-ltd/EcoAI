using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides persistence operations for average exposure sampling point requirements.
/// </summary>
internal sealed class AverageExposureSamplingPointRequirementRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<AverageExposureSamplingPointRequirement>(context),
      IAverageExposureSamplingPointRequirementRepository
{
    /// <summary>
    /// Gets a paginated list of average exposure sampling point requirements for a document.
    /// </summary>
    public async Task<PagedResult<AverageExposureSamplingPointRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var query = context.AverageExposureSamplingPointRequirements
            .AsNoTracking()
            .Where(x => x.DocumentId == documentId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Id)
            .Skip(pageRequest.Skip)
            .Take(pageRequest.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<AverageExposureSamplingPointRequirement>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pageRequest.Page,
            PageSize = pageRequest.PageSize
        };
    }
}