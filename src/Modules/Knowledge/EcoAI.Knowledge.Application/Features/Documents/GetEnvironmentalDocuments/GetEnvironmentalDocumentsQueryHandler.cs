using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Application.Features.GetEnvironmentalDocuments;
using EcoAI.Knowledge.Domain.Services.Classification;
using EcoAI.Shared.CQRS;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Application.Features.Documents.GetEnvironmentalDocuments;

internal sealed class GetEnvironmentalDocumentsQueryHandler(
    IKnowledgeDocumentRepository repository)
    : IQueryHandler<
        GetEnvironmentalDocumentsQuery,
        PagedResult<EnvironmentalDocumentDto>>
{
    public async Task<Result<PagedResult<EnvironmentalDocumentDto>>> Handle(
        GetEnvironmentalDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        var candidates = await repository.GetClassificationCandidatesAsync(
            cancellationToken);

        var documents = candidates
            .Select(Classify)
            .Where(document => MatchesFilters(document, request))
            .ToList();

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var result = new PagedResult<EnvironmentalDocumentDto>
        {
            Items = documents
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList(),

            Page = page,
            PageSize = pageSize,
            TotalCount = documents.Count
        };

        return Result<PagedResult<EnvironmentalDocumentDto>>.Success(result);
    }

    private static EnvironmentalDocumentDto Classify(
        KnowledgeDocumentClassificationCandidate document)
    {
        var classification =
            EnvironmentalDocumentClassifier.Classify(document.Title);

        return new EnvironmentalDocumentDto(
            document.Id,
            document.Title,
            classification.IsEnvironmental,
            classification.Categories,
            classification.MatchedKeywords);
    }

    private static bool MatchesFilters(
        EnvironmentalDocumentDto document,
        GetEnvironmentalDocumentsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.Search) &&
            !document.Title.Contains(
                request.Search.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (request.Category.HasValue &&
            !document.Categories.Contains(request.Category.Value))
        {
            return false;
        }

        if (request.IsEnvironmental.HasValue &&
            document.IsEnvironmental != request.IsEnvironmental.Value)
        {
            return false;
        }

        return true;
    }
}