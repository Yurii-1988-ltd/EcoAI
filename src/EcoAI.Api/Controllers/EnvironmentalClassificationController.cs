using EcoAI.Knowledge.Application.Features.Documents.GetEnvironmentalDocuments;
using EcoAI.Knowledge.Application.Features.GetEnvironmentalDocuments;
using EcoAI.Knowledge.Domain.Services.Classification;

namespace EcoAI.Api.Controllers;

[Route(ApiEndpoints.Knowledge.Classification)]
public sealed class EnvironmentalClassificationController(
    ISender sender) : ApiController
{
    [HttpGet("documents")]
    public async Task<ActionResult<PagedResult<EnvironmentalDocumentDto>>> GetDocuments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] EnvironmentalCategory? category = null,
        [FromQuery] bool? isEnvironmental = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetEnvironmentalDocumentsQuery(
            page,
            pageSize,
            search,
            category,
            isEnvironmental);

        var result = await sender.Send(query, cancellationToken);

        return HandleResult(result);
    }
}
