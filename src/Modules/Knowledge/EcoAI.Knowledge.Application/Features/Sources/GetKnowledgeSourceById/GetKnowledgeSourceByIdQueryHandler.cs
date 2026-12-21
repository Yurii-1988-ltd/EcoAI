using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Contracts.DTOs.Source;
using EcoAI.Knowledge.Domain.Errors;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Sources.GetKnowledgeSourceById;

internal sealed class GetKnowledgeSourceByIdQueryHandler(
    IKnowledgeSourceRepository repository)
    : IQueryHandler<GetKnowledgeSourceByIdQuery, KnowledgeSourceResponse>
{
    public async Task<Result<KnowledgeSourceResponse>> Handle(
        GetKnowledgeSourceByIdQuery request,
        CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            return KnowledgeErrors.Sources.NotFound;

        var source = await repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (source is null)
            return KnowledgeErrors.Sources.NotFound;

        var response = new KnowledgeSourceResponse(
            source.Id,
            source.Name,
            source.BaseUrl,
            source.Type,
            source.IsActive,
            source.CreatedAtUtc);

        return Result<KnowledgeSourceResponse>.Success(response);
    }
}