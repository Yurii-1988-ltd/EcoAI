
using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Entities;

/// <summary>
/// Represents a sampling point requirement for assessing
/// average exposure reduction obligations.
/// </summary>
public sealed class AverageExposureSamplingPointRequirement : Entity
{
    /// <summary>
    /// Initializes a new instance of the
    /// <see cref="AverageExposureSamplingPointRequirement"/> class.
    /// Required by Entity Framework Core.
    /// </summary>
    private AverageExposureSamplingPointRequirement()
    {
    }

    /// <summary>
    /// Gets the identifier of the source knowledge document.
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Gets the pollutant to which the requirement applies.
    /// </summary>
    public string Pollutant { get; private set; } = null!;

    /// <summary>
    /// Gets the type of average exposure sampling point requirement.
    /// </summary>
    public string RequirementType { get; private set; } = null!;

    /// <summary>
    /// Gets the minimum required number of sampling points.
    /// </summary>
    public int MinimumSamplingPoints { get; private set; }

    /// <summary>
    /// Gets the population unit used to determine the sampling point requirement, if specified.
    /// </summary>
    public string? PopulationUnit { get; private set; }

    /// <summary>
    /// Gets the condition under which the requirement applies, if specified.
    /// </summary>
    public string? ApplicabilityCondition { get; private set; }

    /// <summary>
    /// Gets a value indicating whether sampling points may coincide with those specified in Section A.
    /// </summary>
    public bool CanCoincideWithSectionA { get; private set; }

    /// <summary>
    /// Gets the title or identifier of the source regulatory document.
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
    /// Gets the point within the section containing the requirement.
    /// </summary>
    public string Point { get; private set; } = null!;

    /// <summary>
    /// Gets the UTC date and time when the requirement was extracted.
    /// </summary>
    public DateTime ExtractedAtUtc { get; private set; }

    /// <summary>
    /// Gets the version of the extraction logic used to produce this record.
    /// </summary>
    public string ExtractionVersion { get; private set; } = null!;

    /// <summary>
    /// Creates a new average exposure sampling point requirement.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="pollutant">The pollutant to which the requirement applies.</param>
    /// <param name="requirementType">The type of requirement.</param>
    /// <param name="minimumSamplingPoints">The minimum required number of sampling points.</param>
    /// <param name="populationUnit">The population unit, if specified.</param>
    /// <param name="applicabilityCondition">The condition under which the requirement applies, if specified.</param>
    /// <param name="canCoincideWithSectionA">Indicates whether sampling points may coincide with Section A points.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the requirement.</param>
    /// <param name="section">The section containing the requirement.</param>
    /// <param name="point">The point containing the requirement.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the requirement was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A new instance of <see cref="AverageExposureSamplingPointRequirement"/>.</returns>
    public static Result<AverageExposureSamplingPointRequirement> Create(
    Guid documentId,
    string pollutant,
    string requirementType,
    int minimumSamplingPoints,
    string? populationUnit,
    string? applicabilityCondition,
    bool canCoincideWithSectionA,
    string sourceDocument,
    string annex,
    string section,
    string point,
    DateTime extractedAtUtc,
    string extractionVersion)
    {
        if (documentId == Guid.Empty)
        {
            return Result.Failure<AverageExposureSamplingPointRequirement>(
                Error.EmptyGuid());
        }

        return Result.Success(new AverageExposureSamplingPointRequirement
        {
            DocumentId = documentId,
            Pollutant = pollutant,
            RequirementType = requirementType,
            MinimumSamplingPoints = minimumSamplingPoints,
            PopulationUnit = populationUnit,
            ApplicabilityCondition = applicabilityCondition,
            CanCoincideWithSectionA = canCoincideWithSectionA,
            SourceDocument = sourceDocument,
            Annex = annex,
            Section = section,
            Point = point,
            ExtractedAtUtc = extractedAtUtc,
            ExtractionVersion = extractionVersion
        });
    }
};
    

