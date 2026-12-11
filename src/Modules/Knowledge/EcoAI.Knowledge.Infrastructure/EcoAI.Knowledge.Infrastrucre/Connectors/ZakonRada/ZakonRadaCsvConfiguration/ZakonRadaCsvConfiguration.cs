namespace EcoAI.Knowledge.Infrastructure.Connectors.ZakonRada;

using CsvHelper.Configuration;
using System.Globalization;



internal static class ZakonRadaCsvConfiguration
{
    public static CsvConfiguration Create()
    {
        return new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = "\t",
            HasHeaderRecord = false
        };
    }
}