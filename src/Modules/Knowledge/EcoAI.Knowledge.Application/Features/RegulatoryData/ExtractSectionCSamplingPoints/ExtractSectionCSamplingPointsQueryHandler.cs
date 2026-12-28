namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSectionCSamplingPoints;

/// <summary>
/// Handles extraction and persistence of Annex III, Section C sampling point requirements.
/// </summary>
internal sealed class ExtractSectionCSamplingPointsQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    ISectionCSamplingPointsExtractor samplingPointsExtractor,
    ICriticalLevelSamplingPointRequirementRepository repository,
    IKnowledgeUnitOfWork unitOfWork)
    : IQueryHandler<
        ExtractSectionCSamplingPointsQuery,
        IReadOnlyCollection<ExtractedCriticalLevelSamplingPointRequirement>>
{
    /// <summary>
    /// Retrieves the document, extracts its Section C requirements,
    /// and persists the extracted data.
    /// </summary>
    public async Task<Result<IReadOnlyCollection<ExtractedCriticalLevelSamplingPointRequirement>>> Handle(
        ExtractSectionCSamplingPointsQuery request,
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

        var entities = CriticalLevelSamplingPointRequirementMapper.Map(
            requirements,
            document.Id,
            DateTime.UtcNow);

        if (entities.IsFailure)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedCriticalLevelSamplingPointRequirement>>(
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