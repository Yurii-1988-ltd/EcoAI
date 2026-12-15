
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.ImportZakonRadaCatalog;

internal sealed class ImportZakonRadaCatalogCommandHandler(
    IZakonRadaCatalogService catalogService,
    IKnowledgeDocumentRepository documentRepository,
    IKnowledgeUnitOfWork unitOfWork)
    : ICommandHandler<ImportZakonRadaCatalogCommand, int>
{
    private const int BatchSize = 500;
    private const string Source = "zakon.rada.gov.ua";
    private const string DocumentBaseUrl = "https://zakon.rada.gov.ua/laws/show/";

    public async Task<Result<int>> Handle(
        ImportZakonRadaCatalogCommand request,
        CancellationToken cancellationToken)
    {
        var batch = new List<ZakonRadaDocumentRecord>(BatchSize);
        var totalCount = 0;

        await foreach (var document in catalogService.GetDocumentsAsync(cancellationToken))
        {
            batch.Add(document);

            if (batch.Count < BatchSize)
                continue;

            var result = await ProcessBatchAsync(batch, cancellationToken);

            if (result.IsFailure)
                return result.Error;

            totalCount += result.Value;
            batch.Clear();
        }

        if (batch.Count > 0)
        {
            var result = await ProcessBatchAsync(batch, cancellationToken);

            if (result.IsFailure)
                return result.Error;

            totalCount += result.Value;
        }

        return Result<int>.Success(totalCount);
    }

    private async Task<Result<int>> ProcessBatchAsync(
        List<ZakonRadaDocumentRecord> batch,
        CancellationToken cancellationToken)
    {
        var externalIds = batch
            .Select(x => x.DocumentId.ToString())
            .Distinct()
            .ToList();

        var existingDocuments =
            await documentRepository.GetByExternalIdsAsync(
                Source,
                externalIds,
                cancellationToken);

        var existingById = existingDocuments
            .Where(x => !string.IsNullOrWhiteSpace(x.ExternalDocumentId))
            .ToDictionary(x => x.ExternalDocumentId!);

        var processedIds = new HashSet<int>();
        var count = 0;

        foreach (var record in batch)
        {
            if (!processedIds.Add(record.DocumentId))
                continue;

            var externalId = record.DocumentId.ToString();
           

            var externalUrl = string.IsNullOrWhiteSpace(record.RegistrationNumber)
                ? null
                : $"{DocumentBaseUrl}{Uri.EscapeDataString(record.RegistrationNumber)}";

            if (existingById.TryGetValue(externalId, out var existing))
            {
               
                if (existing.Title != record.Title ||
                    existing.ExternalUrl != externalUrl)
                {
                    var updateResult = existing.UpdateCatalogMetadata(
                        record.Title,
                        externalId,
                        externalUrl);

                    if (updateResult.IsFailure)
                        return updateResult.Error;

                    documentRepository.Update(existing);
                }
            }
            else
            {
                var createResult = KnowledgeDocument.Create(
                    record.Title,
                    Source,
                    externalDocumentId: externalId,
                    externalUrl: externalUrl);

                if (createResult.IsFailure)
                    return createResult.Error;

                await documentRepository.AddAsync(
                    createResult.Value,
                    cancellationToken);
            }

            count++;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(count);
    }
}
