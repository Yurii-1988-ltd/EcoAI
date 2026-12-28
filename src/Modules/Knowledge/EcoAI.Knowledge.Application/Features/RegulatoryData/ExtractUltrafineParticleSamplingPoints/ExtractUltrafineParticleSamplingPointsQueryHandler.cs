namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractUltrafineParticleSamplingPoints;

/// <summary>
/// Handles extraction and persistence of Annex III, Section D UFP sampling point requirements.
/// </summary>
internal sealed class ExtractUltrafineParticleSamplingPointsQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    IUltrafineParticleSamplingPointsExtractor samplingPointsExtractor,
    IUltrafineParticleSamplingPointRequirementRepository repository,
    IKnowledgeUnitOfWork unitOfWork)
    : IQueryHandler<
        ExtractUltrafineParticleSamplingPointsQuery,
        IReadOnlyCollection<ExtractedUltrafineParticleSamplingPointRequirement>>
{
    /// <summary>
    /// Retrieves the document, extracts its UFP requirements,
    /// and persists the extracted data.
    /// </summary>
    public async Task<Result<IReadOnlyCollection<ExtractedUltrafineParticleSamplingPointRequirement>>> Handle(
        ExtractUltrafineParticleSamplingPointsQuery request,
        CancellationToken cancellationToken)
    {
        var document = await documentRepository.GetByIdAsync(
            request.DocumentId,
            cancellationToken);

        if (document is null)
        {
            return KnowledgeErrors.Documents.NotFound;
        }

        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return KnowledgeErrors.Documents.EmptyDocumentContent;
        }

        var requirements = await samplingPointsExtractor.ExtractAsync(
            document.Content,
            cancellationToken);

        var entities = UltrafineParticleSamplingPointRequirementMapper.Map(
            requirements,
            document.Id);

        if (entities.IsFailure)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedUltrafineParticleSamplingPointRequirement>>(
                entities.Error);
        }

        await repository.DeleteByDocumentIdAsync(
            document.Id,
            cancellationToken);

        repository.AddRange(entities.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(requirements);
    }
}