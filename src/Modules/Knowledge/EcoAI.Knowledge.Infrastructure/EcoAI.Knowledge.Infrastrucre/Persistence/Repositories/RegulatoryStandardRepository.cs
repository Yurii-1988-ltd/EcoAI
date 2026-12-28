using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Gets a paginated list of regulatory standards for a document.
/// </summary>
internal sealed class RegulatoryStandardRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<RegulatoryStandard>(context),
      IRegulatoryStandardRepository
{
    /// <summary>
    /// Gets a paginated list of sampling point rules for a document.
    /// </summary>
    public async Task<PagedResult<RegulatoryStandard>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var query = context.RegulatoryStandards
            .AsNoTracking()
            .Where(x => x.DocumentId == documentId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Id)
            .Skip(pageRequest.Skip)
            .Take(pageRequest.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<RegulatoryStandard>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pageRequest.Page,
            PageSize = pageRequest.PageSize

        };

    }
}