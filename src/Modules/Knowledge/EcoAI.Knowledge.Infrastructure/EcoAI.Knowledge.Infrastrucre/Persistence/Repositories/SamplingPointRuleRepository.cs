using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides persistence operations for sampling point rules.
/// </summary>
internal sealed class SamplingPointRuleRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<SamplingPointRule>(context), ISamplingPointRuleRepository
{
    /// <summary>
    /// Gets a paginated list of sampling point rules for a document.
    /// </summary>
    public async Task<PagedResult<SamplingPointRule>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var query = context.SamplingPointRules
            .AsNoTracking()
            .Where(x => x.DocumentId == documentId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Id)
            .Skip(pageRequest.Skip)
            .Take(pageRequest.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<SamplingPointRule>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pageRequest.Page,
            PageSize = pageRequest.PageSize

        };
          
    }
}