namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRules;

/// <summary>
/// Handles requests to extract and persist qualitative sampling point rules
/// from a stored regulatory document.
/// </summary>
internal sealed class ExtractSamplingPointRulesQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    ISamplingPointRuleExtractor samplingPointRuleExtractor,
    ISamplingPointRuleRepository samplingPointRuleRepository,
    IKnowledgeUnitOfWork unitOfWork)
    : IQueryHandler<
        ExtractSamplingPointRulesQuery,
        IReadOnlyCollection<ExtractedSamplingPointRule>>
{
    /// <summary>
    /// Loads the document, extracts its sampling point rules,
    /// and persists the extracted data.
    /// </summary>
    public async Task<Result<IReadOnlyCollection<ExtractedSamplingPointRule>>> Handle(
        ExtractSamplingPointRulesQuery request,
        CancellationToken cancellationToken)
    {
        var document = await documentRepository.GetByIdAsync(
            request.DocumentId,
            cancellationToken);

        if (document is null)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedSamplingPointRule>>(
                KnowledgeErrors.Documents.NotFound);
        }

        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return Result.Failure<IReadOnlyCollection<ExtractedSamplingPointRule>>(
                KnowledgeErrors.Documents.EmptyDocumentContent);
        }

        var rules = await samplingPointRuleExtractor.ExtractAsync(
            document.Content,
            cancellationToken);

        var entities = SamplingPointRuleMapper.Map(
            rules,
            document.Id,
            DateTime.UtcNow);

        if (entities.IsFailure)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedSamplingPointRule>>(
                entities.Error);
        }

        await samplingPointRuleRepository.DeleteByDocumentIdAsync(
            document.Id,
            cancellationToken);

        samplingPointRuleRepository.AddRange(entities.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success<IReadOnlyCollection<ExtractedSamplingPointRule>>(
            rules);
    }
}