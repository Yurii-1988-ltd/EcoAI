
using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Entities;

/// <summary>
/// Represents a qualitative rule governing the siting and assessment
/// of sampling points in ambient air quality monitoring.
/// </summary>
public sealed class SamplingPointRule : Entity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SamplingPointRule"/> class.
    /// Required by Entity Framework Core.
    /// </summary>
    private SamplingPointRule()
    {
    }

    /// <summary>
    /// Gets the identifier of the source knowledge document.
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Gets the type of sampling point rule.
    /// </summary>
    public string RuleType { get; private set; } = null!;

    /// <summary>
    /// Gets the description of the sampling point rule.
    /// </summary>
    public string Description { get; private set; } = null!;

    /// <summary>
    /// Gets the pollutant group to which the rule applies, if specified.
    /// </summary>
    public string? PollutantGroup { get; private set; }

    /// <summary>
    /// Gets the type of location to which the rule applies, if specified.
    /// </summary>
    public string? LocationType { get; private set; }

    /// <summary>
    /// Gets the title or identifier of the source regulatory document.
    /// </summary>
    public string SourceDocument { get; private set; } = null!;

    /// <summary>
    /// Gets the annex containing the rule.
    /// </summary>
    public string Annex { get; private set; } = null!;

    /// <summary>
    /// Gets the section containing the rule.
    /// </summary>
    public string Section { get; private set; } = null!;

    /// <summary>
    /// Gets the point within the section containing the rule.
    /// </summary>
    public string Point { get; private set; } = null!;

    /// <summary>
    /// Gets additional conditions or clarifications associated with the rule.
    /// </summary>
    public string? AdditionalCondition { get; private set; }

    /// <summary>
    /// Gets the UTC date and time when the rule was extracted.
    /// </summary>
    public DateTime ExtractedAtUtc { get; private set; }

    /// <summary>
    /// Gets the version of the extraction logic used to produce this record.
    /// </summary>
    public string ExtractionVersion { get; private set; } = null!;

    /// <summary>
    /// Creates a new sampling point rule extracted from a knowledge document.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="ruleType">The type of sampling point rule.</param>
    /// <param name="description">The description of the rule.</param>
    /// <param name="pollutantGroup">The applicable pollutant group, if specified.</param>
    /// <param name="locationType">The applicable location type, if specified.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the rule.</param>
    /// <param name="section">The section containing the rule.</param>
    /// <param name="point">The point containing the rule.</param>
    /// <param name="additionalCondition">Additional conditions or clarifications, if specified.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the rule was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A new instance of <see cref="SamplingPointRule"/>.</returns>
    /// <summary>
    /// Creates a new sampling point rule extracted from a knowledge document.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="ruleType">The type of sampling point rule.</param>
    /// <param name="description">The description of the rule.</param>
    /// <param name="pollutantGroup">The applicable pollutant group, if specified.</param>
    /// <param name="locationType">The applicable location type, if specified.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the rule.</param>
    /// <param name="section">The section containing the rule.</param>
    /// <param name="point">The point containing the rule.</param>
    /// <param name="additionalCondition">Additional conditions or clarifications, if specified.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the rule was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A result containing the new instance or an error.</returns>
    public static Result<SamplingPointRule> Create(
        Guid documentId,
        string ruleType,
        string description,
        string? pollutantGroup,
        string? locationType,
        string sourceDocument,
        string annex,
        string section,
        string point,
        string? additionalCondition,
        DateTime extractedAtUtc,
        string extractionVersion)
    {
        if (documentId == Guid.Empty)
        {
            return Result.Failure<SamplingPointRule>(Error.EmptyGuid());
        }

        return Result.Success(new SamplingPointRule
        {
            DocumentId = documentId,
            RuleType = ruleType,
            Description = description,
            PollutantGroup = pollutantGroup,
            LocationType = locationType,
            SourceDocument = sourceDocument,
            Annex = annex,
            Section = section,
            Point = point,
            AdditionalCondition = additionalCondition,
            ExtractedAtUtc = extractedAtUtc,
            ExtractionVersion = extractionVersion
        });
    }
}
