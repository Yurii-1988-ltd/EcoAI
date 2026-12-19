

namespace EcoAI.Api.Controllers;

[Route("api/knowledge/documents")]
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

        if (result.IsFailure)
           return BadRequest(result.Error);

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
    [HttpPost("zakon-rada/document")]
    public async Task<ActionResult<string>> DownloadZakonRadaDocument(
    [FromQuery] string url,
    [FromQuery] string source,
    [FromQuery] string externalDocumentId,
    CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new DownloadZakonRadaDocumentCommand(url, source, externalDocumentId),
            cancellationToken);

        return HandleResult(result);
    }
    [HttpGet("test-exception")]
    public IActionResult TestException()
    {
        throw new InvalidOperationException("Test exception");
    }
}