using EcoAI.Shared.CQRS;


namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

public sealed record ExtractRegulatoryDataQuery(Guid DocumentId)
    : IQuery<IReadOnlyCollection<ExtractedRegulatoryStandard>>;