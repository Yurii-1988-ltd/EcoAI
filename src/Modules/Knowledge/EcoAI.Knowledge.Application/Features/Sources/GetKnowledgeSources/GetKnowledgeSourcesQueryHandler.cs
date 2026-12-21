using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Application.Mapping;
using EcoAI.Knowledge.Contracts.DTOs.Source;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Sources.GetKnowledgeSources;

internal sealed class GetKnowledgeSourcesQueryHandler(
    IKnowledgeSourceRepository repository)
    : IQueryHandler<GetKnowledgeSourcesQuery,
        IReadOnlyList<KnowledgeSourceResponse>>
{
    public async Task<Result<IReadOnlyList<KnowledgeSourceResponse>>> Handle(
        GetKnowledgeSourcesQuery request,
        CancellationToken cancellationToken)
    {
        var sources = await repository.GetAllAsync(cancellationToken);
        var response = sources.Select(s => s.ToResponse()).ToList();


        return Result<IReadOnlyList<KnowledgeSourceResponse>>.Success(response);
    }
}