

using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRequirements;

public sealed record ExtractSamplingPointRequirementsQuery(Guid DocumentId)
    : IQuery<IReadOnlyCollection<ExtractedSamplingPointRequirement>>;