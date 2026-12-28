

using EcoAI.Knowledge.Application.Features.LegalRequirements.GetLegalRequirements;

namespace EcoAI.Knowledge.Application.Mapping;

// <summary>
/// Maps legal requirement entities to DTOs.
/// </summary>
internal static class LegalRequirementDtoMapper
{
    public static LegalRequirementDto ToDto(this LegalRequirement requirement)
    {
        return new LegalRequirementDto(
            requirement.Id,
            requirement.DocumentId,
            requirement.Article,
            requirement.Title,
            requirement.Content,
            requirement.RequirementType,
            requirement.SourceDocument,
            requirement.RelatedArticle,
            requirement.LegalReference,
            requirement.ExtractedAtUtc,
            requirement.ExtractionVersion);
    }
}
