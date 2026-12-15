
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.DownloadZakonRadaDocument;

internal sealed class DownloadZakonRadaDocumentCommandHandler(
    IZakonRadaDocumentDownloader documentDownloader,
    IPdfTextExtractor pdfTextExtractor,
    IOcrTextExtractor ocrTextExtractor)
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

        var diagnostic =
            $"ContentType: {result.ContentType}{Environment.NewLine}" +
            $"FinalUrl: {result.FinalUrl}{Environment.NewLine}" +
            $"File size: {result.Content.Length} bytes{Environment.NewLine}" +
            $"Extraction method: {extractionMethod}{Environment.NewLine}" +
            $"Extracted text length: {extractedText.Length} characters{Environment.NewLine}" +
            $"Text preview:{Environment.NewLine}" +
            extractedText[..Math.Min(extractedText.Length, 2000)];

        return Result<string>.Success(diagnostic);
    }
}
