using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Errors;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Sources.DeactivateKnowledgeSource;

internal sealed class DeactivateKnowledgeSourceCommandHandler(IKnowledgeSourceRepository repository, IKnowledgeUnitOfWork unitOfWork) : ICommandHandler<DeactivateKnowledgeSourceCommand>
{
    public async Task<Result> Handle(DeactivateKnowledgeSourceCommand request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            return KnowledgeErrors.Sources.InvalidId;
        var source = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (source is null)
            return KnowledgeErrors.Sources.NotFound;
        source.Deactivate();
        repository.Update(source);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
