using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides persistence operations for critical level sampling point requirements.
/// </summary>
internal sealed class CriticalLevelSamplingPointRequirementRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<CriticalLevelSamplingPointRequirement>(context),
      ICriticalLevelSamplingPointRequirementRepository
{
    /// <summary>
    /// Gets paginated critical level sampling point requirements for a document.
    /// </summary>
    public async Task<PagedResult<CriticalLevelSamplingPointRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var query = context.CriticalLevelSamplingPointRequirements
            .AsNoTracking()
            .Where(x => x.DocumentId == documentId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Id)
            .Skip(pageRequest.Skip)
            .Take(pageRequest.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<CriticalLevelSamplingPointRequirement>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pageRequest.Page,
            PageSize = pageRequest.PageSize
        };
    }
}