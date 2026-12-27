
namespace EcoAI.Knowledge.Infrastrucre.Extraction.Constants.EurLex;

/// <summary>
/// Contains source text constants for Annex III
/// of Directive (EU) 2024/2881.
/// </summary>
internal static class EurLexAnnexIIIConstants
{
    public const string SourceDocument = "Directive (EU) 2024/2881";
    public const string Annex = "Annex III";

    public const string SectionC = "C";

    public const string SectionCHeading =
        "C. Minimum number of sampling points for fixed measurements to assess compliance with critical levels for SO2 and NOx, and with long-term objectives for ozone";

    public const string SectionDHeading =
        "D. Minimum number of sampling points for fixed measurements of ultrafine particles";

    public const string PointC1Heading =
        "1. Critical levels for the protection of vegetation and natural ecosystems";

    public const string PointC2Heading =
        "2. Long-term objective for the protection of human health and vegetation for ozone";

    public const string CriticalLevelCondition =
        "If maximum concentrations exceed the critical levels";

    public const string CriticalLevelArea =
        "one sampling point every 20 000 km2";

    public const string AssessmentThresholdCondition =
        "If maximum concentrations exceed the assessment threshold";

    public const string AssessmentThresholdArea =
        "one sampling point every 40 000 km2";

    public const string IslandZoneCondition =
        "In island zones, the number of sampling points for fixed measurement shall be calculated taking into account the likely distribution patterns of ambient air pollution and the potential exposure of vegetation.";

    public const string IslandZoneConditionMarker =
        "In island zones, the number of sampling points for fixed measurement shall be calculated";

    public const string OzoneRuralBackgroundCondition =
        "For rural background measurement, Member States shall ensure at least one sampling point per 50 000 km2 as an average density over all zones per country";

    public const string OzoneComplexTerrainCondition =
        "For complex terrain, one sampling point per 25 000 km2 is recommended";

    // The following constants are used for parsing the Annex III, Section B requirements.


    public const string SectionB = "B";

    public const string SectionBHeading =
        "B. Minimum number of sampling points for fixed measurement to assess compliance with the PM2,5 and NO2 average exposure reduction obligations";

    public const string SectionCStartMarker =
        "C. Minimum number of sampling points";

    public const string AverageExposureTerritorialUnitRequirement =
        "at least one sampling point per average exposure territorial unit";

    public const string AverageExposureMillionInhabitantsRequirement =
        "at least one sampling point per million inhabitants";

    public const string AverageExposureCoincidenceCondition =
        "Those sampling points may coincide with sampling points under Point A";

    public const string AverageExposureUrbanAreaCondition =
        "calculated over urban areas in excess of 100 000 inhabitants";

    // The following constants are used for parsing the Annex III, Section A requirements.


    public const string SectionA = "A";

    public const string SamplingPointMinimumLocationsMarker =
        "For each zone, the minimum number of sampling points";

    public const string SamplingPointTrafficEmissionsMarker =
        "sampling point focused on measuring contribution from transport emissions";

    public const string SamplingPointSingleLocationMarker =
        "where there is only one sampling point required";

    public const string SamplingPointHotspotRatioMarker =
        "shall not differ by more than a factor of 2";

    public const string SamplingPointBackgroundRequirementsMarker =
        "The number of PM2,5 and nitrogen dioxide sampling points";

    public const string SamplingPointPointSourceMarker =
        "For the assessment of pollution in the vicinity of point sources";

    // The following constants are used for parsing the Annex III, Section D requirements.



}
