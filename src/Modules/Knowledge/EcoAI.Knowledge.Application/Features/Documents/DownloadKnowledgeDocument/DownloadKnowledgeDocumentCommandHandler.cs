
using System.Text;
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Documents.DownloadKnowledgeDocument;

internal sealed class DownloadKnowledgeDocumentCommandHandler(
    IKnowledgeDocumentRepository documentRepository,
    IKnowledgeDocumentDownloader documentDownloader,
    IPdfTextExtractor pdfTextExtractor,
    IOcrTextExtractor ocrTextExtractor,
    IHtmlTextExtractor htmlTextExtractor,
    ITextNormalizer textNormalizer,
    IKnowledgeUnitOfWork unitOfWork)
    : ICommandHandler<DownloadKnowledgeDocumentCommand>
{
    public async Task<Result> Handle(
        DownloadKnowledgeDocumentCommand request,
        CancellationToken cancellationToken)
    {
        var document = await documentRepository.GetByIdAsync(
            request.DocumentId,
            cancellationToken);

        if (document is null)
            return Error.NotFound(
                "Knowledge.DocumentNotFound",
                "Knowledge document was not found.");

        if (string.IsNullOrWhiteSpace(document.ExternalUrl))
            return Error.Validation(
                "Knowledge.DocumentUrlMissing",
                "Knowledge document does not have an external URL.");

        var downloadUrl = NormalizeDownloadUrl(document.ExternalUrl);

        var downloaded = await documentDownloader.DownloadAsync(
            downloadUrl,
            cancellationToken);

        var extractedText = await ExtractTextAsync(
            downloaded,
            cancellationToken);

        extractedText = textNormalizer.Normalize(extractedText);

        if (string.IsNullOrWhiteSpace(extractedText))
            return Error.Validation(
                "Knowledge.DocumentTextExtractionFailed",
                "Could not extract text from the document.");

        var updateResult = document.UpdateContent(extractedText);

        if (updateResult.IsFailure)
            return updateResult.Error;

        documentRepository.Update(document);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task<string> ExtractTextAsync(
        DownloadedKnowledgeDocument downloaded,
        CancellationToken cancellationToken)
    {
        if (IsPdf(downloaded.ContentType, downloaded.Content))
        {
            var text = pdfTextExtractor.Extract(downloaded.Content);

            if (string.IsNullOrWhiteSpace(text) || text.Length < 100)
            {
                text = await ocrTextExtractor.ExtractAsync(
                    downloaded.Content,
                    cancellationToken);
            }

            return text;
        }

        if (IsHtml(downloaded.ContentType) ||
            IsRdfXml(downloaded.ContentType))
        {
            var html = Encoding.UTF8.GetString(downloaded.Content);

            return htmlTextExtractor.Extract(html);
        }

        throw new NotSupportedException(
            $"Unsupported document format: {downloaded.ContentType ?? "unknown"}.");
    }

    private static bool IsPdf(string? contentType, byte[] content)
    {
        return contentType?.StartsWith(
                   "application/pdf",
                   StringComparison.OrdinalIgnoreCase) == true
               || (content.Length >= 5 &&
                   content.AsSpan(0, 5).SequenceEqual("%PDF-"u8));
    }

    private static bool IsHtml(string? contentType)
    {
        return contentType?.Contains(
                   "text/html",
                   StringComparison.OrdinalIgnoreCase) == true
               || contentType?.Contains(
                   "application/xhtml+xml",
                   StringComparison.OrdinalIgnoreCase) == true;
    }

    private static bool IsRdfXml(string? contentType)
    {
        return contentType?.Contains(
            "application/rdf+xml",
            StringComparison.OrdinalIgnoreCase) == true;
    }
    private static string NormalizeDownloadUrl(string externalUrl)
    {
        if (!Uri.TryCreate(
                externalUrl,
                UriKind.Absolute,
                out var uri))
        {
            return externalUrl;
        }

        if (!uri.Host.Equals(
                "zakon.rada.gov.ua",
                StringComparison.OrdinalIgnoreCase))
        {
            return externalUrl;
        }

        if (uri.AbsolutePath.EndsWith(
                "/print",
                StringComparison.OrdinalIgnoreCase))
        {
            return externalUrl;
        }

        var builder = new UriBuilder(uri)
        {
            Path = uri.AbsolutePath.TrimEnd('/') + "/print"
        };

        return builder.Uri.ToString();
    }
}
