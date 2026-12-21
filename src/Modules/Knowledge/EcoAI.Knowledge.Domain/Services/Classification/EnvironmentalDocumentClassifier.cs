
namespace EcoAI.Knowledge.Domain.Services.Classification;

public static class EnvironmentalDocumentClassifier
{
    private static readonly EnvironmentalKeyword[] Keywords =
    [
        // Якість атмосферного повітря
        new("атмосферн повітр", EnvironmentalCategory.AirQuality),
        new("якість атмосферного повітря", EnvironmentalCategory.AirQuality),
        new("норматив якост атмосферн повітр", EnvironmentalCategory.AirQuality),
        new("норматив екологічн безпек атмосферн повітр", EnvironmentalCategory.AirQuality),
        new("граничн допустим концентраці атмосферн повітр", EnvironmentalCategory.AirQuality),
        new("забруднен атмосферн повітр", EnvironmentalCategory.AirQuality),
        new("забруднююч речовин атмосферн повітр", EnvironmentalCategory.AirQuality),
        new("забруднювальн речовин атмосферн повітр", EnvironmentalCategory.AirQuality),
        new("моніторинг атмосферн повітр", EnvironmentalCategory.AirQuality),

        // Забруднення атмосферного повітря та викиди
        new("викид забруднююч речовин", EnvironmentalCategory.AirPollution),
        new("викид забруднювальн речовин", EnvironmentalCategory.AirPollution),
        new("граничн допустим викид", EnvironmentalCategory.AirPollution),
        new("стаціонарн джерел викид", EnvironmentalCategory.AirPollution),
        new("пересувн джерел викид", EnvironmentalCategory.AirPollution),
        new("інвентаризац викид", EnvironmentalCategory.AirPollution),
        new("обсяг викид забруднююч речовин", EnvironmentalCategory.AirPollution),
        new("дозвіл на викид", EnvironmentalCategory.AirPollution),
        new("очищенн газопилов викид", EnvironmentalCategory.AirPollution),

        // Охорона атмосферного повітря
        new("охорон атмосферн повітр", EnvironmentalCategory.AirProtection),
        new("захист атмосферн повітр", EnvironmentalCategory.AirProtection),
        new("забезпеченн якост атмосферн повітр", EnvironmentalCategory.AirProtection),
        new("регулюванн викид забруднююч речовин", EnvironmentalCategory.AirProtection),
        new("контрол викид забруднююч речовин", EnvironmentalCategory.AirProtection),
        new("охорон повітр від забруднен", EnvironmentalCategory.AirProtection),

        // Клімат та парникові гази
        new("парников газ", EnvironmentalCategory.Climate),
        new("викид парников газ", EnvironmentalCategory.Climate),
        new("скороченн викид парников газ", EnvironmentalCategory.Climate),
        new("декарбонізац", EnvironmentalCategory.Climate),
        new("змін клімат", EnvironmentalCategory.Climate),
        new("адаптаці до змін клімат", EnvironmentalCategory.Climate),
        new("кіотськ протокол", EnvironmentalCategory.Climate),
        new("торгівл квот викид", EnvironmentalCategory.Climate),
        new("систем торгівл викид", EnvironmentalCategory.Climate)
    ];

    public static EnvironmentalClassificationResult Classify(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return new EnvironmentalClassificationResult(false, [], []);
        }

        var normalizedTitle = Normalize(title);

        var titleWords = normalizedTitle.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries);

        var matchedKeywords = Keywords
            .Where(keyword => Matches(
                titleWords,
                Normalize(keyword.Value).Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries)))
            .ToArray();

        var categories = matchedKeywords
            .Select(x => x.Category)
            .Distinct()
            .ToArray();

        return new EnvironmentalClassificationResult(
            categories.Length > 0,
            categories,
            matchedKeywords.Select(x => x.Value).ToArray());
    }

    private static bool Matches(string[] titleWords, string[] keywordWords)
    {
        if (keywordWords.Length == 0 || titleWords.Length < keywordWords.Length)
            return false;

        for (var i = 0; i <= titleWords.Length - keywordWords.Length; i++)
        {
            var matches = true;

            for (var j = 0; j < keywordWords.Length; j++)
            {
                if (!titleWords[i + j].StartsWith(
                    keywordWords[j],
                    StringComparison.Ordinal))
                {
                    matches = false;
                    break;
                }
            }

            if (matches)
                return true;
        }

        return false;
    }

    private static string Normalize(string value)
    {
        return value
            .ToLowerInvariant()
            .Replace('ґ', 'г')
            .Replace('’', '\'')
            .Replace('ʼ', '\'')
            .Replace('`', '\'')
            .Trim();
    }
}
