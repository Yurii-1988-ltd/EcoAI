
using System.Text;
using System.Text.RegularExpressions;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Text;

internal sealed class TextNormalizer : ITextNormalizer
{
    public string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        text = text.Replace("\r\n", "\n")
                   .Replace('\r', '\n');

        // Удаляем управляющие символы, кроме переносов строк и табуляции.
        var builder = new StringBuilder(text.Length);

        foreach (var character in text)
        {
            if (!char.IsControl(character) || character is '\n' or '\t')
                builder.Append(character);
        }

        text = builder.ToString();

        // Убираем пробелы и табуляцию в конце строк.
        text = Regex.Replace(text, @"[ \t]+(?=\n)", string.Empty);

        // Убираем повторяющиеся пробелы внутри строк.
        text = Regex.Replace(text, @"[ \t]{2,}", " ");

        // Убираем пустые ячейки таблиц и лишние разделители.
        text = Regex.Replace(text, @"\s*\|\s*\|+\s*", " | ");
        text = Regex.Replace(text, @"^\s*\|\s*|\s*\|\s*$", string.Empty, RegexOptions.Multiline);

        // Убираем одиночные разделители в начале и конце строк.
        text = Regex.Replace(text, @"(?m)^[ \t]*\|[ \t]*$", string.Empty);

        // Сокращаем несколько пустых строк до двух.
        text = Regex.Replace(text, @"\n{3,}", "\n\n");

        return text.Trim();
    }
}
