using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.CreateKnowledgeSource;

public sealed class CreateKnowledgeSourceCommandHandler(
    IKnowledgeSourceRepository repository,
    IKnowledgeUnitOfWork unitOfWork)
    : ICommandHandler<CreateKnowledgeSourceCommand, Guid>
{
    public async Task<Result<Guid>> Handle(
        CreateKnowledgeSourceCommand request,
        CancellationToken cancellationToken)
    {
        var result = KnowledgeSource.Create(
            request.Name,
            request.BaseUrl,
            request.Type);

        if (result.IsFailure)
            return result.Error;

        var source = result.Value;

        await repository.AddAsync(source, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(source.Id);
    }
}