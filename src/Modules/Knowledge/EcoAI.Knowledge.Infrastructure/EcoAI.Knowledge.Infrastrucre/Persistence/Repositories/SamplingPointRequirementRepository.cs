using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides persistence operations for sampling point requirements.
/// </summary>
internal sealed class SamplingPointRequirementRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<SamplingPointRequirement>(context),
      ISamplingPointRequirementRepository
{
    /// <summary>
    /// Gets a paginated list of sampling point requirements for a document.
    /// </summary>
    public async Task<PagedResult<SamplingPointRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var query = context.SamplingPointRequirements
            .AsNoTracking()
            .Where(x => x.DocumentId == documentId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Id)
            .Skip(pageRequest.Skip)
            .Take(pageRequest.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<SamplingPointRequirement>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pageRequest.Page,
            PageSize = pageRequest.PageSize
        };
    }
}