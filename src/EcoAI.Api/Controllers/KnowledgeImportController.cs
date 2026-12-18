using EcoAI.Knowledge.Application.Features.DownloadZakonRadaDocument;
using EcoAI.Knowledge.Application.Features.ImportZakonRadaCatalog;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EcoAI.Api.Controllers;

[Route("api/knowledge/import")]
public sealed class KnowledgeImportController(ISender sender) : ApiController
{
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
}