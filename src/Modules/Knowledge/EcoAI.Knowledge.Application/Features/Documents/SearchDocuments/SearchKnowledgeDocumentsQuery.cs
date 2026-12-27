

namespace EcoAI.Knowledge.Application.Features.Documents.SearchDocuments;

public sealed record SearchKnowledgeDocumentsQuery(string SearchText, int Take = 10) : IQuery<IReadOnlyList<KnowledgeDocument>>;
    
        

