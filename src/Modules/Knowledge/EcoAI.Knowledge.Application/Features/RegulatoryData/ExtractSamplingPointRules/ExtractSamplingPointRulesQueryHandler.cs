using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Application.Mapping;
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Shared.CQRS;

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
            return Result<IReadOnlyCollection<ExtractedSamplingPointRule>>.Failure(
                Error.NotFound(
                    "Knowledge.DocumentNotFound",
                    "Knowledge document was not found."));
        }

        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return Result<IReadOnlyCollection<ExtractedSamplingPointRule>>.Failure(
                Error.Validation(
                    "Knowledge.DocumentContentMissing",
                    "Knowledge document does not contain extracted text."));
        }

        var rules = await samplingPointRuleExtractor.ExtractAsync(
            document.Content,
            cancellationToken);

        var entities = SamplingPointRuleMapper.Map(
            rules,
            document.Id,
            DateTime.UtcNow);

        await samplingPointRuleRepository.DeleteByDocumentIdAsync(
            document.Id,
            cancellationToken);

        samplingPointRuleRepository.AddRange(entities);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<IReadOnlyCollection<ExtractedSamplingPointRule>>.Success(
            rules);
    }
}