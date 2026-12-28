
using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Entities;

/// <summary>
/// Represents a quantitative sampling point requirement
/// extracted from a regulatory document.
/// </summary>
public sealed class SamplingPointRequirement : Entity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SamplingPointRequirement"/> class.
    /// Required by Entity Framework Core.
    /// </summary>
    private SamplingPointRequirement()
    {
    }

    /// <summary>
    /// Gets the identifier of the source knowledge document.
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Gets the type of measurement, such as fixed measurement or indicative measurement.
    /// </summary>
    public string MeasurementType { get; private set; } = null!;

    /// <summary>
    /// Gets the group of pollutants to which the requirement applies.
    /// </summary>
    public string PollutantGroup { get; private set; } = null!;

    /// <summary>
    /// Gets the population range to which the requirement applies.
    /// </summary>
    public string PopulationRange { get; private set; } = null!;

    /// <summary>
    /// Gets the minimum population threshold in thousands, if specified.
    /// </summary>
    public int? MinimumPopulationThousands { get; private set; }

    /// <summary>
    /// Gets the maximum population threshold in thousands, if specified.
    /// </summary>
    public int? MaximumPopulationThousands { get; private set; }

    /// <summary>
    /// Gets the minimum required number of sampling points, if specified.
    /// </summary>
    public int? MinimumSamplingPoints { get; private set; }

    /// <summary>
    /// Gets the permitted percentage reduction in the number of sampling points, if applicable.
    /// </summary>
    public int? ReductionPercentage { get; private set; }

    /// <summary>
    /// Gets additional rules governing the number of sampling points, if specified.
    /// </summary>
    public string? AdditionalSamplingPointRule { get; private set; }

    /// <summary>
    /// Gets the title or identifier of the source regulatory document.
    /// </summary>
    public string SourceDocument { get; private set; } = null!;

    /// <summary>
    /// Gets the annex containing the sampling point requirement.
    /// </summary>
    public string Annex { get; private set; } = null!;

    /// <summary>
    /// Gets the section containing the sampling point requirement.
    /// </summary>
    public string Section { get; private set; } = null!;

    /// <summary>
    /// Gets the point within the section containing the requirement.
    /// </summary>
    public string Point { get; private set; } = null!;

    /// <summary>
    /// Gets the table containing the sampling point requirement.
    /// </summary>
    public string Table { get; private set; } = null!;

    /// <summary>
    /// Gets additional conditions or clarifications associated with the requirement.
    /// </summary>
    public string? AdditionalCondition { get; private set; }

    /// <summary>
    /// Gets the UTC date and time when the requirement was extracted.
    /// </summary>
    public DateTime ExtractedAtUtc { get; private set; }

    /// <summary>
    /// Gets the version of the extraction logic used to produce this record.
    /// </summary>
    public string ExtractionVersion { get; private set; } = null!;

    /// <summary>
    /// Creates a new sampling point requirement extracted from a knowledge document.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="measurementType">The type of measurement.</param>
    /// <param name="pollutantGroup">The group of pollutants to which the requirement applies.</param>
    /// <param name="populationRange">The applicable population range.</param>
    /// <param name="minimumPopulationThousands">The minimum population threshold in thousands, if specified.</param>
    /// <param name="maximumPopulationThousands">The maximum population threshold in thousands, if specified.</param>
    /// <param name="minimumSamplingPoints">The minimum required number of sampling points, if specified.</param>
    /// <param name="reductionPercentage">The permitted percentage reduction, if applicable.</param>
    /// <param name="additionalSamplingPointRule">Additional sampling point rules, if specified.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the requirement.</param>
    /// <param name="section">The section containing the requirement.</param>
    /// <param name="point">The point containing the requirement.</param>
    /// <param name="table">The table containing the requirement.</param>
    /// <param name="additionalCondition">Additional conditions or clarifications, if specified.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the requirement was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A new instance of <see cref="SamplingPointRequirement"/>.</returns>
    /// <summary>
    /// Creates a new sampling point requirement extracted from a knowledge document.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="measurementType">The type of measurement.</param>
    /// <param name="pollutantGroup">The group of pollutants to which the requirement applies.</param>
    /// <param name="populationRange">The applicable population range.</param>
    /// <param name="minimumPopulationThousands">The minimum population threshold in thousands, if specified.</param>
    /// <param name="maximumPopulationThousands">The maximum population threshold in thousands, if specified.</param>
    /// <param name="minimumSamplingPoints">The minimum required number of sampling points, if specified.</param>
    /// <param name="reductionPercentage">The permitted percentage reduction, if applicable.</param>
    /// <param name="additionalSamplingPointRule">Additional sampling point rules, if specified.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the requirement.</param>
    /// <param name="section">The section containing the requirement.</param>
    /// <param name="point">The point containing the requirement.</param>
    /// <param name="table">The table containing the requirement.</param>
    /// <param name="additionalCondition">Additional conditions or clarifications, if specified.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the requirement was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A result containing the created requirement or an error.</returns>
    public static Result<SamplingPointRequirement> Create(
        Guid documentId,
        string measurementType,
        string pollutantGroup,
        string populationRange,
        int? minimumPopulationThousands,
        int? maximumPopulationThousands,
        int? minimumSamplingPoints,
        int? reductionPercentage,
        string? additionalSamplingPointRule,
        string sourceDocument,
        string annex,
        string section,
        string point,
        string table,
        string? additionalCondition,
        DateTime extractedAtUtc,
        string extractionVersion)
    {
        if (documentId == Guid.Empty)
            return Result.Failure<SamplingPointRequirement>(
                Error.EmptyGuid());

        return Result.Success(new SamplingPointRequirement
        {
            DocumentId = documentId,
            MeasurementType = measurementType,
            PollutantGroup = pollutantGroup,
            PopulationRange = populationRange,
            MinimumPopulationThousands = minimumPopulationThousands,
            MaximumPopulationThousands = maximumPopulationThousands,
            MinimumSamplingPoints = minimumSamplingPoints,
            ReductionPercentage = reductionPercentage,
            AdditionalSamplingPointRule = additionalSamplingPointRule,
            SourceDocument = sourceDocument,
            Annex = annex,
            Section = section,
            Point = point,
            Table = table,
            AdditionalCondition = additionalCondition,
            ExtractedAtUtc = extractedAtUtc,
            ExtractionVersion = extractionVersion
        });
    }
}
