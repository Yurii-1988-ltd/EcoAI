
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRequirements;
using EcoAI.Shared.CQRS;
using Microsoft.Extensions.Logging;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

internal sealed class ExtractSamplingPointRequirementsQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    ISamplingPointRequirementExtractor samplingPointRequirementExtractor,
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

        var content = document.Content;

        const string marker = "Minimum numbers of sampling points";

        var index = content.IndexOf(
            marker,
            StringComparison.OrdinalIgnoreCase);

        var excerptStart = index >= 0
            ? Math.Max(0, index - 1500)
            : 0;

        var excerptLength = index >= 0
            ? Math.Min(5000, content.Length - excerptStart)
            : Math.Min(5000, content.Length);

        var excerpt = content.Substring(
            excerptStart,
            excerptLength);

        logger.LogInformation(
            "Sampling points section diagnostic. " +
            "Content length: {ContentLength}, " +
            "Marker: {Marker}, " +
            "Index: {Index}, " +
            "Text: {Text}",
            content.Length,
            marker,
            index,
            excerpt);

        var requirements = await samplingPointRequirementExtractor.ExtractAsync(
            content,
            cancellationToken);

        logger.LogInformation(
            "Sampling point extraction completed. DocumentId: {DocumentId}, Count: {Count}",
            request.DocumentId,
            requirements.Count);

        return Result<IReadOnlyCollection<ExtractedSamplingPointRequirement>>.Success(
            requirements);
    }
}
