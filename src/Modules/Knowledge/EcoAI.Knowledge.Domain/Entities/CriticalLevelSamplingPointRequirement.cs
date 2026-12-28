
using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Entities;

/// <summary>
/// Represents a sampling point requirement for assessing
/// critical levels of air pollution.
/// </summary>
public sealed class CriticalLevelSamplingPointRequirement : Entity
{
    /// <summary>
    /// Initializes a new instance of the
    /// <see cref="CriticalLevelSamplingPointRequirement"/> class.
    /// Required by Entity Framework Core.
    /// </summary>
    private CriticalLevelSamplingPointRequirement()
    {
    }

    /// <summary>
    /// Gets the identifier of the source knowledge document.
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Gets the type of critical level sampling point requirement.
    /// </summary>
    public string RequirementType { get; private set; } = null!;

    /// <summary>
    /// Gets the pollutant group to which the requirement applies, if specified.
    /// </summary>
    public string? PollutantGroup { get; private set; }

    /// <summary>
    /// Gets the area in square kilometres represented by each sampling point, if specified.
    /// </summary>
    public decimal? AreaPerSamplingPointKm2 { get; private set; }

    /// <summary>
    /// Gets the condition under which the requirement applies, if specified.
    /// </summary>
    public string? ApplicabilityCondition { get; private set; }

    /// <summary>
    /// Gets the condition used to determine whether the requirement applies, if specified.
    /// </summary>
    public string? AssessmentCondition { get; private set; }

    /// <summary>
    /// Gets additional conditions specific to the requirement, if specified.
    /// </summary>
    public string? SpecialCondition { get; private set; }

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
    /// Creates a new critical level sampling point requirement.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="requirementType">The type of requirement.</param>
    /// <param name="pollutantGroup">The applicable pollutant group, if specified.</param>
    /// <param name="areaPerSamplingPointKm2">The area represented by each sampling point in square kilometres, if specified.</param>
    /// <param name="applicabilityCondition">The condition under which the requirement applies, if specified.</param>
    /// <param name="assessmentCondition">The assessment condition, if specified.</param>
    /// <param name="specialCondition">Additional specific conditions, if specified.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the requirement.</param>
    /// <param name="section">The section containing the requirement.</param>
    /// <param name="point">The point containing the requirement.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the requirement was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A new instance of <see cref="CriticalLevelSamplingPointRequirement"/>.</returns>
    /// <summary>
    /// Creates a new critical level sampling point requirement.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="requirementType">The type of requirement.</param>
    /// <param name="pollutantGroup">The applicable pollutant group, if specified.</param>
    /// <param name="areaPerSamplingPointKm2">The area represented by each sampling point in square kilometres, if specified.</param>
    /// <param name="applicabilityCondition">The condition under which the requirement applies, if specified.</param>
    /// <param name="assessmentCondition">The assessment condition, if specified.</param>
    /// <param name="specialCondition">Additional specific conditions, if specified.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the requirement.</param>
    /// <param name="section">The section containing the requirement.</param>
    /// <param name="point">The point containing the requirement.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the requirement was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A result containing the new instance or an error.</returns>
    public static Result<CriticalLevelSamplingPointRequirement> Create(
        Guid documentId,
        string requirementType,
        string? pollutantGroup,
        decimal? areaPerSamplingPointKm2,
        string? applicabilityCondition,
        string? assessmentCondition,
        string? specialCondition,
        string sourceDocument,
        string annex,
        string section,
        string point,
        DateTime extractedAtUtc,
        string extractionVersion)
    {
        if (documentId == Guid.Empty)
        {
            return Result.Failure<CriticalLevelSamplingPointRequirement>(
                Error.EmptyGuid());
        }

        return Result.Success(new CriticalLevelSamplingPointRequirement
        {
            DocumentId = documentId,
            RequirementType = requirementType,
            PollutantGroup = pollutantGroup,
            AreaPerSamplingPointKm2 = areaPerSamplingPointKm2,
            ApplicabilityCondition = applicabilityCondition,
            AssessmentCondition = assessmentCondition,
            SpecialCondition = specialCondition,
            SourceDocument = sourceDocument,
            Annex = annex,
            Section = section,
            Point = point,
            ExtractedAtUtc = extractedAtUtc,
            ExtractionVersion = extractionVersion
        });
    }
}
