
namespace EcoAI.Knowledge.Infrastrucre.Extraction.Constants.EurLex;

/// <summary>
/// Contains source text constants and metadata for ultrafine particle
/// requirements under Directive (EU) 2024/2881.
/// </summary>
internal static class EurLexUltrafineParticleConstants
{
    public const string SourceDocument = "Directive (EU) 2024/2881";

    public const string Pollutant = "Ultrafine particles (UFP)";

    public const string AnnexIII = "Annex III";
    public const string AnnexVII = "Annex VII";

    public const string SectionD = "D";
    public const string Section4 = "4";

    // Annex III, Section D

    public const string MinimumSamplingPointsLocation =
        "Locations where high concentrations of ultrafine particles are likely to occur";

    public const string MinimumOneSamplingPointLocation =
        "At least one fixed sampling point for Member States with a population below 5 million";

    public const string MonitoringSupersiteLocation =
        "Urban background or rural background monitoring supersites";

    public const string MonitoringSupersiteExclusion =
        "For Member States with more than 2 million inhabitants, " +
        "monitoring supersites established in accordance with Article 10 " +
        "shall not be counted towards the minimum number of UFP sampling points";

    // Annex VII, Section 4, Point A

    public const string MonitoringObjectiveLocation =
        "Locations where high concentrations of ultrafine particles are likely to occur, " +
        "including areas influenced by airports, ports, roads, industrial sites and domestic heating";

    public const string MonitoringObjectiveMeasurement =
        "Monitoring shall provide adequate information on UFP concentrations " +
        "at locations where high concentrations are likely to occur. " +
        "The information shall be suitable for assessing enhanced UFP levels " +
        "resulting from sources such as air transport, water transport, road transport, " +
        "industrial sites and domestic heating.";

    public const string MonitoringObjectiveSiting =
        "Monitoring locations shall provide information about elevated UFP concentrations " +
        "associated with the relevant emission sources.";

    // Annex VII, Section 4, Point B

    public const string SubstanceSpecificationLocation =
        "Locations selected for ultrafine particle monitoring";

    public const string SubstanceSpecificationMeasurement =
        "The substance to be measured is ultrafine particles (UFP).";

    public const string SubstanceSpecificationSiting =
        "The requirements of this point concern UFP monitoring.";

    // Annex VII, Section 4, Point C

    public const string DownwindSitingLocation =
        "Locations where high UFP concentrations are likely to occur";

    public const string DownwindSitingMeasurement =
        "Measurements shall provide information on UFP concentrations " +
        "influenced by the relevant emission sources.";

    public const string DownwindSitingCondition =
        "Sampling points shall be located where high UFP concentrations are likely to occur " +
        "and downwind of the main sources, within the relevant predominant wind direction, " +
        "in accordance with Annexes IV and V.";

    // Default conditions

    public const string DefaultMeasurementCondition =
        "Ultrafine particles (UFP) shall be measured at selected locations " +
        "in addition to other air pollutants.";

    public const string DefaultSitingCondition =
        "Sampling points shall be sited in accordance with Annex VII, Section 4.";
}
