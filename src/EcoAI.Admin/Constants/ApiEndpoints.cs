
namespace EcoAI.Admin.Constants;

public static class ApiEndpoints
{
    public const string Health = "health";

    public static class Knowledge
    {
        public const string Documents = "api/knowledge/documents";
        public const string Sources = "api/knowledge/sources";

        public static string Document(Guid documentId) =>
            $"{Documents}/document/{documentId}";

        public static string DocumentRegulatoryData(Guid documentId) =>
            $"{Documents}/document/{documentId}/regulatory-data";
    }
}
