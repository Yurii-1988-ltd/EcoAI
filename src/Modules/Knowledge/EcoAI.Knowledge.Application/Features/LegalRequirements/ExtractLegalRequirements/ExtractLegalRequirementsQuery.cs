
namespace EcoAI.Knowledge.Application.Features.LegalRequirements.ExtractLegalRequirements;


/// <summary>
/// Represents a request to extract legal requirements from a document.
/// </summary>
public sealed record ExtractLegalRequirementsQuery(Guid DocumentId)
    : IQuery<IReadOnlyCollection<ExtractedLegalRequirement>>;
