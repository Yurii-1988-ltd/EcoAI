using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSectionCSamplingPoints;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractUltrafineParticleSamplingPoints;

namespace EcoAI.Api.Controllers.Knowledge;

/// <summary>
/// Provides endpoints for importing, downloading
/// and extracting regulatory knowledge documents.
/// </summary>
[Route(ApiEndpoints.Knowledge.Documents)]
public sealed class KnowledgeImportController(ISender sender) : ApiController
{
    /// <summary>
    /// Gets a paginated list of knowledge documents.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<KnowledgeDocumentDto>>> GetDocuments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetKnowledgeDocumentsQuery(page, pageSize),
            cancellationToken);

        return HandleResult(
            Result<PagedResult<KnowledgeDocumentDto>>.Success(
                result.Value.ToDto()));
    }

    /// <summary>
    /// Imports the Zakon.Rada document catalog.
    /// </summary>
    [HttpPost("zakon-rada")]
    public async Task<ActionResult<int>> ImportZakonRadaCatalog(
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ImportZakonRadaCatalogCommand(),
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Downloads the content of a knowledge document.
    /// </summary>
    [HttpPost("document/{documentId:guid}/download")]
    public async Task<IActionResult> DownloadKnowledgeDocument(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new DownloadKnowledgeDocumentCommand(documentId),
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Extracts general regulatory standards from a document.
    /// </summary>
    [HttpPost("document/{documentId:guid}/extract")]
    public async Task<ActionResult<IReadOnlyCollection<ExtractedRegulatoryStandard>>> ExtractRegulatoryData(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ExtractRegulatoryDataQuery(documentId),
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Extracts quantitative sampling point requirements
    /// from Annex III, Section A.1.
    /// </summary>
    [HttpPost("document/{documentId:guid}/extract-sampling-points")]
    public async Task<ActionResult<IReadOnlyCollection<ExtractedSamplingPointRequirement>>> ExtractSamplingPoints(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ExtractSamplingPointRequirementsQuery(documentId),
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Extracts qualitative sampling point rules
    /// from Annex III, Section A.
    /// </summary>
    [HttpPost("document/{documentId:guid}/extract-sampling-point-rules")]
    public async Task<ActionResult<IReadOnlyCollection<ExtractedSamplingPointRule>>> ExtractSamplingPointRules(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ExtractSamplingPointRulesQuery(documentId),
            cancellationToken);

        return HandleResult(result);
    }

    /// <summary>
    /// Extracts average exposure sampling point requirements
    /// from Annex III, Section B.
    /// </summary>
    [HttpPost("document/{documentId:guid}/extract-average-exposure-sampling-points")]
    public async Task<ActionResult<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>>> ExtractAverageExposureSamplingPoints(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ExtractAverageExposureSamplingPointsQuery(documentId),
            cancellationToken);

        return HandleResult(result);
    }
    /// <summary>
    /// Extracts Annex III, Section C sampling point requirements.
    /// </summary>
    [HttpPost("document/{documentId:guid}/extract-section-c-sampling-points")]
    public async Task<ActionResult<IReadOnlyCollection<ExtractedCriticalLevelSamplingPointRequirement>>> ExtractSectionCSamplingPoints(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ExtractSectionCSamplingPointsQuery(documentId),
            cancellationToken);

        return HandleResult(result);
    }
    /// <summary>
    /// Extracts Annex III, Section D ultrafine particle sampling point requirements.
    /// </summary>
    [HttpPost("document/{documentId:guid}/extract-ultrafine-particle-sampling-points")]
    public async Task<ActionResult<IReadOnlyCollection<ExtractedUltrafineParticleSamplingPointRequirement>>> ExtractUltrafineParticleSamplingPoints(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ExtractUltrafineParticleSamplingPointsQuery(documentId),
            cancellationToken);

        return HandleResult(result);
    }
}
