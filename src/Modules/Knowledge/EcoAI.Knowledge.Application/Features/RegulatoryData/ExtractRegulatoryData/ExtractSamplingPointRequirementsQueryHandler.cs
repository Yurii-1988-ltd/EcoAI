using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;
using Microsoft.Extensions.Logging;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRequirements;

/// <summary>
/// Handles extraction and persistence of sampling point requirements.
/// </summary>
internal sealed class ExtractSamplingPointRequirementsQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    ISamplingPointRequirementExtractor samplingPointRequirementExtractor,
    ISamplingPointRequirementRepository samplingPointRequirementRepository,
    IKnowledgeUnitOfWork unitOfWork,
    ILogger<ExtractSamplingPointRequirementsQueryHandler> logger)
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

        logger.LogInformation(
            "Sampling point extraction completed. DocumentId: {DocumentId}, Count: {Count}",
            request.DocumentId,
            requirements.Count);

        var entities = SamplingPointRequirementMapper.Map(
            requirements,
            document.Id,
            DateTime.UtcNow);

        await samplingPointRequirementRepository.DeleteByDocumentIdAsync(
            document.Id,
            cancellationToken);

        samplingPointRequirementRepository.AddRange(entities);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<IReadOnlyCollection<ExtractedSamplingPointRequirement>>.Success(
            requirements);
    }
}