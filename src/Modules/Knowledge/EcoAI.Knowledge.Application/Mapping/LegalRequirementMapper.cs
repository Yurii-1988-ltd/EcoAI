

using EcoAI.Knowledge.Application.Features.LegalRequirements;

namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps extracted legal requirements to domain entities.
/// </summary>
internal static class LegalRequirementMapper
{
    private const string ExtractionVersion = "1.0";

    public static Result<IReadOnlyCollection<LegalRequirement>> Map(
        IReadOnlyCollection<ExtractedLegalRequirement> requirements,
        Guid documentId,
        DateTime extractedAtUtc)
    {
        var entities = new List<LegalRequirement>(requirements.Count);

        foreach (var requirement in requirements)
        {
            var entity = LegalRequirement.Create(
                documentId,
                requirement.Article,
                requirement.Title,
                requirement.Content,
                requirement.RequirementType,
                requirement.SourceDocument,
                requirement.RelatedArticle,
                requirement.LegalReference,
                extractedAtUtc,
                ExtractionVersion);

            if (entity.IsFailure)
            {
                return Result.Failure<IReadOnlyCollection<LegalRequirement>>(
                    entity.Error);
            }

            entities.Add(entity.Value);
        }

        return Result.Success<IReadOnlyCollection<LegalRequirement>>(entities);
    }
}
