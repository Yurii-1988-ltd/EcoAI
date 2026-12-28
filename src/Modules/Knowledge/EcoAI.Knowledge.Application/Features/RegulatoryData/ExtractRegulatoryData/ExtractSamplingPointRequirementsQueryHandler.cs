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
            return Result.Failure<IReadOnlyCollection<ExtractedSamplingPointRequirement>>(
                KnowledgeErrors.Documents.NotFound);
        }

        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return Result.Failure<IReadOnlyCollection<ExtractedSamplingPointRequirement>>(
                KnowledgeErrors.Documents.EmptyDocumentContent);
        }

        var requirements = await samplingPointRequirementExtractor.ExtractAsync(
            document.Content,
            cancellationToken);

        if (requirements.Count == 0)
        {
            logger.LogWarning(
                "Sampling point extraction returned no requirements. Existing data was not changed. DocumentId: {DocumentId}",
                request.DocumentId);

            return Result.Failure<IReadOnlyCollection<ExtractedSamplingPointRequirement>>(
                Error.Validation(
                    "Knowledge.SamplingPointRequirements.EmptyExtraction",
                    "No sampling point requirements were extracted; existing data was not changed."));
        }

        logger.LogInformation(
            "Sampling point extraction completed. DocumentId: {DocumentId}, Count: {Count}",
            request.DocumentId,
            requirements.Count);

        var entities = SamplingPointRequirementMapper.Map(
            requirements,
            document.Id,
            DateTime.UtcNow);

        if (entities.IsFailure)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedSamplingPointRequirement>>(
                entities.Error);
        }

        await samplingPointRequirementRepository.DeleteByDocumentIdAsync(
            document.Id,
            cancellationToken);

        samplingPointRequirementRepository.AddRange(entities.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success<IReadOnlyCollection<ExtractedSamplingPointRequirement>>(
            requirements);
    }
}