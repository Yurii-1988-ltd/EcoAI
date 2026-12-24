
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Sources.ImportKnowledgeSource;

internal sealed class ImportKnowledgeSourceCommandHandler(
    IKnowledgeSourceRepository sourceRepository,
    IKnowledgeDocumentRepository documentRepository,
    IKnowledgeSourceConnectorResolver connectorResolver,
    IKnowledgeUnitOfWork unitOfWork)
    : ICommandHandler<ImportKnowledgeSourceCommand, int>
{
    public async Task<Result<int>> Handle(
        ImportKnowledgeSourceCommand request,
        CancellationToken cancellationToken)
    {
        var source = await sourceRepository.GetByIdAsync(
            request.SourceId,
            cancellationToken);

        if (source is null)
        {
            return Error.NotFound(
                "Knowledge.SourceNotFound",
                "Knowledge source was not found.");
        }

        if (!source.IsActive)
        {
            return Error.Validation(
                "Knowledge.SourceInactive",
                "Knowledge source is inactive.");
        }

        if (!connectorResolver.TryGetConnector(source, out var connector))
        {
            return Error.Validation(
                "Knowledge.UnsupportedSource",
                $"Для джерела {source.BaseUrl} ще не реалізовано конектор.");
        }

        var discoveredDocuments = await connector!.DiscoverAsync(
            source.BaseUrl,
            cancellationToken);
      

        var importedCount = 0;


        foreach (var discovered in discoveredDocuments)
        {
            var externalDocumentId =
                string.IsNullOrWhiteSpace(discovered.ExternalDocumentId)
                    ? discovered.Url
                    : discovered.ExternalDocumentId;

            var existing = await documentRepository.GetByExternalIdAsync(
                source.BaseUrl,
                externalDocumentId,
                cancellationToken);

            if (existing is not null)
                continue;

            var document = KnowledgeDocument.Create(
                title: discovered.Title,
                source: source.BaseUrl,
                externalDocumentId: externalDocumentId,
                externalUrl: discovered.Url,
                publishedAt: discovered.PublishedAt,
                effectiveFrom: discovered.EffectiveFrom,
                effectiveTo: discovered.EffectiveTo);

            if (document.IsFailure)
                continue;

            await documentRepository.AddAsync(
                document.Value,
                cancellationToken);

            importedCount++;
        }


        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(importedCount);
    }
}
