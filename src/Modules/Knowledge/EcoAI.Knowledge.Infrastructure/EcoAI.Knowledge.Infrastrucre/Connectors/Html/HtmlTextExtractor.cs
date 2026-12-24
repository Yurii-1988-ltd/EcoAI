
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using HtmlAgilityPack;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Html;

internal sealed class HtmlTextExtractor : IHtmlTextExtractor
{
    private static readonly string[] BlockElements =
    [
        "p", "div", "section", "article",
        "main", "h1", "h2", "h3", "h4", "h5", "h6",
        "li", "tr", "table", "br"
    ];

    public string Extract(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        var document = new HtmlDocument();
        document.LoadHtml(html);

        RemoveUnnecessaryNodes(document);

        var contentNode = FindContentNode(document);

        if (contentNode is null)
            return string.Empty;

        var builder = new StringBuilder();

        ExtractNodeText(contentNode, builder);

        return Normalize(builder.ToString());
    }

    private static void RemoveUnnecessaryNodes(HtmlDocument document)
    {
        var nodes = document.DocumentNode.SelectNodes(
            "//script|//style|//noscript|//nav|//footer|" +
            "//header|//aside|//form|//button|//svg|//iframe");

        if (nodes is null)
            return;

        foreach (var node in nodes)
            node.Remove();
    }

    private static HtmlNode? FindContentNode(HtmlDocument document)
    {
        return document.DocumentNode.SelectSingleNode(
                   "//*[@id='document1']") ??
               document.DocumentNode.SelectSingleNode(
                   "//*[contains(@class, 'eli-main-title')]/ancestor::main[1]") ??
               document.DocumentNode.SelectSingleNode("//main") ??
               document.DocumentNode.SelectSingleNode("//article") ??
               document.DocumentNode;
    }

    private static void ExtractNodeText(
        HtmlNode node,
        StringBuilder builder)
    {
        if (node.NodeType == HtmlNodeType.Text)
        {
            builder.Append(WebUtility.HtmlDecode(node.InnerText));
            return;
        }

        foreach (var child in node.ChildNodes)
        {
            ExtractNodeText(child, builder);

            if (child.NodeType != HtmlNodeType.Element)
                continue;

            if (child.Name.Equals("td", StringComparison.OrdinalIgnoreCase) ||
                child.Name.Equals("th", StringComparison.OrdinalIgnoreCase))
            {
                builder.Append(" | ");
            }
            else if (BlockElements.Contains(
                         child.Name,
                         StringComparer.OrdinalIgnoreCase))
            {
                builder.AppendLine();
            }
        }
    }

    private static string Normalize(string text)
    {
        text = text.Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Replace('\u00A0', ' ');

        // Нормализуем пробелы.
        text = Regex.Replace(text, @"[ \t]+", " ");

        // Сохраняем разделители ячеек таблиц.
        text = Regex.Replace(text, @" *\| *", " | ");

        // Убираем пробелы вокруг переносов строк.
        text = Regex.Replace(text, @" *\n *", "\n");

        // Сокращаем несколько пустых строк.
        text = Regex.Replace(text, @"\n{3,}", "\n\n");

        return text.Trim();
    }
}
