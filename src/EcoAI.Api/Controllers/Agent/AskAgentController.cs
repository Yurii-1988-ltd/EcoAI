using EcoAI.Agent.Application.Features.AskAgent;

namespace EcoAI.Api.Controllers.Agent;

[Route(ApiEndpoints.Agent.Ask)]
public sealed class AskAgentController(ISender sender) : ApiController
{
    [HttpPost]
    public async Task<ActionResult<string>> Ask(
        [FromBody] AskAgentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new AskAgentCommand(request.Message),
            cancellationToken);

        return HandleResult(result);
    }

}
public record AskAgentRequest(string Message);