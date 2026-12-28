using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Entities;

/// <summary>
/// Represents sampling point requirements for ultrafine particles (UFP)
/// extracted from Annex III, Section D and Annex VII, Section 4.
/// </summary>
public sealed class UltrafineParticleSamplingPointRequirement : Entity
{
    /// <summary>
    /// Gets the identifier of the source knowledge document.
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Gets the type of the sampling point requirement.
    /// </summary>
    public string RequirementType { get; private set; } = null!;

    /// <summary>
    /// Gets the pollutant covered by the requirement.
    /// </summary>
    public string Pollutant { get; private set; } = null!;

    /// <summary>
    /// Gets the minimum number of sampling points.
    /// </summary>
    public int MinimumSamplingPoints { get; private set; }

    /// <summary>
    /// Gets the population represented by each sampling point.
    /// </summary>
    public int PopulationPerSamplingPoint { get; private set; }

    /// <summary>
    /// Gets the minimum population threshold for applying the requirement.
    /// </summary>
    public int MinimumPopulationThreshold { get; private set; }

    /// <summary>
    /// Gets whether the sampling point can coincide with a particulate matter
    /// or nitrogen dioxide sampling point.
    /// </summary>
    public bool CanCoincideWithParticulateMatterOrNitrogenDioxide { get; private set; }

    /// <summary>
    /// Gets the location condition for the sampling point.
    /// </summary>
    public string LocationCondition { get; private set; } = null!;

    /// <summary>
    /// Gets the optional exclusion condition.
    /// </summary>
    public string? ExclusionCondition { get; private set; }

    /// <summary>
    /// Gets the measurement condition.
    /// </summary>
    public string MeasurementCondition { get; private set; } = null!;

    /// <summary>
    /// Gets the siting condition.
    /// </summary>
    public string SitingCondition { get; private set; } = null!;

    /// <summary>
    /// Gets the source document title.
    /// </summary>
    public string SourceDocument { get; private set; } = null!;

    /// <summary>
    /// Gets the annex containing the requirement.
    /// </summary>
    public string Annex { get; private set; } = null!;

    /// <summary>
    /// Gets the section containing the requirement.
    /// </summary>
    public string Section { get; private set; } = null!;

    /// <summary>
    /// Gets the optional point reference within the section.
    /// </summary>
    public string? Point { get; private set; }

    /// <summary>
    /// Gets the UTC date and time when the requirement was extracted.
    /// </summary>
    public DateTime ExtractedAtUtc { get; private set; }

    /// <summary>
    /// Gets the version of the extraction logic.
    /// </summary>
    public string ExtractionVersion { get; private set; } = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="UltrafineParticleSamplingPointRequirement"/> class.
    /// </summary>
    private UltrafineParticleSamplingPointRequirement()
    {
    }

    /// <summary>
    /// Creates a new ultrafine particle sampling point requirement.
    /// </summary>
    /// <param name="documentId">The source knowledge document identifier.</param>
    /// <param name="requirementType">The type of the requirement.</param>
    /// <param name="pollutant">The pollutant covered by the requirement.</param>
    /// <param name="minimumSamplingPoints">The minimum number of sampling points.</param>
    /// <param name="populationPerSamplingPoint">The population represented by each sampling point.</param>
    /// <param name="minimumPopulationThreshold">The minimum population threshold.</param>
    /// <param name="canCoincideWithParticulateMatterOrNitrogenDioxide">
    /// Whether the sampling point can coincide with a particulate matter or nitrogen dioxide sampling point.
    /// </param>
    /// <param name="locationCondition">The location condition.</param>
    /// <param name="exclusionCondition">The optional exclusion condition.</param>
    /// <param name="measurementCondition">The measurement condition.</param>
    /// <param name="sitingCondition">The siting condition.</param>
    /// <param name="sourceDocument">The source document title.</param>
    /// <param name="annex">The annex containing the requirement.</param>
    /// <param name="section">The section containing the requirement.</param>
    /// <param name="point">The optional point reference.</param>
    /// <param name="extractionVersion">The extraction logic version.</param>
    /// <returns>A new <see cref="UltrafineParticleSamplingPointRequirement"/> instance.</returns>
    /// <summary>
    /// Creates a new ultrafine particle sampling point requirement.
    /// </summary>
    /// <param name="documentId">The source knowledge document identifier.</param>
    /// <param name="requirementType">The type of the requirement.</param>
    /// <param name="pollutant">The pollutant covered by the requirement.</param>
    /// <param name="minimumSamplingPoints">The minimum number of sampling points.</param>
    /// <param name="populationPerSamplingPoint">The population represented by each sampling point.</param>
    /// <param name="minimumPopulationThreshold">The minimum population threshold.</param>
    /// <param name="canCoincideWithParticulateMatterOrNitrogenDioxide">
    /// Whether the sampling point can coincide with a particulate matter or nitrogen dioxide sampling point.
    /// </param>
    /// <param name="locationCondition">The location condition.</param>
    /// <param name="exclusionCondition">The optional exclusion condition.</param>
    /// <param name="measurementCondition">The measurement condition.</param>
    /// <param name="sitingCondition">The siting condition.</param>
    /// <param name="sourceDocument">The source document title.</param>
    /// <param name="annex">The annex containing the requirement.</param>
    /// <param name="section">The section containing the requirement.</param>
    /// <param name="point">The optional point reference.</param>
    /// <param name="extractionVersion">The extraction logic version.</param>
    /// <returns>A result containing the new instance or an error.</returns>
    public static Result<UltrafineParticleSamplingPointRequirement> Create(
        Guid documentId,
        string requirementType,
        string pollutant,
        int minimumSamplingPoints,
        int populationPerSamplingPoint,
        int minimumPopulationThreshold,
        bool canCoincideWithParticulateMatterOrNitrogenDioxide,
        string locationCondition,
        string? exclusionCondition,
        string measurementCondition,
        string sitingCondition,
        string sourceDocument,
        string annex,
        string section,
        string? point,
        string extractionVersion)
    {
        if (documentId == Guid.Empty)
        {
            return Result.Failure<UltrafineParticleSamplingPointRequirement>(
                Error.EmptyGuid());
        }

        return Result.Success(new UltrafineParticleSamplingPointRequirement
        {
            DocumentId = documentId,
            RequirementType = requirementType,
            Pollutant = pollutant,
            MinimumSamplingPoints = minimumSamplingPoints,
            PopulationPerSamplingPoint = populationPerSamplingPoint,
            MinimumPopulationThreshold = minimumPopulationThreshold,
            CanCoincideWithParticulateMatterOrNitrogenDioxide =
                canCoincideWithParticulateMatterOrNitrogenDioxide,
            LocationCondition = locationCondition,
            ExclusionCondition = exclusionCondition,
            MeasurementCondition = measurementCondition,
            SitingCondition = sitingCondition,
            SourceDocument = sourceDocument,
            Annex = annex,
            Section = section,
            Point = point,
            ExtractedAtUtc = DateTime.UtcNow,
            ExtractionVersion = extractionVersion
        });
    }
}