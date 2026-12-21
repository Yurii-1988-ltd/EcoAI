using EcoAI.Knowledge.Application.Features.CreateKnowledgeSource;
using EcoAI.Knowledge.Application.Features.Sources.DeactivateKnowledgeSource;
using EcoAI.Knowledge.Application.Features.Sources.GetKnowledgeSourceById;
using EcoAI.Knowledge.Application.Features.Sources.GetKnowledgeSources;
using EcoAI.Knowledge.Application.Features.UpdateKnowledgeSource;
using EcoAI.Knowledge.Contracts.DTOs.Source;

namespace EcoAI.Api.Controllers.Knowledge;

[Route(ApiEndpoints.Knowledge.Sources)]
public sealed class KnowledgeSourcesController(
    ISender sender) : ApiController
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<KnowledgeSourceResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetKnowledgeSourcesQuery(),
            cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<KnowledgeSourceResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetKnowledgeSourceByIdQuery(id),
            cancellationToken);

        return HandleResult(result);
    }
    [HttpPost]
    public async Task<ActionResult<Guid>> Create(
     CreateKnowledgeSourceRequest request,
     CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateKnowledgeSourceCommand(
                request.Name,
                request.BaseUrl,
                request.Type),
            cancellationToken);

        if (result.IsFailure)
            return HandleResult(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value },
            null);
    }
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
     Guid id,
     UpdateKnowledgeSourceRequest request,
     CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateKnowledgeSourceCommand(
                id,
                request.Name,
                request.BaseUrl,
                request.Type),
            cancellationToken);

        return HandleResult(result);
    }
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deactivate(
      Guid id,
      CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new DeactivateKnowledgeSourceCommand(id),
            cancellationToken);

        return HandleResult(result);
    }
}
