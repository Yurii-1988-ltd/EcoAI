
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.GetKnowledgeDocuments;

public sealed record GetKnowledgeDocumentsQuery(
    int Page = 1,
    int PageSize = 20)
    : PagedQuery<KnowledgeDocument>(Page, PageSize);