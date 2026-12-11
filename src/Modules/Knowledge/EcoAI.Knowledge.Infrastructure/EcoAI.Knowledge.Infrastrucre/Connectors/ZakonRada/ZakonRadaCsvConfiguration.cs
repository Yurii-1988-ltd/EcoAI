

using CsvHelper.Configuration;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada;

internal static class ZakonRadaCsvConfiguration
{
    public static CsvConfiguration Create()
    {
        return new CsvConfiguration(
            System.Globalization.CultureInfo.InvariantCulture)
        {
            Delimiter = "\t",
            HasHeaderRecord = false,
            MissingFieldFound = null,
            BadDataFound = null
        };
    }
}
