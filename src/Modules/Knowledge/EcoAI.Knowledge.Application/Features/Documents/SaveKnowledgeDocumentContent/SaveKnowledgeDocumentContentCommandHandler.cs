using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Documents.SaveKnowledgeDocumentContent;

internal sealed class SaveKnowledgeDocumentContentCommandHandler(
                IKnowledgeDocumentRepository repository,
                IKnowledgeUnitOfWork unitOfWork) : ICommandHandler<SaveKnowledgeDocumentContentCommand>
{
    public async Task<Result> Handle(SaveKnowledgeDocumentContentCommand request, CancellationToken cancellationToken)
    {
        var document = await repository.GetByExternalIdAsync(request.Source, request.ExternalDocumentId, cancellationToken);

        if (document is null)
        {
            return Result.Failure(
                Error.NotFound(
                    "KnowledgeDocument.NotFound",
                    $"Document '{request.ExternalDocumentId}' from source '{request.Source}' was not found."));
          
        }
        var updateContentResult = document.UpdateContent(request.Content);
        if (updateContentResult.IsFailure)
        
            return updateContentResult.Error;
        repository.Update(document);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();

    }
}

