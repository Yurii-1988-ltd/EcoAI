namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

/// <summary>
/// Handles extraction and persistence of regulatory standards.
/// </summary>
internal sealed class ExtractRegulatoryDataQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    IRegulatoryDataExtractor regulatoryDataExtractor,
    IRegulatoryStandardRepository regulatoryStandardRepository,
    IKnowledgeUnitOfWork unitOfWork)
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
        {
            return Result.Failure<IReadOnlyCollection<ExtractedRegulatoryStandard>>(
                KnowledgeErrors.Documents.NotFound);
        }

        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return Result.Failure<IReadOnlyCollection<ExtractedRegulatoryStandard>>(
                KnowledgeErrors.Documents.EmptyDocumentContent);
        }

        var standards = await regulatoryDataExtractor.ExtractAsync(
            document.Content,
            cancellationToken);

        var entities = RegulatoryStandardMapper.Map(
            standards,
            document.Id,
            DateTime.UtcNow);

        if (entities.IsFailure)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedRegulatoryStandard>>(
                entities.Error);
        }

        await regulatoryStandardRepository.DeleteByDocumentIdAsync(
            document.Id,
            cancellationToken);

        regulatoryStandardRepository.AddRange(entities.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(standards);
    }
}