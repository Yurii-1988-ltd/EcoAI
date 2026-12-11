using CsvHelper.Configuration;


namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada.Models;

internal sealed class ZakonRadaCsvMap : ClassMap<ZakonRadaCsvRow>
{
    public ZakonRadaCsvMap()
    {
        Map(x => x.Dokid).Index(0);
        Map(x => x.Nreg).Index(1);
        Map(x => x.Nazva).Index(2);
    }
}