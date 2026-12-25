
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRules;

/// <summary>
/// Handles requests to extract qualitative sampling point rules
/// from a stored regulatory document.
/// </summary>
internal sealed class ExtractSamplingPointRulesQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    ISamplingPointRuleExtractor samplingPointRuleExtractor)
    : IQueryHandler<
        ExtractSamplingPointRulesQuery,
        IReadOnlyCollection<ExtractedSamplingPointRule>>
{
    /// <summary>
    /// Loads the document and extracts its sampling point rules.
    /// </summary>
    public async Task<Result<IReadOnlyCollection<ExtractedSamplingPointRule>>> Handle(
        ExtractSamplingPointRulesQuery request,
        CancellationToken cancellationToken)
    {
        // Load the regulatory document.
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

        // Ensure that the document contains extracted text.
        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return Result<IReadOnlyCollection<ExtractedSamplingPointRule>>.Failure(
                Error.Validation(
                    "Knowledge.DocumentContentMissing",
                    "Knowledge document does not contain extracted text."));
        }

        // Extract qualitative sampling point rules.
        var rules = await samplingPointRuleExtractor.ExtractAsync(
            document.Content,
            cancellationToken);

        return Result<IReadOnlyCollection<ExtractedSamplingPointRule>>.Success(
            rules);
    }
}
