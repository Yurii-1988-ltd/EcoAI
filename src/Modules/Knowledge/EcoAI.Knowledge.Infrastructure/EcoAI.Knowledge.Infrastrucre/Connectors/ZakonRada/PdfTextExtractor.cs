
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada;

internal sealed class PdfTextExtractor : IPdfTextExtractor
{
    public string Extract(byte[] content)
    {
        using var document = PdfDocument.Open(content);

        var text = new StringBuilder();

        foreach (var page in document.GetPages())
        {
            var pageText = ContentOrderTextExtractor.GetText(page);

            if (string.IsNullOrWhiteSpace(pageText))
                continue;

            text.AppendLine(pageText);
        }

        return text.ToString().Trim();
    }
}
