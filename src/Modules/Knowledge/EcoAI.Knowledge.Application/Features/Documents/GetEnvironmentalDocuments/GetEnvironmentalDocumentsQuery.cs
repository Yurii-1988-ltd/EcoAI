using EcoAI.Knowledge.Application.Features.GetEnvironmentalDocuments;
using EcoAI.Knowledge.Domain.Services.Classification;
using EcoAI.Shared.CQRS;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Application.Features.Documents.GetEnvironmentalDocuments;

public sealed record GetEnvironmentalDocumentsQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    EnvironmentalCategory? Category = null,
    bool? IsEnvironmental = null)
    : IQuery<PagedResult<EnvironmentalDocumentDto>>;