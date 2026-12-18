using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.DownloadZakonRadaDocument;

internal sealed class DownloadZakonRadaDocumentCommandHandler(
    IZakonRadaDocumentDownloader documentDownloader,
    IPdfTextExtractor pdfTextExtractor,
    IOcrTextExtractor ocrTextExtractor,
    ITextNormalizer textNormalizer,
    IKnowledgeDocumentRepository repository,
    IKnowledgeUnitOfWork unitOfWork)
    : ICommandHandler<DownloadZakonRadaDocumentCommand, string>
{
    public async Task<Result<string>> Handle(
        DownloadZakonRadaDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var result = await documentDownloader.DownloadAsync(
            request.Url,
            cancellationToken);

        var extractedText = pdfTextExtractor.Extract(result.Content);
        var extractionMethod = "PdfPig";

        if (string.IsNullOrWhiteSpace(extractedText) ||
            extractedText.Length < 100)
        {
            extractedText = await ocrTextExtractor.ExtractAsync(
                result.Content,
                cancellationToken);

            extractionMethod = "Tesseract OCR";
        }

        extractedText = textNormalizer.Normalize(extractedText);

        if (string.IsNullOrWhiteSpace(extractedText))
        {
            return Error.Failure(
                "KnowledgeDocument.EmptyContent",
                "Не удалось извлечь текст из документа.");
        }

        var document = await repository.GetByExternalIdAsync(
            request.Source,
            request.ExternalDocumentId,
            cancellationToken);

        if (document is null)
        {
            return Error.NotFound(
                "KnowledgeDocument.NotFound",
                $"Документ {request.ExternalDocumentId} не найден.");
        }

        var updateResult = document.UpdateContent(extractedText);

        if (updateResult.IsFailure)
            return updateResult.Error;

        repository.Update(document);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(
            $"Документ сохранён. Метод извлечения: {extractionMethod}. " +
            $"Размер текста: {extractedText.Length} символов.");
    }
}