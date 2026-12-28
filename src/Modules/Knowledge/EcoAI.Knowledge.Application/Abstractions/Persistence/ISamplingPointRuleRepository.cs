

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for sampling point rules.
/// </summary>
public interface ISamplingPointRuleRepository : IDocumentDataRepository<SamplingPointRule>
{
    /// <summary>
    /// Gets a paginated list of sampling point rules for a document.
    /// </summary>
    /// <param name="documentId">The source document identifier.</param>
    /// <param name="pageRequest">The pagination parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A paginated collection of sampling point rules.</returns>
    Task<PagedResult<SamplingPointRule>> GetPagedAsync(
        Guid documentId,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default);
}
