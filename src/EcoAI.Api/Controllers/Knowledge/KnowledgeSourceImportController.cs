using EcoAI.Knowledge.Application.Features.Sources.ImportKnowledgeSource;

namespace EcoAI.Api.Controllers.Knowledge;

[Route(ApiEndpoints.Knowledge.Sources)]
public class KnowledgeSourceImportController(ISender sender) : ApiController
{
    [HttpPost("{sourceId:guid}/import")]
    public async Task<ActionResult<int>> Import(
        Guid sourceId,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ImportKnowledgeSourceCommand(sourceId),
            cancellationToken);

        return HandleResult(result);
    }
}