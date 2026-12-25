
namespace EcoAI.Knowledge.Application.Features.RegulatoryData;

/// <summary>
/// Represents a qualitative rule governing the placement and assessment
/// of fixed air quality sampling points.
/// </summary>
public sealed record ExtractedSamplingPointRule(
    /// <summary>
    /// Identifies the type of rule, such as MinimumLocations,
    /// HotspotRatio, TrafficEmissions or PointSourceAssessment.
    /// </summary>
    string RuleType,

    /// <summary>
    /// Describes the regulatory requirement extracted from the source document.
    /// </summary>
    string Description,

    /// <summary>
    /// Specifies the pollutant or pollutant group to which the rule applies.
    /// Null means the rule applies generally.
    /// </summary>
    string? PollutantGroup,

    /// <summary>
    /// Specifies the required sampling point location type,
    /// such as Background, Hotspot, Traffic or PointSource.
    /// </summary>
    string? LocationType,

    /// <summary>
    /// Identifies the source regulatory document.
    /// </summary>
    string SourceDocument,

    /// <summary>
    /// Identifies the annex containing the requirement.
    /// </summary>
    string Annex,

    /// <summary>
    /// Identifies the section containing the requirement.
    /// </summary>
    string Section,

    /// <summary>
    /// Identifies the specific point containing the requirement.
    /// </summary>
    string Point,

    /// <summary>
    /// Contains additional conditions or clarifications
    /// associated with the requirement.
    /// </summary>
    string? AdditionalCondition = null);
