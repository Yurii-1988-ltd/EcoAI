

using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

internal sealed class ExtractRegulatoryDataQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    IRegulatoryDataExtractor regulatoryDataExtractor)
    : IQueryHandler<
        ExtractRegulatoryDataQuery,
        IReadOnlyCollection<ExtractedRegulatoryStandard>>
{
    public async Task<Result<IReadOnlyCollection<ExtractedRegulatoryStandard>>> Handle(
        ExtractRegulatoryDataQuery request,
        CancellationToken cancellationToken)
    {
        var document = await documentRepository.GetByIdAsync(
            request.DocumentId,
            cancellationToken);

        if (document is null)
            return Error.NotFound(
                "Knowledge.DocumentNotFound",
                "Knowledge document was not found.");

        if (string.IsNullOrWhiteSpace(document.Content))
            return Error.Validation(
                "Knowledge.DocumentContentMissing",
                "Knowledge document does not contain extracted text.");

        var standards = await regulatoryDataExtractor.ExtractAsync(
            document.Content,
            cancellationToken);

        return Result<IReadOnlyCollection<ExtractedRegulatoryStandard>>
            .Success(standards);
    }
}