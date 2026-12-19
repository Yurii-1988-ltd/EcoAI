
namespace EcoAI.Knowledge.Domain.Services.Classification;

public static class EnvironmentalDocumentClassifier
{
    private static readonly EnvironmentalKeyword[] Keywords =
    [
        // Екологічна безпека
        new("екологічн безпек", EnvironmentalCategory.EnvironmentalSafety),
        new("безпек довкіл", EnvironmentalCategory.EnvironmentalSafety),
        new("охорон навколишн природн середовищ", EnvironmentalCategory.EnvironmentalSafety),
        new("охорон довкіл", EnvironmentalCategory.EnvironmentalSafety),
        new("охорон природн середовищ", EnvironmentalCategory.EnvironmentalSafety),
        new("забруднен довкіл", EnvironmentalCategory.EnvironmentalSafety),

        // ОВД та еко-процедури
        new("оцінк вплив", EnvironmentalCategory.EnvironmentalAssessment),
        new("стратегічн екологічн", EnvironmentalCategory.EnvironmentalAssessment),
        new("овод", EnvironmentalCategory.EnvironmentalAssessment),
        new("екологічн експертиз", EnvironmentalCategory.EnvironmentalAssessment),
        new("екологічн аудит", EnvironmentalCategory.EnvironmentalAssessment),
        new("екологічн контрол", EnvironmentalCategory.EnvironmentalAssessment),
        new("екологічн моніторинг", EnvironmentalCategory.EnvironmentalAssessment),
        new("екологічн стандарт", EnvironmentalCategory.EnvironmentalAssessment),
        new("екологічн подат", EnvironmentalCategory.EnvironmentalAssessment),
        new("сео", EnvironmentalCategory.EnvironmentalAssessment, true),

        // Повітря та клімат
        new("атмосферн повітр", EnvironmentalCategory.AirAndClimate),
        new("забруднен повітр", EnvironmentalCategory.AirAndClimate),
        new("забруднююч речовин", EnvironmentalCategory.AirAndClimate),
        new("забруднювальн речовин", EnvironmentalCategory.AirAndClimate),
        new("забруднювач", EnvironmentalCategory.AirAndClimate),
        new("забруднювальн", EnvironmentalCategory.AirAndClimate, true),
        new("граничн допустим концентраці", EnvironmentalCategory.AirAndClimate),
        new("граничн допустим викид", EnvironmentalCategory.AirAndClimate),
        new("норматив якост атмосферн повітр", EnvironmentalCategory.AirAndClimate),
        new("норматив екологічн безпек атмосферн повітр", EnvironmentalCategory.AirAndClimate),
        new("викид забруднююч речовин", EnvironmentalCategory.AirAndClimate),
        new("пересувн джерел забруднен", EnvironmentalCategory.AirAndClimate),
        new("стаціонарн джерел забруднен", EnvironmentalCategory.AirAndClimate),
        new("охорон атмосферн повітр", EnvironmentalCategory.AirAndClimate),
        new("декарбонізац", EnvironmentalCategory.AirAndClimate),
        new("вуглецев", EnvironmentalCategory.AirAndClimate),
        new("енергоефективн", EnvironmentalCategory.AirAndClimate),
        new("відновлюван джерел", EnvironmentalCategory.AirAndClimate),
        new("зелен енерг", EnvironmentalCategory.AirAndClimate),
        new("кіотськ", EnvironmentalCategory.AirAndClimate),
        new("парников", EnvironmentalCategory.AirAndClimate),
        new("адаптаці змін", EnvironmentalCategory.AirAndClimate),

        // Водні ресурсиnew("водн ресурс", EnvironmentalCategory.WaterResources),
        new("водн об'єкт", EnvironmentalCategory.WaterResources),
        new("водн басейн", EnvironmentalCategory.WaterResources),
        new("водн господарств", EnvironmentalCategory.WaterResources),
        new("водн забруднен", EnvironmentalCategory.WaterResources),
        new("охорон вод", EnvironmentalCategory.WaterResources),
        new("раціональн використан вод", EnvironmentalCategory.WaterResources),
        new("якост вод", EnvironmentalCategory.WaterResources),
        new("акваторі", EnvironmentalCategory.WaterResources),
        new("басейн річ", EnvironmentalCategory.WaterResources),
        new("стічн вод", EnvironmentalCategory.WaterResources),
        new("очисн споруд", EnvironmentalCategory.WaterResources),
        new("санітарн захисн", EnvironmentalCategory.WaterResources),
        new("морськ середовищ", EnvironmentalCategory.WaterResources),
        new("чорн мор", EnvironmentalCategory.WaterResources),
        new("азовськ мор", EnvironmentalCategory.WaterResources),

        // Відходи та циркулярність
        new("поводжен відход", EnvironmentalCategory.WasteManagement),
        new("управлінн відход", EnvironmentalCategory.WasteManagement),
        new("відход", EnvironmentalCategory.WasteManagement),
        new("вторинн сировин", EnvironmentalCategory.WasteManagement),
        new("рециклінг", EnvironmentalCategory.WasteManagement),
        new("утилізац", EnvironmentalCategory.WasteManagement),
        new("сміттєзвалищ", EnvironmentalCategory.WasteManagement),
        new("полігон відход", EnvironmentalCategory.WasteManagement),
        new("небезпечн відход", EnvironmentalCategory.WasteManagement),
        new("розширен відповідальн виробник", EnvironmentalCategory.WasteManagement),

        // Землі, ґрунти та надра
        new("охорон земель", EnvironmentalCategory.LandAndSoil),
        new("охорон ґрунт", EnvironmentalCategory.LandAndSoil),
        new("забруднен ґрунт", EnvironmentalCategory.LandAndSoil),
        new("деградац земель", EnvironmentalCategory.LandAndSoil),
        new("деградац ґрунт", EnvironmentalCategory.LandAndSoil),
        new("рекультивац земель", EnvironmentalCategory.LandAndSoil),
        new("ерозі ґрунт", EnvironmentalCategory.LandAndSoil),
        new("родюч земель", EnvironmentalCategory.LandAndSoil),
        new("родюч ґрунт", EnvironmentalCategory.LandAndSoil),

        new("ґрунт", EnvironmentalCategory.LandAndSoil),
        new("грунт", EnvironmentalCategory.LandAndSoil),
        new("деградац", EnvironmentalCategory.LandAndSoil),
        new("рекультивац", EnvironmentalCategory.LandAndSoil),
        new("ерозі", EnvironmentalCategory.LandAndSoil),
        new("опустелюван", EnvironmentalCategory.LandAndSoil),
        new("родовищ", EnvironmentalCategory.LandAndSoil),
        new("корисн копалин", EnvironmentalCategory.LandAndSoil),
        new("надрокористуван", EnvironmentalCategory.LandAndSoil),

        // Флора, фауна та заповідна справа
        new("червон книг", EnvironmentalCategory.Biodiversity),
        new("смарагдов мереж", EnvironmentalCategory.Biodiversity),
        new("натура 2000", EnvironmentalCategory.Biodiversity),
        new("заповідник", EnvironmentalCategory.Biodiversity),
        new("національн природн", EnvironmentalCategory.Biodiversity),
        new("заказник", EnvironmentalCategory.Biodiversity),
        new("памятк природ", EnvironmentalCategory.Biodiversity),
        new("мисливськ господарств", EnvironmentalCategory.Biodiversity),
        new("рибн господарств", EnvironmentalCategory.Biodiversity),
        new("охорон ліс", EnvironmentalCategory.Biodiversity),
        new("захист ліс", EnvironmentalCategory.Biodiversity),
        new("відтворенн ліс", EnvironmentalCategory.Biodiversity),
        new("лісовідновлен", EnvironmentalCategory.Biodiversity),
        new("лісорозведен", EnvironmentalCategory.Biodiversity),
        new("лісов екосистем", EnvironmentalCategory.Biodiversity),
        new("біорізноманітт ліс", EnvironmentalCategory.Biodiversity),


        // Хімічна, радіаційна та техногенна безпека
        new("хімічн безпек", EnvironmentalCategory.ChemicalAndRadiationSafety),
        new("пестицид", EnvironmentalCategory.ChemicalAndRadiationSafety),
        new("агрохімікат", EnvironmentalCategory.ChemicalAndRadiationSafety),
        new("радіаційн", EnvironmentalCategory.ChemicalAndRadiationSafety),
        new("радіоактивн", EnvironmentalCategory.ChemicalAndRadiationSafety),
        new("чорнобил", EnvironmentalCategory.ChemicalAndRadiationSafety),
        new("ядерн безпек", EnvironmentalCategory.ChemicalAndRadiationSafety),
        new("азб", EnvironmentalCategory.ChemicalAndRadiationSafety, true),
        new("ртут", EnvironmentalCategory.ChemicalAndRadiationSafety),
        new("стійк органічн", EnvironmentalCategory.ChemicalAndRadiationSafety)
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
