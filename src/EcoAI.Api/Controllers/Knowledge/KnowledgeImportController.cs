

namespace EcoAI.Api.Controllers.Knowledge;

/// <summary>
/// Provides endpoints for importing, downloading
/// and extracting regulatory knowledge documents.
/// </summary>
[Route(ApiEndpoints.Knowledge.Documents)]
public sealed class KnowledgeImportController(ISender sender, IKnowledgeSourceRepository sourceRepository) : ApiController
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<KnowledgeDocumentDto>>> GetDocuments(
      [FromQuery] int page = 1,
      [FromQuery] int pageSize = 20,
      CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetKnowledgeDocumentsQuery(page, pageSize),
            cancellationToken);

        if (result.IsFailure)
        {
            return HandleResult(
                Result<PagedResult<KnowledgeDocumentDto>>.Failure(result.Error));
        }

        var sources = await sourceRepository.GetAllAsync(cancellationToken);

        var response = result.Value.ToDto(sources);

        return HandleResult(
            Result<PagedResult<KnowledgeDocumentDto>>.Success(response));
    }
    /// <summary>
    /// Gets paginated legal requirements extracted from a knowledge document.
    /// </summary>
    [HttpGet("document/{documentId:guid}/legal-requirements")]
    [ProducesResponseType(
        typeof(PagedResult<LegalRequirementDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<LegalRequirementDto>>>
        GetLegalRequirements(
            Guid documentId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetLegalRequirementsQuery(documentId, page, pageSize),
            cancellationToken);

        return HandleResult(result);
    }
    /// <summary>
    /// Gets all regulatory data extracted from a knowledge document.
    /// </summary>
    [HttpGet("document/{documentId:guid}/regulatory-data")]
    [ProducesResponseType(
        typeof(DocumentRegulatoryDataDto),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<DocumentRegulatoryDataDto>> GetDocumentRegulatoryData(
        Guid documentId,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetDocumentRegulatoryDataQuery(documentId),
            cancellationToken);

        return HandleResult(result);
    }
    /// <summary>
    /// Gets paginated ultrafine particle sampling point requirements for a knowledge document.
    /// </summary>
    [HttpGet("document/{documentId:guid}/ultrafine-particle-sampling-points")]
    [ProducesResponseType(
        typeof(PagedResult<UltrafineParticleSamplingPointRequirementDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<UltrafineParticleSamplingPointRequirementDto>>>
        GetUltrafineParticleSamplingPoints(
            Guid documentId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetUltrafineParticleSamplingPointsQuery(documentId, page, pageSize),
            cancellationToken);

        return HandleResult(result, x => x.ToDto());
    }
    /// <summary>
    /// Gets paginated critical level sampling point requirements for a knowledge document.
    /// </summary>
    [HttpGet("document/{documentId:guid}/critical-level-sampling-points")]
    [ProducesResponseType(
        typeof(PagedResult<CriticalLevelSamplingPointRequirementDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<CriticalLevelSamplingPointRequirementDto>>>
        GetCriticalLevelSamplingPoints(
            Guid documentId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetCriticalLevelSamplingPointsQuery(documentId, page, pageSize),
            cancellationToken);

        return HandleResult(result, x => x.ToDto());
    }
    /// <summary>
    /// Gets paginated sampling point rules for a knowledge document.
    /// </summary>
    [HttpGet("document/{documentId:guid}/sampling-point-rules")]
    public async Task<ActionResult<PagedResult<SamplingPointRuleDto>>> GetSamplingPointRules(
        Guid documentId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetSamplingPointRulesQuery(documentId, page, pageSize),
            cancellationToken);

        if (result.IsFailure)
        {
            return HandleResult(
                Result<PagedResult<SamplingPointRuleDto>>.Failure(result.Error));
        }

        return HandleResult(
            Result<PagedResult<SamplingPointRuleDto>>.Success(
                result.Value.ToDto()));
    }
    /// <summary>
    /// Gets paginated regulatory standards extracted from a knowledge document.
    /// </summary>
    [HttpGet("document/{documentId:guid}/regulatory-standards")]
    [ProducesResponseType(typeof(PagedResult<RegulatoryStandardDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<RegulatoryStandardDto>>> GetRegulatoryStandards(
        Guid documentId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetRegulatoryStandardsQuery(documentId, page, pageSize),
            cancellationToken);

        return HandleResult(result, x => x.ToDto());
    }

    /// <summary>
    /// Gets paginated quantitative sampling point requirements for a knowledge document.
    /// </summary>
    [HttpGet("document/{documentId:guid}/sampling-point-requirements")]
    [ProducesResponseType(
        typeof(PagedResult<SamplingPointRequirementDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<SamplingPointRequirementDto>>> GetSamplingPointRequirements(
        Guid documentId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetSamplingPointRequirementsQuery(documentId, page, pageSize),
            cancellationToken);

        return HandleResult(result, x => x.ToDto());
    }

    /// <summary>
    /// Gets paginated average exposure sampling point requirements for a knowledge document.
    /// </summary>
    [HttpGet("document/{documentId:guid}/average-exposure-sampling-points")]
    [ProducesResponseType(
        typeof(PagedResult<AverageExposureSamplingPointRequirementDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<AverageExposureSamplingPointRequirementDto>>>
        GetAverageExposureSamplingPoints(
            Guid documentId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new GetAverageExposureSamplingPointsQuery(documentId, page, pageSize),
            cancellationToken);

        return HandleResult(result, x => x.ToDto());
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
    /// <summary>
    /// Extracts legal requirements from a Ukrainian regulatory document.
    /// </summary>
    [HttpPost("document/{documentId:guid}/extract-legal-requirements")]
    [ProducesResponseType(
        typeof(IReadOnlyCollection<ExtractedLegalRequirement>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<ExtractedLegalRequirement>>>
        ExtractLegalRequirements(
            Guid documentId,
            CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ExtractLegalRequirementsQuery(documentId),
            cancellationToken);

        return HandleResult(result);
    }

}
