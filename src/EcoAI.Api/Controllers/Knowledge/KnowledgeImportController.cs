using EcoAI.Knowledge.Application.Features.Documents.DownloadKnowledgeDocument;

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
}
