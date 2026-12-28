namespace EcoAI.Admin.Contracts;

public record DocumentRegulatoryDataDto(
    Guid DocumentId,
    IReadOnlyList<RegulatoryStandardDto> RegulatoryStandards
);