
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRequirements;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

internal sealed class ExtractSamplingPointRequirementsQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    ISamplingPointRequirementExtractor samplingPointRequirementExtractor)
    : IQueryHandler<
        ExtractSamplingPointRequirementsQuery,
        IReadOnlyCollection<ExtractedSamplingPointRequirement>>
{
    public async Task<Result<IReadOnlyCollection<ExtractedSamplingPointRequirement>>> Handle(
        ExtractSamplingPointRequirementsQuery request,
        CancellationToken cancellationToken)
    {
        var document = await documentRepository.GetByIdAsync(
            request.DocumentId,
            cancellationToken);

        if (document is null)
        {
            return Result<IReadOnlyCollection<ExtractedSamplingPointRequirement>>.Failure(
                Error.NotFound(
                    "Knowledge.DocumentNotFound",
                    "Knowledge document was not found."));
        }

        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return Result<IReadOnlyCollection<ExtractedSamplingPointRequirement>>.Failure(
                Error.Validation(
                    "Knowledge.DocumentContentMissing",
                    "Knowledge document does not contain extracted text."));
        }

        var requirements = await samplingPointRequirementExtractor.ExtractAsync(
            document.Content,
            cancellationToken);

        return Result<IReadOnlyCollection<ExtractedSamplingPointRequirement>>.Success(
            requirements);
    }
}
