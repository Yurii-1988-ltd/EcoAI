

using EcoAI.Knowledge.Application.DTOs;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetDocumentRegulatoryData;

/// <summary>
/// Represents a query for retrieving all regulatory data of a knowledge document.
/// </summary>
public sealed record GetDocumentRegulatoryDataQuery(Guid DocumentId)
    : IQuery<DocumentRegulatoryDataDto>;
