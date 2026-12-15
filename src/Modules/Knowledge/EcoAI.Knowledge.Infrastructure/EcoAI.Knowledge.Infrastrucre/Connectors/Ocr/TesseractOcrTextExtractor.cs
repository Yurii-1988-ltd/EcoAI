
using TesseractOCR;
using TesseractOCR.Enums;
using TesseractOCR.Pdf.SkiaSharp;
using TesseractOCR.Pix;


namespace EcoAI.Knowledge.Infrastrucre.Connectors.Ocr;

internal sealed class TesseractOcrTextExtractor : IOcrTextExtractor
{
    public Task<string> ExtractAsync(
        byte[] content,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        cancellationToken.ThrowIfCancellationRequested();

        var dataPath = Path.Combine(
            AppContext.BaseDirectory,
            "tessdata");

        using var engine = new Engine(
            dataPath,
            "ukr+rus",
            EngineMode.LstmOnly);

        var pages = engine.ProcessPdf(content, dpi: 300);

        cancellationToken.ThrowIfCancellationRequested();

        var text = string.Join(
            Environment.NewLine,
            pages.Where(x => !string.IsNullOrWhiteSpace(x)));

        return Task.FromResult(text.Trim());
    }
}