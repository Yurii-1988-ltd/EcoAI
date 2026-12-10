using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Errors;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.UpdateKnowledgeSource;

internal sealed class UpdateKnowledgeSourceCommandHandler(
    IKnowledgeSourceRepository repository,
    IKnowledgeUnitOfWork unitOfWork)
    : ICommandHandler<UpdateKnowledgeSourceCommand>
{
    public async Task<Result> Handle(
        UpdateKnowledgeSourceCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            return KnowledgeErrors.Sources.InvalidId;

        var source = await repository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (source is null)
            return KnowledgeErrors.Sources.NotFound;

        var updateResult = source.Update(
            request.Name,
            request.BaseUrl,
            request.Type);

        if (updateResult.IsFailure)
            return updateResult;

        repository.Update(source);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}