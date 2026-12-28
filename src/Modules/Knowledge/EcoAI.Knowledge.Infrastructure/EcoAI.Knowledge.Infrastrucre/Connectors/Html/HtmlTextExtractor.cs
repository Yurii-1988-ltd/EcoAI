
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using HtmlAgilityPack;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Html;

/// <summary>
/// Extracts structured text from HTML documents.
/// </summary>
internal sealed class HtmlTextExtractor : IHtmlTextExtractor
{
    private static readonly HashSet<string> BlockElements =
    [
        "address", "article", "blockquote", "caption", "div", "dl",
        "dt", "dd", "fieldset", "figcaption", "figure",
        "footer", "form", "h1", "h2", "h3", "h4",
        "h5", "h6", "header", "hr", "li", "main",
        "ol", "p", "pre", "section", "table",
        "tbody", "thead", "tfoot", "tr", "ul"
    ];

    private static readonly HashSet<string> IgnoredElements =
    [
        "script", "style", "noscript", "nav",
        "aside", "button", "svg", "iframe"
    ];

    private static readonly HashSet<string> StructuralClasses =
    [
        "oj-ti-art", "oj-sti-art", "oj-doc-ti"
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

        if (node.NodeType != HtmlNodeType.Element &&
            node.NodeType != HtmlNodeType.Document)
        {
            return;
        }

        var isBlock = IsBlockElement(node);

        if (isBlock && builder.Length > 0)
            AppendNewLine(builder);

        foreach (var child in node.ChildNodes)
        {
            if (ShouldIgnoreNode(child))
                continue;

            if (child.Name.Equals("br", StringComparison.OrdinalIgnoreCase))
            {
                AppendNewLine(builder);
                continue;
            }

            if (child.Name.Equals("td", StringComparison.OrdinalIgnoreCase) ||
                child.Name.Equals("th", StringComparison.OrdinalIgnoreCase))
            {
                ExtractNodeText(child, builder);
                builder.Append(" | ");
                continue;
            }

            ExtractNodeText(child, builder);
        }

        if (isBlock)
            AppendNewLine(builder);
    }

    private static bool IsBlockElement(HtmlNode node)
    {
        if (node.NodeType != HtmlNodeType.Element)
            return false;

        if (BlockElements.Contains(node.Name))
            return true;

        return HasClass(node, StructuralClasses);
    }

    private static bool ShouldIgnoreNode(HtmlNode node)
    {
        if (node.NodeType != HtmlNodeType.Element)
            return false;

        if (IgnoredElements.Contains(node.Name))
            return true;

        if (string.Equals(node.GetAttributeValue("role", string.Empty), "doc-footnote", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(node.GetAttributeValue("role", string.Empty), "doc-endnotes", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        var classes = node.GetAttributeValue("class", string.Empty)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        return classes.Any(className =>
            className.Contains("footnote", StringComparison.OrdinalIgnoreCase) ||
            className.Equals("oj-note", StringComparison.OrdinalIgnoreCase) ||
            className.Equals("oj-notes", StringComparison.OrdinalIgnoreCase));
    }

    private static bool HasClass(HtmlNode node, HashSet<string> classNames)
    {
        var classes = node.GetAttributeValue("class", string.Empty)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

        return classes.Any(classNames.Contains);
    }

    private static void AppendNewLine(StringBuilder builder)
    {
        if (builder.Length == 0)
            return;

        if (builder[^1] != '\n')
            builder.AppendLine();
    }

    private static string Normalize(string text)
    {
        text = text.Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Replace('\u00A0', ' ');

        text = Regex.Replace(text, @"[ \t]+", " ");
        text = Regex.Replace(text, @" *\| *", " | ");
        text = Regex.Replace(text, @" *\n *", "\n");
        text = Regex.Replace(text, @"\n{3,}", "\n\n");

        return text.Trim();
    }
}
