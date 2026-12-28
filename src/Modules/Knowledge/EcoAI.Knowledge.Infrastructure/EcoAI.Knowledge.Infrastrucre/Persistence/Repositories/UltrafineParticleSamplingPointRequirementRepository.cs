using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

internal sealed class UltrafineParticleSamplingPointRequirementRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<UltrafineParticleSamplingPointRequirement>(context),
      IUltrafineParticleSamplingPointRequirementRepository
{
    /// <inheritdoc />
    public async Task<PagedResult<UltrafineParticleSamplingPointRequirement>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        var query = context.UltrafineParticleSamplingPointRequirements
            .AsNoTracking()
            .Where(x => x.DocumentId == documentId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.Id)
            .Skip(pageRequest.Skip)
            .Take(pageRequest.Take)
            .ToListAsync(cancellationToken);

        return new PagedResult<UltrafineParticleSamplingPointRequirement>
        {
            Items = items,
            TotalCount = totalCount,
            Page = pageRequest.Page,
            PageSize = pageRequest.PageSize
        };
    }
}