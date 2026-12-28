using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides persistence operations for extracted legal requirements.
/// </summary>
internal sealed class LegalRequirementRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<LegalRequirement>(context),
      ILegalRequirementRepository
{
    /// <summary>
    /// Gets a paginated list of legal requirements for a document.
    /// </summary>
    public async Task<PagedResult<LegalRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var query = context.LegalRequirements
            .AsNoTracking()
            .Where(x => x.DocumentId == documentId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Article)
            .ThenBy(x => x.Id)
            .Skip(pageRequest.Skip)
            .Take(pageRequest.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<LegalRequirement>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pageRequest.Page,
            PageSize = pageRequest.PageSize
        };
    }
}