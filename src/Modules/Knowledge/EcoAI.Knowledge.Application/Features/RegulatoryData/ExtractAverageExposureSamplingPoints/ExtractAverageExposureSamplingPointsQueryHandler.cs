
namespace EcoAI.Knowledge.Application.Features.RegulatoryData
    .ExtractAverageExposureSamplingPoints;

/// <summary>
/// Handles extraction and persistence of average exposure sampling point requirements.
/// </summary>
internal sealed class ExtractAverageExposureSamplingPointsQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    IAverageExposureSamplingPointsExtractor extractor,
    IAverageExposureSamplingPointRequirementRepository repository,
    IKnowledgeUnitOfWork unitOfWork)
    : IQueryHandler<
        ExtractAverageExposureSamplingPointsQuery,
        IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>>
{
    /// <summary>
    /// Retrieves the document, extracts its Section B requirements,
    /// and persists the extracted data.
    /// </summary>
    public async Task<Result<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>>> Handle(
      ExtractAverageExposureSamplingPointsQuery request,
      CancellationToken cancellationToken)
    {
        var document = await documentRepository.GetByIdAsync(
            request.DocumentId,
            cancellationToken);

        if (document is null)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>>(
                KnowledgeErrors.Documents.NotFound);
        }

        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return Result.Failure<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>>(
                KnowledgeErrors.Documents.EmptyDocumentContent);
        }

        var requirements = await extractor.ExtractAsync(
            document.Content,
            cancellationToken);

        if (requirements.Count == 0)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>>(
                Error.Validation(
                    "Knowledge.AverageExposureSamplingPoints.EmptyExtraction",
                    "No average exposure sampling point requirements were extracted; existing data was not changed."));
        }

        var entities = AverageExposureSamplingPointRequirementMapper.Map(
            requirements,
            document.Id,
            DateTime.UtcNow);

        if (entities.IsFailure)
            return Result.Failure<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>>(
                entities.Error);

        await repository.DeleteByDocumentIdAsync(
            document.Id,
            cancellationToken);

        repository.AddRange(entities.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(requirements);
    }
}