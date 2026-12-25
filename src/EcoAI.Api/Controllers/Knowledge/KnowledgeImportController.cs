using EcoAI.Knowledge.Application.Features.Documents.DownloadKnowledgeDocument;
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRequirements;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRules;

namespace EcoAI.Api.Controllers.Knowledge;

[Route(ApiEndpoints.Knowledge.Documents)]
public sealed class KnowledgeImportController(ISender sender) : ApiController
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

        return HandleResult(
            Result<PagedResult<KnowledgeDocumentDto>>.Success(
                result.Value.ToDto()));
    }

    [HttpPost("zakon-rada")]
    public async Task<ActionResult<int>> ImportZakonRadaCatalog(
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ImportZakonRadaCatalogCommand(),
            cancellationToken);

        return HandleResult(result);
    }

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
    /// Extracts qualitative sampling point rules from a regulatory document.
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
}
