using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;
/// <summary>
/// Gets a paginated list of regulatory standards for a document.
/// </summary>
/// <param name="documentId">The source document identifier.</param>
/// <param name="pageRequest">The pagination parameters.</param>
/// <param name="cancellationToken">The cancellation token.</param>
/// <returns>A paginated collection of regulatory standards.</returns>
public interface IRegulatoryStandardRepository : IDocumentDataRepository<RegulatoryStandard>
{
    /// <summary>
    /// Gets a paginated list of sampling point rules for a document.
    /// </summary>
    /// <param name="documentId">The source document identifier.</param>
    /// <param name="pageRequest">The pagination parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A paginated collection of sampling point rules.</returns>
    Task<PagedResult<RegulatoryStandard>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default);
}
