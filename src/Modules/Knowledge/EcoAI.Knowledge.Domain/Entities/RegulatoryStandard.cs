
using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Entities;

/// <summary>
/// Represents an extracted regulatory standard for ambient air quality.
/// </summary>
public sealed class RegulatoryStandard : Entity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RegulatoryStandard"/> class.
    /// Required by Entity Framework Core.
    /// </summary>
    private RegulatoryStandard()
    {
    }

    /// <summary>
    /// Gets the identifier of the source knowledge document.
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Gets the name of the regulated pollutant.
    /// </summary>
    public string Pollutant { get; private set; } = null!;

    /// <summary>
    /// Gets the Chemical Abstracts Service (CAS) registry number of the pollutant, if available.
    /// </summary>
    public string? CasNumber { get; private set; }

    /// <summary>
    /// Gets the type of regulatory standard, such as limit value or target value.
    /// </summary>
    public string StandardType { get; private set; } = null!;

    /// <summary>
    /// Gets the averaging period used to determine the pollutant concentration.
    /// </summary>
    public string AveragingPeriod { get; private set; } = null!;

    /// <summary>
    /// Gets the numerical value of the regulatory standard.
    /// </summary>
    public decimal Value { get; private set; }

    /// <summary>
    /// Gets the measurement unit of the regulatory standard.
    /// </summary>
    public string Unit { get; private set; } = null!;

    /// <summary>
    /// Gets the maximum number of permitted exceedances, if specified.
    /// </summary>
    public int? AllowedExceedances { get; private set; }

    /// <summary>
    /// Gets the compliance deadline specified by the source document, if available.
    /// </summary>
    public string? ComplianceDeadline { get; private set; }

    /// <summary>
    /// Gets the title or identifier of the source regulatory document.
    /// </summary>
    public string SourceDocument { get; private set; } = null!;

    /// <summary>
    /// Gets the annex containing the regulatory standard.
    /// </summary>
    public string Annex { get; private set; } = null!;

    /// <summary>
    /// Gets the section containing the regulatory standard.
    /// </summary>
    public string Section { get; private set; } = null!;

    /// <summary>
    /// Gets the table containing the regulatory standard.
    /// </summary>
    public string Table { get; private set; } = null!;

    /// <summary>
    /// Gets the protection objective associated with the standard, if specified.
    /// </summary>
    public string? ProtectionObjective { get; private set; }

    /// <summary>
    /// Gets the number of years used for the averaging period, if applicable.
    /// </summary>
    public int? AveragingPeriodYears { get; private set; }

    /// <summary>
    /// Gets additional conditions or clarifications associated with the standard.
    /// </summary>
    public string? AdditionalCondition { get; private set; }

    /// <summary>
    /// Gets the UTC date and time when the regulatory data was extracted.
    /// </summary>
    public DateTime ExtractedAtUtc { get; private set; }

    /// <summary>
    /// Gets the version of the extraction logic used to produce this record.
    /// </summary>
    public string ExtractionVersion { get; private set; } = null!;

    /// <summary>
    /// Creates a new regulatory standard extracted from a knowledge document.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="pollutant">The name of the regulated pollutant.</param>
    /// <param name="casNumber">The CAS registry number of the pollutant, if available.</param>
    /// <param name="standardType">The type of regulatory standard.</param>
    /// <param name="averagingPeriod">The averaging period used to assess the pollutant concentration.</param>
    /// <param name="value">The numerical value of the regulatory standard.</param>
    /// <param name="unit">The measurement unit of the standard.</param>
    /// <param name="allowedExceedances">The maximum number of permitted exceedances, if specified.</param>
    /// <param name="complianceDeadline">The compliance deadline, if specified.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the standard.</param>
    /// <param name="section">The section containing the standard.</param>
    /// <param name="table">The table containing the standard.</param>
    /// <param name="protectionObjective">The protection objective, if specified.</param>
    /// <param name="averagingPeriodYears">The averaging period expressed in years, if applicable.</param>
    /// <param name="additionalCondition">Additional conditions or clarifications, if specified.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the data was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A new instance of <see cref="RegulatoryStandard"/>.</returns>
    /// <summary>
    /// Creates a new regulatory standard extracted from a knowledge document.
    /// </summary>
    /// <param name="documentId">The identifier of the source knowledge document.</param>
    /// <param name="pollutant">The name of the regulated pollutant.</param>
    /// <param name="casNumber">The CAS registry number of the pollutant, if available.</param>
    /// <param name="standardType">The type of regulatory standard.</param>
    /// <param name="averagingPeriod">The averaging period used to assess the pollutant concentration.</param>
    /// <param name="value">The numerical value of the regulatory standard.</param>
    /// <param name="unit">The measurement unit of the standard.</param>
    /// <param name="allowedExceedances">The maximum number of permitted exceedances, if specified.</param>
    /// <param name="complianceDeadline">The compliance deadline, if specified.</param>
    /// <param name="sourceDocument">The title or identifier of the source regulatory document.</param>
    /// <param name="annex">The annex containing the standard.</param>
    /// <param name="section">The section containing the standard.</param>
    /// <param name="table">The table containing the standard.</param>
    /// <param name="protectionObjective">The protection objective, if specified.</param>
    /// <param name="averagingPeriodYears">The averaging period expressed in years, if applicable.</param>
    /// <param name="additionalCondition">Additional conditions or clarifications, if specified.</param>
    /// <param name="extractedAtUtc">The UTC date and time when the data was extracted.</param>
    /// <param name="extractionVersion">The version of the extraction logic.</param>
    /// <returns>A result containing the created regulatory standard or an error.</returns>
    public static Result<RegulatoryStandard> Create(
        Guid documentId,
        string pollutant,
        string? casNumber,
        string standardType,
        string averagingPeriod,
        decimal value,
        string unit,
        int? allowedExceedances,
        string? complianceDeadline,
        string sourceDocument,
        string annex,
        string section,
        string table,
        string? protectionObjective,
        int? averagingPeriodYears,
        string? additionalCondition,
        DateTime extractedAtUtc,
        string extractionVersion)
    {
        if (documentId == Guid.Empty)
            return Result.Failure<RegulatoryStandard>(
                Error.EmptyGuid());

        return Result.Success(new RegulatoryStandard
        {
            DocumentId = documentId,
            Pollutant = pollutant,
            CasNumber = casNumber,
            StandardType = standardType,
            AveragingPeriod = averagingPeriod,
            Value = value,
            Unit = unit,
            AllowedExceedances = allowedExceedances,
            ComplianceDeadline = complianceDeadline,
            SourceDocument = sourceDocument,
            Annex = annex,
            Section = section,
            Table = table,
            ProtectionObjective = protectionObjective,
            AveragingPeriodYears = averagingPeriodYears,
            AdditionalCondition = additionalCondition,
            ExtractedAtUtc = extractedAtUtc,
            ExtractionVersion = extractionVersion
        });
    }
}
